namespace QuanLyKyTucXa.Domain.Events;

public sealed class ContractCreatedEvent : IDomainEvent
{
    public int HopDongId { get; }
    public int SinhVienId { get; }
    public int PhongId { get; }
    public decimal TienCoc { get; }
    public decimal GiaThueThang { get; }
    public DateTime NgayBatDau { get; }
    public int NguoiLapId { get; }
    public DateTime OccurredOn { get; } = DateTime.Now;

    public ContractCreatedEvent(
        int hopDongId,
        int sinhVienId,
        int phongId,
        decimal tienCoc,
        decimal giaThueThang,
        DateTime ngayBatDau,
        int nguoiLapId)
    {
        HopDongId = hopDongId;
        SinhVienId = sinhVienId;
        PhongId = phongId;
        TienCoc = tienCoc;
        GiaThueThang = giaThueThang;
        NgayBatDau = ngayBatDau;
        NguoiLapId = nguoiLapId;
    }
}
