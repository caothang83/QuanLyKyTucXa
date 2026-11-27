namespace QuanLyKyTucXa.Domain.Entities;

public class ChiTietHoaDon : BaseEntity
{
    public int HoaDonId { get; private set; }
    public int? DichVuId { get; private set; }
    public string LoaiKhoanThu { get; private set; } = string.Empty;
    public string MoTa { get; private set; } = string.Empty;
    public decimal SoLuong { get; private set; }
    public decimal DonGia { get; private set; }
    public decimal ThanhTien => SoLuong * DonGia;

    protected ChiTietHoaDon() { }

    public ChiTietHoaDon(
        int hoaDonId,
        string loaiKhoanThu,
        string moTa,
        decimal soLuong,
        decimal donGia,
        int? dichVuId = null,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(loaiKhoanThu))
            throw new ArgumentException("Loại khoản thu không được để trống.", nameof(loaiKhoanThu));
        if (string.IsNullOrWhiteSpace(moTa))
            throw new ArgumentException("Mô tả khoản thu không được để trống.", nameof(moTa));
        if (soLuong <= 0)
            throw new ArgumentOutOfRangeException(nameof(soLuong), "Số lượng phải lớn hơn 0.");
        if (donGia < 0)
            throw new ArgumentOutOfRangeException(nameof(donGia), "Đơn giá không được âm.");

        Id = id;
        HoaDonId = hoaDonId;
        DichVuId = dichVuId;
        LoaiKhoanThu = loaiKhoanThu.Trim();
        MoTa = moTa.Trim();
        SoLuong = soLuong;
        DonGia = donGia;
    }

    public void GanHoaDonId(int hoaDonId)
    {
        if (hoaDonId <= 0)
            throw new ArgumentOutOfRangeException(nameof(hoaDonId), "Mã hóa đơn không hợp lệ.");

        HoaDonId = hoaDonId;
    }
}
