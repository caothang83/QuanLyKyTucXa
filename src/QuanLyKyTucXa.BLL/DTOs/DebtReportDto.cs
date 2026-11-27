using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.BLL.DTOs;

public class DebtReportDto
{
    public int HoaDonId { get; set; }
    public string MaHoaDon { get; set; } = string.Empty;
    public int HopDongId { get; set; }
    public int PhongId { get; set; }
    public int SinhVienId { get; set; }
    public string KyHoaDon { get; set; } = string.Empty;
    public decimal TongTien { get; set; }
    public decimal DaThanhToan { get; set; }
    public decimal ConNo { get; set; }
    public DateTime HanThanhToan { get; set; }
    public int SoNgayQuaHan { get; set; }
    public TrangThaiHoaDon TrangThai { get; set; }
}
