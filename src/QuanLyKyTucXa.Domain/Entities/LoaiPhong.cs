namespace QuanLyKyTucXa.Domain.Entities;

public class LoaiPhong : BaseEntity
{
    public string MaLoaiPhong { get; private set; } = string.Empty;
    public string TenLoaiPhong { get; private set; } = string.Empty;
    public int SucChuaToiDa { get; private set; }
    public decimal GiaThueThang { get; private set; }
    public string? MoTa { get; private set; }

    protected LoaiPhong() { }

    public LoaiPhong(string maLoaiPhong, string tenLoaiPhong, int sucChuaToiDa, decimal giaThueThang, string? moTa = null, int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maLoaiPhong))
            throw new ArgumentException("Mã loại phòng không được để trống.", nameof(maLoaiPhong));
        if (string.IsNullOrWhiteSpace(tenLoaiPhong))
            throw new ArgumentException("Tên loại phòng không được để trống.", nameof(tenLoaiPhong));
        if (sucChuaToiDa <= 0)
            throw new ArgumentOutOfRangeException(nameof(sucChuaToiDa), "Sức chứa tối đa phải lớn hơn 0.");
        if (giaThueThang < 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueThang), "Giá thuê tháng không được âm.");

        Id = id;
        MaLoaiPhong = maLoaiPhong.Trim().ToUpperInvariant();
        TenLoaiPhong = tenLoaiPhong.Trim();
        SucChuaToiDa = sucChuaToiDa;
        GiaThueThang = giaThueThang;
        MoTa = moTa?.Trim();
    }

    public void CapNhat(string tenLoaiPhong, int sucChuaToiDa, decimal giaThueThang, string? moTa)
    {
        if (string.IsNullOrWhiteSpace(tenLoaiPhong))
            throw new ArgumentException("Tên loại phòng không được để trống.", nameof(tenLoaiPhong));
        if (sucChuaToiDa <= 0)
            throw new ArgumentOutOfRangeException(nameof(sucChuaToiDa), "Sức chứa tối đa phải lớn hơn 0.");
        if (giaThueThang < 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueThang), "Giá thuê tháng không được âm.");

        TenLoaiPhong = tenLoaiPhong.Trim();
        SucChuaToiDa = sucChuaToiDa;
        GiaThueThang = giaThueThang;
        MoTa = moTa?.Trim();
        DanhDauCapNhat();
    }
}
