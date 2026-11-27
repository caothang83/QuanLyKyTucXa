using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ truy vấn công nợ & doanh thu (IBillingQueryService) thuần đọc cho TV1 và Báo cáo,
/// tách khỏi BillingService để loại bỏ hoàn toàn vòng lặp phụ thuộc DI với ContractService.
/// </summary>
public class BillingQueryService : IBillingQueryService
{
    private readonly IHoaDonRepository _hoaDonRepository;
    private readonly IPhieuThuRepository _phieuThuRepository;

    public BillingQueryService(
        IHoaDonRepository hoaDonRepository,
        IPhieuThuRepository phieuThuRepository)
    {
        _hoaDonRepository = hoaDonRepository ?? throw new ArgumentNullException(nameof(hoaDonRepository));
        _phieuThuRepository = phieuThuRepository ?? throw new ArgumentNullException(nameof(phieuThuRepository));
    }

    public bool HasUnpaidDebt(int hopDongId)
    {
        return GetTotalUnpaidDebt(hopDongId) > 0m;
    }

    public decimal GetTotalUnpaidDebt(int hopDongId)
    {
        if (hopDongId <= 0)
            return 0m;

        var invoices = _hoaDonRepository.GetByHopDongId(hopDongId);
        return invoices
            .Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy && h.ConNo > 0)
            .Sum(h => h.ConNo);
    }

    public decimal GetTotalRevenue(int thang, int nam)
    {
        var tuNgay = new DateTime(nam, thang, 1);
        var denNgay = tuNgay.AddMonths(1).AddTicks(-1);
        var receipts = _phieuThuRepository.GetByDateRange(tuNgay, denNgay);
        return receipts.Sum(p => p.SoTienThu);
    }

    public decimal GetTotalOutstandingDebt()
    {
        var allInvoices = _hoaDonRepository.GetAll();
        return allInvoices
            .Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy && h.ConNo > 0)
            .Sum(h => h.ConNo);
    }

    public int CountOverdueInvoices()
    {
        var allInvoices = _hoaDonRepository.GetAll();
        var today = DateTime.Today;
        return allInvoices.Count(h =>
            h.TrangThai != TrangThaiHoaDon.DaHuy
            && h.TrangThai != TrangThaiHoaDon.DaThanhToan
            && h.ConNo > 0
            && (h.TrangThai == TrangThaiHoaDon.QuaHan || h.HanThanhToan.Date < today));
    }
}
