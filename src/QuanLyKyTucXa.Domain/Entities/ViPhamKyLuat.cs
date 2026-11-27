namespace QuanLyKyTucXa.Domain.Entities;

public class ViPhamKyLuat : BaseEntity
{
    public int SinhVienId { get; private set; }
    public int HopDongId { get; private set; }
    public int NguoiGhiNhanId { get; private set; }
    public string LoaiViPham { get; private set; } = string.Empty;
    public string MoTa { get; private set; } = string.Empty;
    public DateTime NgayViPham { get; private set; }
    public decimal MucPhat { get; private set; }
    public bool DaChuyenHoaDon { get; private set; }
    public int? HoaDonId { get; private set; }

    protected ViPhamKyLuat() { }

    public ViPhamKyLuat(
        int sinhVienId,
        int hopDongId,
        int nguoiGhiNhanId,
        string loaiViPham,
        string moTa,
        DateTime ngayViPham,
        decimal mucPhat,
        bool daChuyenHoaDon = false,
        int? hoaDonId = null,
        int id = 0)
    {
        if (sinhVienId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sinhVienId), "Sinh viên không hợp lệ.");
        if (hopDongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(hopDongId), "Hợp đồng không hợp lệ.");
        if (nguoiGhiNhanId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiGhiNhanId), "Người ghi nhận không hợp lệ.");
        if (string.IsNullOrWhiteSpace(loaiViPham))
            throw new ArgumentException("Loại vi phạm không được để trống.", nameof(loaiViPham));
        if (string.IsNullOrWhiteSpace(moTa))
            throw new ArgumentException("Mô tả vi phạm không được để trống.", nameof(moTa));
        if (mucPhat < 0)
            throw new ArgumentOutOfRangeException(nameof(mucPhat), "Mức phạt không được âm.");

        Id = id;
        SinhVienId = sinhVienId;
        HopDongId = hopDongId;
        NguoiGhiNhanId = nguoiGhiNhanId;
        LoaiViPham = loaiViPham.Trim();
        MoTa = moTa.Trim();
        NgayViPham = ngayViPham;
        MucPhat = mucPhat;
        DaChuyenHoaDon = daChuyenHoaDon;
        HoaDonId = hoaDonId;
    }

    public void DanhDauDaChuyenHoaDon(int hoaDonId)
    {
        if (hoaDonId <= 0)
            throw new ArgumentOutOfRangeException(nameof(hoaDonId), "Mã hóa đơn không hợp lệ.");

        DaChuyenHoaDon = true;
        HoaDonId = hoaDonId;
        DanhDauCapNhat();
    }
}
