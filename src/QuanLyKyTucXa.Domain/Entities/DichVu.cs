namespace QuanLyKyTucXa.Domain.Entities;

public class DichVu : BaseEntity
{
    public string MaDichVu { get; private set; } = string.Empty;
    public string TenDichVu { get; private set; } = string.Empty;
    public string DonViTinh { get; private set; } = string.Empty;
    public decimal DonGia { get; private set; }
    public bool LaDichVuBatBuoc { get; private set; }
    public bool DangApDung { get; private set; } = true;

    protected DichVu() { }

    public DichVu(
        string maDichVu,
        string tenDichVu,
        string donViTinh,
        decimal donGia,
        bool laDichVuBatBuoc = false,
        bool dangApDung = true,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maDichVu))
            throw new ArgumentException("Mã dịch vụ không được để trống.", nameof(maDichVu));
        if (string.IsNullOrWhiteSpace(tenDichVu))
            throw new ArgumentException("Tên dịch vụ không được để trống.", nameof(tenDichVu));
        if (string.IsNullOrWhiteSpace(donViTinh))
            throw new ArgumentException("Đơn vị tính không được để trống.", nameof(donViTinh));
        if (donGia < 0)
            throw new ArgumentOutOfRangeException(nameof(donGia), "Đơn giá không được âm.");

        Id = id;
        MaDichVu = maDichVu.Trim().ToUpperInvariant();
        TenDichVu = tenDichVu.Trim();
        DonViTinh = donViTinh.Trim();
        DonGia = donGia;
        LaDichVuBatBuoc = laDichVuBatBuoc;
        DangApDung = dangApDung;
    }

    public void CapNhat(string tenDichVu, string donViTinh, decimal donGia, bool laDichVuBatBuoc, bool dangApDung)
    {
        if (string.IsNullOrWhiteSpace(tenDichVu))
            throw new ArgumentException("Tên dịch vụ không được để trống.", nameof(tenDichVu));
        if (string.IsNullOrWhiteSpace(donViTinh))
            throw new ArgumentException("Đơn vị tính không được để trống.", nameof(donViTinh));
        if (donGia < 0)
            throw new ArgumentOutOfRangeException(nameof(donGia), "Đơn giá không được âm.");

        TenDichVu = tenDichVu.Trim();
        DonViTinh = donViTinh.Trim();
        DonGia = donGia;
        LaDichVuBatBuoc = laDichVuBatBuoc;
        DangApDung = dangApDung;
        DanhDauCapNhat();
    }
}
