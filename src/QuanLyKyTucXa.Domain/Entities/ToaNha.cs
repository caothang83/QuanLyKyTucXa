namespace QuanLyKyTucXa.Domain.Entities;

public class ToaNha : BaseEntity
{
    private readonly List<Phong> _phongs = new();

    public string MaToaNha { get; private set; } = string.Empty;
    public string TenToaNha { get; private set; } = string.Empty;
    public int SoTang { get; private set; }
    public string GioiTinhQuyDinh { get; private set; } = "HonHop";
    public string? MoTa { get; private set; }

    public IReadOnlyList<Phong> Phongs => _phongs.AsReadOnly();

    protected ToaNha() { }

    public ToaNha(string maToaNha, string tenToaNha, int soTang, string gioiTinhQuyDinh = "HonHop", string? moTa = null, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maToaNha))
            throw new ArgumentException("Mã tòa nhà không được để trống.", nameof(maToaNha));
        if (string.IsNullOrWhiteSpace(tenToaNha))
            throw new ArgumentException("Tên tòa nhà không được để trống.", nameof(tenToaNha));
        if (soTang <= 0)
            throw new ArgumentOutOfRangeException(nameof(soTang), "Số tầng phải lớn hơn 0.");

        Id = id;
        MaToaNha = maToaNha.Trim().ToUpperInvariant();
        TenToaNha = tenToaNha.Trim();
        SoTang = soTang;
        GioiTinhQuyDinh = string.IsNullOrWhiteSpace(gioiTinhQuyDinh) ? "HonHop" : gioiTinhQuyDinh.Trim();
        MoTa = moTa?.Trim();
    }

    public void CapNhat(string tenToaNha, int soTang, string gioiTinhQuyDinh, string? moTa)
    {
        if (string.IsNullOrWhiteSpace(tenToaNha))
            throw new ArgumentException("Tên tòa nhà không được để trống.", nameof(tenToaNha));
        if (soTang <= 0)
            throw new ArgumentOutOfRangeException(nameof(soTang), "Số tầng phải lớn hơn 0.");

        TenToaNha = tenToaNha.Trim();
        SoTang = soTang;
        GioiTinhQuyDinh = string.IsNullOrWhiteSpace(gioiTinhQuyDinh) ? "HonHop" : gioiTinhQuyDinh.Trim();
        MoTa = moTa?.Trim();
        DanhDauCapNhat();
    }

    public void ThemPhong(Phong phong)
    {
        ArgumentNullException.ThrowIfNull(phong);
        if (_phongs.Any(p => p.MaPhong.Equals(phong.MaPhong, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Phòng {phong.MaPhong} đã tồn tại trong tòa nhà {MaToaNha}.");

        _phongs.Add(phong);
    }
}
