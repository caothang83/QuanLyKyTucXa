using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Entities;

public class NguoiDung : BaseEntity
{
    public string TenDangNhap { get; private set; } = string.Empty;
    public string MatKhauHash { get; private set; } = string.Empty;
    public string HoTen { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? SoDienThoai { get; private set; }
    public int VaiTroId { get; private set; }
    public VaiTroType LoaiVaiTro { get; private set; }
    public bool DangHoatDong { get; private set; } = true;

    protected NguoiDung() { }

    public NguoiDung(
        string tenDangNhap,
        string matKhauHash,
        string hoTen,
        int vaiTroId,
        VaiTroType loaiVaiTro,
        string? email = null,
        string? soDienThoai = null,
        bool dangHoatDong = true,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new ArgumentException("Tên đăng nhập không được để trống.", nameof(tenDangNhap));
        if (string.IsNullOrWhiteSpace(matKhauHash))
            throw new ArgumentException("Mật khẩu mã hóa không được để trống.", nameof(matKhauHash));
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên không được để trống.", nameof(hoTen));
        if (vaiTroId <= 0)
            throw new ArgumentOutOfRangeException(nameof(vaiTroId), "Vai trò không hợp lệ.");

        Id = id;
        TenDangNhap = tenDangNhap.Trim();
        MatKhauHash = matKhauHash;
        HoTen = hoTen.Trim();
        VaiTroId = vaiTroId;
        LoaiVaiTro = loaiVaiTro;
        Email = email?.Trim();
        SoDienThoai = soDienThoai?.Trim();
        DangHoatDong = dangHoatDong;
    }

    public void CapNhatThongTin(string hoTen, int vaiTroId, VaiTroType loaiVaiTro, string? email, string? soDienThoai)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên không được để trống.", nameof(hoTen));
        if (vaiTroId <= 0)
            throw new ArgumentOutOfRangeException(nameof(vaiTroId), "Vai trò không hợp lệ.");

        HoTen = hoTen.Trim();
        VaiTroId = vaiTroId;
        LoaiVaiTro = loaiVaiTro;
        Email = email?.Trim();
        SoDienThoai = soDienThoai?.Trim();
        DanhDauCapNhat();
    }

    public void DoiMatKhauHash(string matKhauHashMoi)
    {
        if (string.IsNullOrWhiteSpace(matKhauHashMoi))
            throw new ArgumentException("Mật khẩu mã hóa mới không được để trống.", nameof(matKhauHashMoi));

        MatKhauHash = matKhauHashMoi;
        DanhDauCapNhat();
    }

    public void DatTrangThaiHoatDong(bool dangHoatDong)
    {
        DangHoatDong = dangHoatDong;
        DanhDauCapNhat();
    }
}
