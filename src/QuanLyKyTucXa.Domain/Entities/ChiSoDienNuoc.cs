namespace QuanLyKyTucXa.Domain.Entities;

public class ChiSoDienNuoc : BaseEntity
{
    public int PhongId { get; private set; }
    public int Thang { get; private set; }
    public int Nam { get; private set; }
    public int ChiSoDienCu { get; private set; }
    public int ChiSoDienMoi { get; private set; }
    public int ChiSoNuocCu { get; private set; }
    public int ChiSoNuocMoi { get; private set; }
    public DateTime NgayChot { get; private set; }
    public int NguoiChotId { get; private set; }
    public bool DaLapHoaDon { get; private set; }

    public int SoDienTieuThu => ChiSoDienMoi - ChiSoDienCu;
    public int SoNuocTieuThu => ChiSoNuocMoi - ChiSoNuocCu;

    protected ChiSoDienNuoc() { }

    public ChiSoDienNuoc(
        int phongId,
        int thang,
        int nam,
        int chiSoDienCu,
        int chiSoDienMoi,
        int chiSoNuocCu,
        int chiSoNuocMoi,
        DateTime ngayChot,
        int nguoiChotId,
        bool daLapHoaDon = false,
        int id = 0)
    {
        if (phongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(phongId), "Phòng không hợp lệ.");
        if (thang < 1 || thang > 12)
            throw new ArgumentOutOfRangeException(nameof(thang), "Tháng phải nằm trong khoảng 1–12.");
        if (nam < 2000)
            throw new ArgumentOutOfRangeException(nameof(nam), "Năm không hợp lệ.");
        if (chiSoDienCu < 0 || chiSoNuocCu < 0)
            throw new ArgumentOutOfRangeException(nameof(chiSoDienCu), "Chỉ số cũ không được âm.");
        if (chiSoDienMoi < chiSoDienCu)
            throw new ArgumentException("Chỉ số điện mới không được nhỏ hơn chỉ số cũ.", nameof(chiSoDienMoi));
        if (chiSoNuocMoi < chiSoNuocCu)
            throw new ArgumentException("Chỉ số nước mới không được nhỏ hơn chỉ số cũ.", nameof(chiSoNuocMoi));
        if (nguoiChotId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiChotId), "Người chốt không hợp lệ.");

        Id = id;
        PhongId = phongId;
        Thang = thang;
        Nam = nam;
        ChiSoDienCu = chiSoDienCu;
        ChiSoDienMoi = chiSoDienMoi;
        ChiSoNuocCu = chiSoNuocCu;
        ChiSoNuocMoi = chiSoNuocMoi;
        NgayChot = ngayChot;
        NguoiChotId = nguoiChotId;
        DaLapHoaDon = daLapHoaDon;
    }

    public void CapNhatChiSo(int chiSoDienMoi, int chiSoNuocMoi)
    {
        if (DaLapHoaDon)
            throw new InvalidOperationException("Không thể sửa chỉ số điện nước đã lập hóa đơn.");
        if (chiSoDienMoi < ChiSoDienCu)
            throw new ArgumentException("Chỉ số điện mới không được nhỏ hơn chỉ số cũ.", nameof(chiSoDienMoi));
        if (chiSoNuocMoi < ChiSoNuocCu)
            throw new ArgumentException("Chỉ số nước mới không được nhỏ hơn chỉ số cũ.", nameof(chiSoNuocMoi));

        ChiSoDienMoi = chiSoDienMoi;
        ChiSoNuocMoi = chiSoNuocMoi;
        DanhDauCapNhat();
    }

    public void DanhDauDaLapHoaDon()
    {
        DaLapHoaDon = true;
        DanhDauCapNhat();
    }
}
