namespace QuanLyKyTucXa.BLL.Patterns.Strategy;

/// <summary>
/// Hợp đồng Strategy Pattern tính tiền phòng, điện, nước theo chính sách áp dụng (chuẩn OCP).
/// </summary>
public interface IPricingStrategy
{
    string TenChienLuoc { get; }
    decimal TinhTienDien(int soKwh, decimal donGiaCoBan);
    decimal TinhTienNuoc(int soKhoi, decimal donGiaCoBan);
    decimal TinhTienPhong(decimal giaThueThang);
}
