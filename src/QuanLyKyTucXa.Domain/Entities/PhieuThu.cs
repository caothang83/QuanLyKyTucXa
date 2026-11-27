namespace QuanLyKyTucXa.Domain.Entities;

public class PhieuThu : BaseEntity
{
    public string MaPhieuThu { get; private set; } = string.Empty;
    public int HoaDonId { get; private set; }
    public int NguoiThuId { get; private set; }
    public DateTime NgayThu { get; private set; }
    public decimal SoTienThu { get; private set; }
    public string PhuongThucThanhToan { get; private set; } = "TienMat";
    public string? GhiChu { get; private set; }

    protected PhieuThu() { }

    public PhieuThu(
        string maPhieuThu,
        int hoaDonId,
        int nguoiThuId,
        DateTime ngayThu,
        decimal soTienThu,
        string phuongThucThanhToan = "TienMat",
        string? ghiChu = null,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maPhieuThu))
            throw new ArgumentException("Mã phiếu thu không được để trống.", nameof(maPhieuThu));
        if (hoaDonId <= 0)
            throw new ArgumentOutOfRangeException(nameof(hoaDonId), "Hóa đơn không hợp lệ.");
        if (nguoiThuId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiThuId), "Người thu không hợp lệ.");
        if (soTienThu <= 0)
            throw new ArgumentOutOfRangeException(nameof(soTienThu), "Số tiền thu phải lớn hơn 0.");

        Id = id;
        MaPhieuThu = maPhieuThu.Trim().ToUpperInvariant();
        HoaDonId = hoaDonId;
        NguoiThuId = nguoiThuId;
        NgayThu = ngayThu;
        SoTienThu = soTienThu;
        PhuongThucThanhToan = string.IsNullOrWhiteSpace(phuongThucThanhToan) ? "TienMat" : phuongThucThanhToan.Trim();
        GhiChu = ghiChu?.Trim();
    }
}
