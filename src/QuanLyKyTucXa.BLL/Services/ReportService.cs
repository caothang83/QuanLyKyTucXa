using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Service tổng hợp báo cáo doanh thu, công nợ quá hạn và Dashboard liên phân hệ TV1 ↔ TV2.
/// </summary>
public class ReportService
{
    private readonly IHoaDonRepository _hoaDonRepository;
    private readonly IPhieuThuRepository _phieuThuRepository;
    private readonly IBillingQueryService _billingQueryService;
    private readonly IContractQueryService _contractQueryService;

    public ReportService(
        IHoaDonRepository hoaDonRepository,
        IPhieuThuRepository phieuThuRepository,
        IBillingQueryService billingQueryService,
        IContractQueryService contractQueryService)
    {
        _hoaDonRepository = hoaDonRepository ?? throw new ArgumentNullException(nameof(hoaDonRepository));
        _phieuThuRepository = phieuThuRepository ?? throw new ArgumentNullException(nameof(phieuThuRepository));
        _billingQueryService = billingQueryService ?? throw new ArgumentNullException(nameof(billingQueryService));
        _contractQueryService = contractQueryService ?? throw new ArgumentNullException(nameof(contractQueryService));
    }

    public IReadOnlyList<RevenueReportDto> GetRevenueByYear(int nam)
    {
        if (nam < 2000 || nam > 2100)
            throw new ValidationException("Năm báo cáo không hợp lệ.");

        var invoices = _hoaDonRepository.Search(null, nam, null, null)
            .Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy)
            .ToList();

        var receipts = _phieuThuRepository.GetByDateRange(
            new DateTime(nam, 1, 1),
            new DateTime(nam, 12, 31, 23, 59, 59));

        var result = new List<RevenueReportDto>(12);
        for (var thang = 1; thang <= 12; thang++)
        {
            var monthInvoices = invoices.Where(h => h.Thang == thang).ToList();
            var tongPhatSinh = monthInvoices.Sum(h => h.TongTien);
            var tongDaThu = receipts.Where(p => p.NgayThu.Month == thang).Sum(p => p.SoTienThu);
            var tongConNo = monthInvoices.Sum(h => h.ConNo);

            result.Add(new RevenueReportDto
            {
                Thang = thang,
                Nam = nam,
                SoHoaDon = monthInvoices.Count,
                TongPhatSinh = tongPhatSinh,
                TongDaThu = tongDaThu,
                TongConNo = tongConNo
            });
        }

        return result;
    }

    public IReadOnlyList<DebtReportDto> GetDebtAndOverdueReport(bool onlyOverdue = false)
    {
        var today = DateTime.Today;
        var invoices = _hoaDonRepository.GetAll()
            .Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy
                     && h.TrangThai != TrangThaiHoaDon.DaThanhToan
                     && h.ConNo > 0);

        var items = invoices.Select(h =>
        {
            var overdueDays = Math.Max(0, (today - h.HanThanhToan.Date).Days);
            return new DebtReportDto
            {
                HoaDonId = h.Id,
                MaHoaDon = h.MaHoaDon,
                HopDongId = h.HopDongId,
                PhongId = h.PhongId,
                SinhVienId = h.SinhVienId,
                KyHoaDon = $"{h.Thang:D2}/{h.Nam}",
                TongTien = h.TongTien,
                DaThanhToan = h.DaThanhToan,
                ConNo = h.ConNo,
                HanThanhToan = h.HanThanhToan,
                SoNgayQuaHan = overdueDays,
                TrangThai = overdueDays > 0 ? TrangThaiHoaDon.QuaHan : h.TrangThai
            };
        });

        if (onlyOverdue)
        {
            items = items.Where(x => x.SoNgayQuaHan > 0 || x.TrangThai == TrangThaiHoaDon.QuaHan);
        }

        return items
            .OrderByDescending(x => x.SoNgayQuaHan)
            .ThenByDescending(x => x.ConNo)
            .ToList();
    }

    public DashboardSummaryDto GetDashboardSummary(int thang, int nam)
    {
        if (thang < 1 || thang > 12)
            throw new ValidationException("Tháng báo cáo phải nằm trong khoảng 1–12.");
        if (nam < 2000 || nam > 2100)
            throw new ValidationException("Năm báo cáo không hợp lệ.");

        var anchor = new DateTime(nam, thang, 1);
        var recent6 = new List<RevenueReportDto>(6);
        for (var i = 5; i >= 0; i--)
        {
            var period = anchor.AddMonths(-i);
            var monthInvoices = _hoaDonRepository.Search(period.Month, period.Year, null, null)
                .Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy)
                .ToList();

            recent6.Add(new RevenueReportDto
            {
                Thang = period.Month,
                Nam = period.Year,
                SoHoaDon = monthInvoices.Count,
                TongPhatSinh = monthInvoices.Sum(h => h.TongTien),
                TongDaThu = _billingQueryService.GetTotalRevenue(period.Month, period.Year),
                TongConNo = monthInvoices.Sum(h => h.ConNo)
            });
        }

        return new DashboardSummaryDto
        {
            Thang = thang,
            Nam = nam,
            SoSinhVienDangO = _contractQueryService.CountActiveStudents(),
            TongSoGiuong = _contractQueryService.CountTotalBeds(),
            SoGiuongDangSuDung = _contractQueryService.CountOccupiedBeds(),
            DoanhThuThang = _billingQueryService.GetTotalRevenue(thang, nam),
            TongCongNo = _billingQueryService.GetTotalOutstandingDebt(),
            SoHoaDonQuaHan = _billingQueryService.CountOverdueInvoices(),
            DoanhThu6ThangGanNhat = recent6
        };
    }
}
