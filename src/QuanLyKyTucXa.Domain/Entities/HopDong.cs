using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Entities;

public class HopDong : BaseEntity
{
    private readonly List<LichSuChuyenPhong> _lichSuChuyenPhongs = new();

    public string MaHopDong { get; private set; } = string.Empty;
    public int SinhVienId { get; private set; }
    public int PhongId { get; private set; }
    public int NguoiLapId { get; private set; }
    public DateTime NgayBatDau { get; private set; }
    public DateTime NgayKetThuc { get; private set; }
    public decimal TienCoc { get; private set; }
    public decimal GiaThueThang { get; private set; }
    public TrangThaiHopDong TrangThai { get; private set; } = TrangThaiHopDong.HieuLuc;
    public string? GhiChu { get; private set; }

    public IReadOnlyList<LichSuChuyenPhong> LichSuChuyenPhongs => _lichSuChuyenPhongs.AsReadOnly();

    protected HopDong() { }

    public HopDong(
        string maHopDong,
        int sinhVienId,
        int phongId,
        int nguoiLapId,
        DateTime ngayBatDau,
        DateTime ngayKetThuc,
        decimal tienCoc,
        decimal giaThueThang,
        TrangThaiHopDong trangThai = TrangThaiHopDong.HieuLuc,
        string? ghiChu = null,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maHopDong))
            throw new ArgumentException("Mã hợp đồng không được để trống.", nameof(maHopDong));
        if (sinhVienId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sinhVienId), "Sinh viên không hợp lệ.");
        if (phongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(phongId), "Phòng không hợp lệ.");
        if (nguoiLapId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiLapId), "Người lập không hợp lệ.");
        if (ngayKetThuc.Date <= ngayBatDau.Date)
            throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu.", nameof(ngayKetThuc));
        if (tienCoc < 0)
            throw new ArgumentOutOfRangeException(nameof(tienCoc), "Tiền cọc không được âm.");
        if (giaThueThang <= 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueThang), "Giá thuê tháng phải lớn hơn 0.");

        Id = id;
        MaHopDong = maHopDong.Trim().ToUpperInvariant();
        SinhVienId = sinhVienId;
        PhongId = phongId;
        NguoiLapId = nguoiLapId;
        NgayBatDau = ngayBatDau.Date;
        NgayKetThuc = ngayKetThuc.Date;
        TienCoc = tienCoc;
        GiaThueThang = giaThueThang;
        TrangThai = trangThai;
        GhiChu = ghiChu?.Trim();
    }

    public void GiaHan(DateTime ngayKetThucMoi)
    {
        if (ngayKetThucMoi.Date <= NgayKetThuc.Date)
            throw new ArgumentException("Ngày kết thúc gia hạn phải lớn hơn ngày kết thúc hiện tại.", nameof(ngayKetThucMoi));

        NgayKetThuc = ngayKetThucMoi.Date;
        DanhDauCapNhat();
    }

    public LichSuChuyenPhong ChuyenPhong(int phongMoiId, decimal giaThueMoi, string lyDo, int nguoiThucHienId)
    {
        if (phongMoiId <= 0)
            throw new ArgumentOutOfRangeException(nameof(phongMoiId), "Phòng mới không hợp lệ.");
        if (phongMoiId == PhongId)
            throw new InvalidOperationException("Phòng mới phải khác phòng hiện tại.");
        if (giaThueMoi <= 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueMoi), "Giá thuê mới phải lớn hơn 0.");

        var lichSu = new LichSuChuyenPhong(Id, PhongId, phongMoiId, DateTime.Now, lyDo, nguoiThucHienId);
        _lichSuChuyenPhongs.Add(lichSu);
        PhongId = phongMoiId;
        GiaThueThang = giaThueMoi;
        DanhDauCapNhat();
        return lichSu;
    }

    public void NapLichSuChuyenPhong(IEnumerable<LichSuChuyenPhong> lichSus)
    {
        ArgumentNullException.ThrowIfNull(lichSus);
        _lichSuChuyenPhongs.Clear();
        _lichSuChuyenPhongs.AddRange(lichSus);
    }

    public void CapNhatTrangThai(TrangThaiHopDong trangThaiMoi, string? ghiChu = null)
    {
        TrangThai = trangThaiMoi;
        if (!string.IsNullOrWhiteSpace(ghiChu))
        {
            GhiChu = ghiChu.Trim();
        }
        DanhDauCapNhat();
    }
}
