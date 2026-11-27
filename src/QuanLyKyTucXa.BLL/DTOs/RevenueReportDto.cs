namespace QuanLyKyTucXa.BLL.DTOs;

public class RevenueReportDto
{
    public int Thang { get; set; }
    public int Nam { get; set; }
    public string Ky => $"{Thang:D2}/{Nam}";
    public int SoHoaDon { get; set; }
    public decimal TongPhatSinh { get; set; }
    public decimal TongDaThu { get; set; }
    public decimal TongConNo { get; set; }
    public decimal TyLeThu => TongPhatSinh > 0
        ? Math.Round((TongDaThu / TongPhatSinh) * 100m, 1, MidpointRounding.AwayFromZero)
        : 0m;
}
