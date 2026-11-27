namespace QuanLyKyTucXa.Domain.Events;

public sealed class ViolationRecordedEvent : IDomainEvent
{
    public int ViPhamId { get; }
    public int SinhVienId { get; }
    public int HopDongId { get; }
    public string LoaiViPham { get; }
    public string MoTa { get; }
    public decimal MucPhat { get; }
    public DateTime NgayViPham { get; }
    public int NguoiGhiNhanId { get; }
    public DateTime OccurredOn { get; } = DateTime.Now;

    public ViolationRecordedEvent(
        int viPhamId,
        int sinhVienId,
        int hopDongId,
        string loaiViPham,
        string moTa,
        decimal mucPhat,
        DateTime ngayViPham,
        int nguoiGhiNhanId)
    {
        ViPhamId = viPhamId;
        SinhVienId = sinhVienId;
        HopDongId = hopDongId;
        LoaiViPham = loaiViPham;
        MoTa = moTa;
        MucPhat = mucPhat;
        NgayViPham = ngayViPham;
        NguoiGhiNhanId = nguoiGhiNhanId;
    }
}
