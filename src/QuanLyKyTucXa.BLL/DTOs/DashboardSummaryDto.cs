namespace QuanLyKyTucXa.BLL.DTOs;

public class DashboardSummaryDto
{
    public int Thang { get; set; }
    public int Nam { get; set; }

    // Dữ liệu đối chiếu từ TV1 (IContractQueryService)
    public int SoSinhVienDangO { get; set; }
    public int TongSoGiuong { get; set; }
    public int SoGiuongDangSuDung { get; set; }
    public decimal TyLeLapDay => TongSoGiuong > 0
        ? Math.Round((decimal)SoGiuongDangSuDung * 100m / TongSoGiuong, 1, MidpointRounding.AwayFromZero)
        : 0m;

    // Dữ liệu từ TV2 (IBillingQueryService)
    public decimal DoanhThuThang { get; set; }
    public decimal TongCongNo { get; set; }
    public int SoHoaDonQuaHan { get; set; }

    public IReadOnlyList<RevenueReportDto> DoanhThu6ThangGanNhat { get; set; } = Array.Empty<RevenueReportDto>();
}
