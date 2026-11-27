namespace QuanLyKyTucXa.Domain.Entities;

public class SinhVien : BaseEntity
{
    public string MaSinhVien { get; private set; } = string.Empty;
    public string HoTen { get; private set; } = string.Empty;
    public DateTime NgaySinh { get; private set; }
    public string GioiTinh { get; private set; } = "Nam";
    public string Cccd { get; private set; } = string.Empty;
    public string? SoDienThoai { get; private set; }
    public string? Email { get; private set; }
    public string? Khoa { get; private set; }
    public string? Lop { get; private set; }
    public string? QueQuan { get; private set; }
    public bool DienChinhSach { get; private set; }

    protected SinhVien() { }

    public SinhVien(
        string maSinhVien,
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        string cccd,
        string? soDienThoai = null,
        string? email = null,
        string? khoa = null,
        string? lop = null,
        string? queQuan = null,
        bool dienChinhSach = false,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maSinhVien))
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(maSinhVien));
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên sinh viên không được để trống.", nameof(hoTen));
        if (ngaySinh >= DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(ngaySinh), "Ngày sinh không hợp lệ.");
        if (string.IsNullOrWhiteSpace(gioiTinh))
            throw new ArgumentException("Giới tính không được để trống.", nameof(gioiTinh));
        if (string.IsNullOrWhiteSpace(cccd))
            throw new ArgumentException("Số CCCD không được để trống.", nameof(cccd));

        Id = id;
        MaSinhVien = maSinhVien.Trim().ToUpperInvariant();
        HoTen = hoTen.Trim();
        NgaySinh = ngaySinh.Date;
        GioiTinh = gioiTinh.Trim();
        Cccd = cccd.Trim();
        SoDienThoai = soDienThoai?.Trim();
        Email = email?.Trim();
        Khoa = khoa?.Trim();
        Lop = lop?.Trim();
        QueQuan = queQuan?.Trim();
        DienChinhSach = dienChinhSach;
    }

    public void CapNhatHoSo(
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        string cccd,
        string? soDienThoai,
        string? email,
        string? khoa,
        string? lop,
        string? queQuan,
        bool dienChinhSach)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên sinh viên không được để trống.", nameof(hoTen));
        if (ngaySinh >= DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(ngaySinh), "Ngày sinh không hợp lệ.");
        if (string.IsNullOrWhiteSpace(cccd))
            throw new ArgumentException("Số CCCD không được để trống.", nameof(cccd));

        HoTen = hoTen.Trim();
        NgaySinh = ngaySinh.Date;
        GioiTinh = gioiTinh.Trim();
        Cccd = cccd.Trim();
        SoDienThoai = soDienThoai?.Trim();
        Email = email?.Trim();
        Khoa = khoa?.Trim();
        Lop = lop?.Trim();
        QueQuan = queQuan?.Trim();
        DienChinhSach = dienChinhSach;
        DanhDauCapNhat();
    }
}
