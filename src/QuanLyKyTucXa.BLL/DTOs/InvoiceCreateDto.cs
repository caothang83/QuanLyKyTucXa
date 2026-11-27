namespace QuanLyKyTucXa.BLL.DTOs;

public class InvoiceLineItemDto
{
    public int? DichVuId { get; set; }
    public string LoaiKhoanThu { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public decimal SoLuong { get; set; } = 1m;
    public decimal DonGia { get; set; }
}

/// <summary>
/// DTO đầu vào cho nghiệp vụ lập hóa đơn tổng hợp (TV2).
/// </summary>
public class InvoiceCreateDto
{
    public int HopDongId { get; set; }
    public int PhongId { get; set; }
    public int SinhVienId { get; set; }
    public int Thang { get; set; }
    public int Nam { get; set; }
    public DateTime? HanThanhToan { get; set; }
    public int NguoiLapId { get; set; }
    public decimal TienPhong { get; set; }
    public decimal TienCoc { get; set; }
    public int? ChiSoDienNuocId { get; set; }
    public bool? ApDungChinhSach { get; set; }
    public bool BaoGomDichVuBatBuoc { get; set; } = true;
    public string? GhiChu { get; set; }
    public List<InvoiceLineItemDto> KhoanThuBoSung { get; set; } = new();
}
