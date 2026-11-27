using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Entities;

public class VaiTro : BaseEntity
{
    public string MaVaiTro { get; private set; } = string.Empty;
    public string TenVaiTro { get; private set; } = string.Empty;
    public VaiTroType LoaiVaiTro { get; private set; }
    public string? MoTa { get; private set; }

    protected VaiTro() { }

    public VaiTro(int id, string maVaiTro, string tenVaiTro, VaiTroType loaiVaiTro, string? moTa = null)
    {
        if (string.IsNullOrWhiteSpace(maVaiTro))
            throw new ArgumentException("Mã vai trò không được để trống.", nameof(maVaiTro));
        if (string.IsNullOrWhiteSpace(tenVaiTro))
            throw new ArgumentException("Tên vai trò không được để trống.", nameof(tenVaiTro));

        Id = id;
        MaVaiTro = maVaiTro.Trim().ToUpperInvariant();
        TenVaiTro = tenVaiTro.Trim();
        LoaiVaiTro = loaiVaiTro;
        MoTa = moTa?.Trim();
    }
}
