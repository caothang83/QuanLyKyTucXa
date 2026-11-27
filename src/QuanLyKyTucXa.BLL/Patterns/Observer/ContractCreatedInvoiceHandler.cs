using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Events;

namespace QuanLyKyTucXa.BLL.Patterns.Observer;

/// <summary>
/// Observer Handler lắng nghe ContractCreatedEvent từ TV1 để tự động lập hóa đơn tiền cọc & tiền phòng tháng đầu.
/// </summary>
public class ContractCreatedInvoiceHandler : IDomainEventHandler<ContractCreatedEvent>
{
    private readonly BillingService _billingService;

    public ContractCreatedInvoiceHandler(BillingService billingService)
    {
        _billingService = billingService ?? throw new ArgumentNullException(nameof(billingService));
    }

    public void Handle(ContractCreatedEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        if (domainEvent.TienCoc <= 0 && domainEvent.GiaThueThang <= 0)
            return;

        var hanMacDinh = domainEvent.NgayBatDau.Date.AddDays(7);
        var hanThanhToan = hanMacDinh < DateTime.Today ? DateTime.Today.AddDays(7) : hanMacDinh;

        var dto = new InvoiceCreateDto
        {
            HopDongId = domainEvent.HopDongId,
            PhongId = domainEvent.PhongId,
            SinhVienId = domainEvent.SinhVienId,
            Thang = domainEvent.NgayBatDau.Month,
            Nam = domainEvent.NgayBatDau.Year,
            HanThanhToan = hanThanhToan,
            NguoiLapId = domainEvent.NguoiLapId,
            TienCoc = domainEvent.TienCoc,
            TienPhong = domainEvent.GiaThueThang,
            BaoGomDichVuBatBuoc = false,
            GhiChu = $"Hóa đơn tự động khi lập hợp đồng #{domainEvent.HopDongId}"
        };

        _billingService.CreateInvoice(dto);
    }
}
