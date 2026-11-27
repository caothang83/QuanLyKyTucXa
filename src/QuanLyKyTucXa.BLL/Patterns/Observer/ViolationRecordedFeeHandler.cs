using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;

namespace QuanLyKyTucXa.BLL.Patterns.Observer;

/// <summary>
/// Observer Handler lắng nghe ViolationRecordedEvent từ TV1 để tự động ghi nhận phí phạt vào hóa đơn.
/// </summary>
public class ViolationRecordedFeeHandler : IDomainEventHandler<ViolationRecordedEvent>
{
    private readonly BillingService _billingService;
    private readonly IHoaDonRepository _hoaDonRepository;
    private readonly IContractQueryService? _contractQueryService;

    public ViolationRecordedFeeHandler(
        BillingService billingService,
        IHoaDonRepository hoaDonRepository,
        IContractQueryService? contractQueryService = null)
    {
        _billingService = billingService ?? throw new ArgumentNullException(nameof(billingService));
        _hoaDonRepository = hoaDonRepository ?? throw new ArgumentNullException(nameof(hoaDonRepository));
        _contractQueryService = contractQueryService;
    }

    public void Handle(ViolationRecordedEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        if (domainEvent.MucPhat <= 0)
            return;

        var moTaPhat = $"Phạt vi phạm [{domainEvent.LoaiViPham}]: {domainEvent.MoTa} (Mã VP #{domainEvent.ViPhamId})";
        var existing = _hoaDonRepository.GetByHopDongAndPeriod(
            domainEvent.HopDongId,
            domainEvent.NgayViPham.Month,
            domainEvent.NgayViPham.Year);

        if (existing is not null && existing.TrangThai is not (TrangThaiHoaDon.DaThanhToan or TrangThaiHoaDon.DaHuy))
        {
            _billingService.AddFeeToInvoice(existing.Id, "PhiPhat", moTaPhat, domainEvent.MucPhat);
            return;
        }

        var phongId = _contractQueryService?.GetActiveContractByStudentId(domainEvent.SinhVienId)?.PhongId
            ?? _hoaDonRepository.GetByHopDongId(domainEvent.HopDongId).FirstOrDefault()?.PhongId
            ?? 0;

        if (phongId <= 0)
            return;

        var hanMacDinh = domainEvent.NgayViPham.Date.AddDays(7);
        var hanThanhToan = hanMacDinh < DateTime.Today ? DateTime.Today.AddDays(7) : hanMacDinh;

        var dto = new InvoiceCreateDto
        {
            HopDongId = domainEvent.HopDongId,
            PhongId = phongId,
            SinhVienId = domainEvent.SinhVienId,
            Thang = domainEvent.NgayViPham.Month,
            Nam = domainEvent.NgayViPham.Year,
            HanThanhToan = hanThanhToan,
            NguoiLapId = domainEvent.NguoiGhiNhanId,
            TienPhong = 0m,
            TienCoc = 0m,
            BaoGomDichVuBatBuoc = false,
            GhiChu = $"Hóa đơn phí phạt vi phạm #{domainEvent.ViPhamId}",
            KhoanThuBoSung =
            {
                new InvoiceLineItemDto
                {
                    LoaiKhoanThu = "PhiPhat",
                    MoTa = moTaPhat,
                    SoLuong = 1m,
                    DonGia = domainEvent.MucPhat
                }
            }
        };

        _billingService.CreateInvoice(dto);
    }
}
