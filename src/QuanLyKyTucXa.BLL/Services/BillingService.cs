using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Strategy;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Service quản lý lập hóa đơn, thu tiền (ACID Transaction) và cung cấp IBillingQueryService cho TV1.
/// </summary>
public class BillingService : IBillingQueryService
{
    private const decimal DefaultElectricityPrice = 3_500m;
    private const decimal DefaultWaterPrice = 15_000m;

    private readonly IHoaDonRepository _hoaDonRepository;
    private readonly IPhieuThuRepository _phieuThuRepository;
    private readonly IChiSoDienNuocRepository _chiSoRepository;
    private readonly IDichVuRepository _dichVuRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly StandardTieredPricingStrategy _standardStrategy;
    private readonly PolicyDiscountPricingStrategy _policyStrategy;
    private readonly IContractQueryService? _contractQueryService;

    public BillingService(
        IHoaDonRepository hoaDonRepository,
        IPhieuThuRepository phieuThuRepository,
        IChiSoDienNuocRepository chiSoRepository,
        IDichVuRepository dichVuRepository,
        IUnitOfWork unitOfWork,
        StandardTieredPricingStrategy standardStrategy,
        PolicyDiscountPricingStrategy policyStrategy,
        IContractQueryService? contractQueryService = null)
    {
        _hoaDonRepository = hoaDonRepository ?? throw new ArgumentNullException(nameof(hoaDonRepository));
        _phieuThuRepository = phieuThuRepository ?? throw new ArgumentNullException(nameof(phieuThuRepository));
        _chiSoRepository = chiSoRepository ?? throw new ArgumentNullException(nameof(chiSoRepository));
        _dichVuRepository = dichVuRepository ?? throw new ArgumentNullException(nameof(dichVuRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _standardStrategy = standardStrategy ?? throw new ArgumentNullException(nameof(standardStrategy));
        _policyStrategy = policyStrategy ?? throw new ArgumentNullException(nameof(policyStrategy));
        _contractQueryService = contractQueryService;
    }

    public IPricingStrategy ResolveStrategy(int sinhVienId, bool? apDungChinhSach = null)
    {
        var isPolicy = apDungChinhSach ?? (_contractQueryService?.IsStudentPolicyEligible(sinhVienId) ?? false);
        return isPolicy ? _policyStrategy : _standardStrategy;
    }

    public HoaDon GetById(int id)
    {
        if (id <= 0)
            throw new ValidationException("Id hóa đơn không hợp lệ.");

        return _hoaDonRepository.GetById(id)
            ?? throw new NotFoundException("Hóa đơn", id);
    }

    public IReadOnlyList<HoaDon> SearchInvoices(int? thang = null, int? nam = null, TrangThaiHoaDon? trangThai = null, string? keyword = null)
    {
        return _hoaDonRepository.Search(thang, nam, trangThai, keyword);
    }

    public HoaDon CreateInvoice(InvoiceCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ValidateCreateDto(dto);

        var strategy = ResolveStrategy(dto.SinhVienId, dto.ApDungChinhSach);
        var ngayLap = DateTime.Now;
        var hanThanhToan = (dto.HanThanhToan ?? ngayLap.AddDays(10)).Date;
        if (hanThanhToan < ngayLap.Date)
            throw new ValidationException("Hạn thanh toán không được trước ngày lập hóa đơn.");

        var chiTiets = BuildLineItems(dto, strategy, out var chiSoDienNuoc);
        if (chiTiets.Count == 0)
            throw new BusinessRuleException("Hóa đơn phải có ít nhất một khoản thu lớn hơn 0.");

        var maHoaDon = $"HD{dto.Nam}{dto.Thang:D2}-{dto.HopDongId}-{DateTime.Now:HHmmssfff}";
        var hoaDon = new HoaDon(
            maHoaDon,
            dto.HopDongId,
            dto.PhongId,
            dto.SinhVienId,
            dto.Thang,
            dto.Nam,
            ngayLap,
            hanThanhToan,
            dto.NguoiLapId,
            TrangThaiHoaDon.ChuaThanhToan,
            dto.GhiChu);

        var startedHere = !_unitOfWork.IsInTransaction;
        if (startedHere)
            _unitOfWork.BeginTransaction();

        try
        {
            var hoaDonId = _hoaDonRepository.Add(hoaDon);

            foreach (var ct in chiTiets)
            {
                ct.GanHoaDonId(hoaDonId);
                _hoaDonRepository.AddChiTiet(ct);
                hoaDon.ThemChiTiet(ct);
            }

            if (chiSoDienNuoc is not null && !chiSoDienNuoc.DaLapHoaDon)
            {
                chiSoDienNuoc.DanhDauDaLapHoaDon();
                _chiSoRepository.Update(chiSoDienNuoc);
            }

            _hoaDonRepository.Update(hoaDon);

            if (startedHere)
                _unitOfWork.Commit();

            return hoaDon;
        }
        catch
        {
            if (startedHere)
                _unitOfWork.Rollback();
            throw;
        }
    }

    public HoaDon AddFeeToInvoice(int hoaDonId, string loaiKhoanThu, string moTa, decimal soTien, int? dichVuId = null)
    {
        if (soTien <= 0)
            throw new ValidationException("Số tiền khoản thu phải lớn hơn 0.");

        var hoaDon = GetById(hoaDonId);
        if (hoaDon.TrangThai is TrangThaiHoaDon.DaThanhToan or TrangThaiHoaDon.DaHuy)
            throw new BusinessRuleException("Không thể thêm khoản thu vào hóa đơn đã thanh toán hoặc đã hủy.");

        var startedHere = !_unitOfWork.IsInTransaction;
        if (startedHere)
            _unitOfWork.BeginTransaction();

        try
        {
            var chiTiet = new ChiTietHoaDon(hoaDon.Id, loaiKhoanThu, moTa, 1m, soTien, dichVuId);
            _hoaDonRepository.AddChiTiet(chiTiet);
            hoaDon.ThemChiTiet(chiTiet);
            _hoaDonRepository.Update(hoaDon);

            if (startedHere)
                _unitOfWork.Commit();

            return hoaDon;
        }
        catch
        {
            if (startedHere)
                _unitOfWork.Rollback();
            throw;
        }
    }

    public PhieuThu RecordPayment(
        int hoaDonId,
        decimal soTienThu,
        string phuongThucThanhToan,
        int nguoiThuId,
        string? ghiChu = null)
    {
        if (soTienThu <= 0)
            throw new ValidationException("Số tiền thu phải lớn hơn 0.");
        if (nguoiThuId <= 0)
            throw new ValidationException("Người thu tiền không hợp lệ.");

        var hoaDon = GetById(hoaDonId);
        if (hoaDon.TrangThai == TrangThaiHoaDon.DaHuy)
            throw new BusinessRuleException("Không thể lập phiếu thu cho hóa đơn đã hủy.");
        if (hoaDon.TrangThai == TrangThaiHoaDon.DaThanhToan || hoaDon.ConNo <= 0)
            throw new BusinessRuleException("Hóa đơn đã được thanh toán đủ.");
        if (soTienThu > hoaDon.ConNo)
            throw new BusinessRuleException($"Số tiền thu ({soTienThu:#,##0}) vượt quá số tiền còn nợ ({hoaDon.ConNo:#,##0}).");

        var maPhieuThu = $"PT{DateTime.Now:yyyyMMddHHmmssfff}-{hoaDonId}";
        var phieuThu = new PhieuThu(
            maPhieuThu,
            hoaDon.Id,
            nguoiThuId,
            DateTime.Now,
            soTienThu,
            phuongThucThanhToan,
            ghiChu);

        var startedHere = !_unitOfWork.IsInTransaction;
        if (startedHere)
            _unitOfWork.BeginTransaction();

        try
        {
            hoaDon.GhiNhanThanhToan(phieuThu);
            _phieuThuRepository.Add(phieuThu);
            _hoaDonRepository.Update(hoaDon);

            if (startedHere)
                _unitOfWork.Commit();

            return phieuThu;
        }
        catch
        {
            if (startedHere)
                _unitOfWork.Rollback();
            throw;
        }
    }

    public HoaDon CancelInvoice(int hoaDonId, string? lyDo = null)
    {
        var hoaDon = GetById(hoaDonId);
        if (hoaDon.DaThanhToan > 0)
            throw new BusinessRuleException("Không thể hủy hóa đơn đã có phiếu thu thanh toán.");

        hoaDon.HuyHoaDon(lyDo);
        _hoaDonRepository.Update(hoaDon);
        return hoaDon;
    }

    // ==================== CÀI ĐẶT IBillingQueryService (CHO TV1 GỌI) ====================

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

    // ==================== PRIVATE HELPERS ====================

    private List<ChiTietHoaDon> BuildLineItems(
        InvoiceCreateDto dto,
        IPricingStrategy strategy,
        out ChiSoDienNuoc? chiSoDienNuoc)
    {
        var items = new List<ChiTietHoaDon>();
        chiSoDienNuoc = null;

        if (dto.TienCoc > 0)
        {
            items.Add(new ChiTietHoaDon(0, "TienCoc", "Tiền cọc hợp đồng ký túc xá", 1m, dto.TienCoc));
        }

        if (dto.TienPhong > 0)
        {
            var tienPhongSauChienLuoc = strategy.TinhTienPhong(dto.TienPhong);
            items.Add(new ChiTietHoaDon(0, "TienPhong", $"Tiền phòng tháng {dto.Thang:D2}/{dto.Nam} ({strategy.TenChienLuoc})", 1m, tienPhongSauChienLuoc));
        }

        var activeServices = _dichVuRepository.GetAll(onlyActive: true);
        var dvDien = activeServices.FirstOrDefault(s =>
            s.MaDichVu.Contains("DIEN", StringComparison.OrdinalIgnoreCase)
            || s.TenDichVu.Contains("Điện", StringComparison.OrdinalIgnoreCase));
        var dvNuoc = activeServices.FirstOrDefault(s =>
            s.MaDichVu.Contains("NUOC", StringComparison.OrdinalIgnoreCase)
            || s.TenDichVu.Contains("Nước", StringComparison.OrdinalIgnoreCase));

        chiSoDienNuoc = dto.ChiSoDienNuocId.HasValue
            ? _chiSoRepository.GetById(dto.ChiSoDienNuocId.Value)
            : _chiSoRepository.GetByPhongAndPeriod(dto.PhongId, dto.Thang, dto.Nam);

        if (chiSoDienNuoc is not null && !chiSoDienNuoc.DaLapHoaDon)
        {
            if (chiSoDienNuoc.SoDienTieuThu > 0)
            {
                var donGiaDien = dvDien?.DonGia ?? DefaultElectricityPrice;
                var tienDien = strategy.TinhTienDien(chiSoDienNuoc.SoDienTieuThu, donGiaDien);
                items.Add(new ChiTietHoaDon(
                    0,
                    "TienDien",
                    $"Tiền điện {chiSoDienNuoc.SoDienTieuThu} kWh ({chiSoDienNuoc.ChiSoDienCu} → {chiSoDienNuoc.ChiSoDienMoi})",
                    1m,
                    tienDien,
                    dvDien?.Id));
            }

            if (chiSoDienNuoc.SoNuocTieuThu > 0)
            {
                var donGiaNuoc = dvNuoc?.DonGia ?? DefaultWaterPrice;
                var tienNuoc = strategy.TinhTienNuoc(chiSoDienNuoc.SoNuocTieuThu, donGiaNuoc);
                items.Add(new ChiTietHoaDon(
                    0,
                    "TienNuoc",
                    $"Tiền nước {chiSoDienNuoc.SoNuocTieuThu} m3 ({chiSoDienNuoc.ChiSoNuocCu} → {chiSoDienNuoc.ChiSoNuocMoi})",
                    1m,
                    tienNuoc,
                    dvNuoc?.Id));
            }
        }

        if (dto.BaoGomDichVuBatBuoc)
        {
            foreach (var dv in activeServices.Where(s => s.LaDichVuBatBuoc && s.Id != dvDien?.Id && s.Id != dvNuoc?.Id))
            {
                if (dv.DonGia > 0)
                {
                    items.Add(new ChiTietHoaDon(0, "DichVu", $"{dv.TenDichVu} ({dv.DonViTinh})", 1m, dv.DonGia, dv.Id));
                }
            }
        }

        foreach (var extra in dto.KhoanThuBoSung)
        {
            if (extra.SoLuong > 0 && extra.DonGia >= 0 && !string.IsNullOrWhiteSpace(extra.LoaiKhoanThu) && !string.IsNullOrWhiteSpace(extra.MoTa))
            {
                items.Add(new ChiTietHoaDon(0, extra.LoaiKhoanThu, extra.MoTa, extra.SoLuong, extra.DonGia, extra.DichVuId));
            }
        }

        return items;
    }

    private static void ValidateCreateDto(InvoiceCreateDto dto)
    {
        var errors = new Dictionary<string, string>();
        if (dto.HopDongId <= 0) errors["HopDongId"] = "Hợp đồng không hợp lệ.";
        if (dto.PhongId <= 0) errors["PhongId"] = "Phòng không hợp lệ.";
        if (dto.SinhVienId <= 0) errors["SinhVienId"] = "Sinh viên không hợp lệ.";
        if (dto.Thang < 1 || dto.Thang > 12) errors["Thang"] = "Tháng phải nằm trong khoảng 1–12.";
        if (dto.Nam < 2000 || dto.Nam > 2100) errors["Nam"] = "Năm không hợp lệ.";
        if (dto.NguoiLapId <= 0) errors["NguoiLapId"] = "Người lập hóa đơn không hợp lệ.";
        if (dto.TienPhong < 0) errors["TienPhong"] = "Tiền phòng không được âm.";
        if (dto.TienCoc < 0) errors["TienCoc"] = "Tiền cọc không được âm.";

        if (errors.Count > 0)
            throw new ValidationException(string.Join(Environment.NewLine, errors.Values), errors);
    }
}
