namespace QuanLyKyTucXa.BLL.DTOs;

/// <summary>
/// DTO thống kê tỷ lệ lấp đầy phòng/giường theo tòa nhà (phục vụ báo cáo frm030).
/// </summary>
public class OccupancyReportDto
{
    public int ToaNhaId { get; init; }
    public string MaToaNha { get; init; } = string.Empty;
    public string TenToaNha { get; init; } = string.Empty;
    public int TongPhong { get; init; }
    public int PhongConTrong { get; init; }
    public int PhongDaDay { get; init; }
    public int PhongBaoTri { get; init; }
    public int TongSucChua { get; init; }
    public int SoNguoiDangO { get; init; }
    public int SoChoTrong => Math.Max(0, TongSucChua - SoNguoiDangO);
    public decimal TyLeLapDayPhanTram => TongSucChua == 0 ? 0m : Math.Round((decimal)SoNguoiDangO * 100m / TongSucChua, 2);
}
