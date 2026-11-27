using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Entities;

public class Phong : BaseEntity
{
    public string MaPhong { get; private set; } = string.Empty;
    public string SoPhong { get; private set; } = string.Empty;
    public int ToaNhaId { get; private set; }
    public int LoaiPhongId { get; private set; }
    public int Tang { get; private set; }
    public int SucChua { get; private set; }
    public int SoNguoiDangO { get; private set; }
    public decimal GiaThueThang { get; private set; }
    public TrangThaiPhong TrangThai { get; private set; } = TrangThaiPhong.ConTrong;

    public bool ConChoTrong => TrangThai == TrangThaiPhong.ConTrong && SoNguoiDangO < SucChua;
    public int SoChoTrong => Math.Max(0, SucChua - SoNguoiDangO);

    protected Phong() { }

    public Phong(
        string maPhong,
        string soPhong,
        int toaNhaId,
        int loaiPhongId,
        int tang,
        int sucChua,
        decimal giaThueThang,
        int soNguoiDangO = 0,
        TrangThaiPhong? trangThai = null,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maPhong))
            throw new ArgumentException("Mã phòng không được để trống.", nameof(maPhong));
        if (string.IsNullOrWhiteSpace(soPhong))
            throw new ArgumentException("Số phòng không được để trống.", nameof(soPhong));
        if (toaNhaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(toaNhaId), "Tòa nhà không hợp lệ.");
        if (loaiPhongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(loaiPhongId), "Loại phòng không hợp lệ.");
        if (tang <= 0)
            throw new ArgumentOutOfRangeException(nameof(tang), "Tầng phải lớn hơn 0.");
        if (sucChua <= 0)
            throw new ArgumentOutOfRangeException(nameof(sucChua), "Sức chứa phải lớn hơn 0.");
        if (soNguoiDangO < 0 || soNguoiDangO > sucChua)
            throw new ArgumentOutOfRangeException(nameof(soNguoiDangO), "Số người đang ở phải nằm trong khoảng [0, Sức chứa].");
        if (giaThueThang < 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueThang), "Giá thuê tháng không được âm.");

        Id = id;
        MaPhong = maPhong.Trim().ToUpperInvariant();
        SoPhong = soPhong.Trim();
        ToaNhaId = toaNhaId;
        LoaiPhongId = loaiPhongId;
        Tang = tang;
        SucChua = sucChua;
        SoNguoiDangO = soNguoiDangO;
        GiaThueThang = giaThueThang;
        TrangThai = trangThai ?? (soNguoiDangO >= sucChua ? TrangThaiPhong.DaDay : TrangThaiPhong.ConTrong);
    }

    public void TangSoNguoiO()
    {
        if (TrangThai == TrangThaiPhong.BaoTri)
            throw new InvalidOperationException($"Phòng {MaPhong} đang bảo trì, không thể tiếp nhận sinh viên.");
        if (SoNguoiDangO >= SucChua)
            throw new InvalidOperationException($"Phòng {MaPhong} đã đạt sức chứa tối đa ({SucChua}).");

        SoNguoiDangO++;
        TrangThai = SoNguoiDangO >= SucChua ? TrangThaiPhong.DaDay : TrangThaiPhong.ConTrong;
        DanhDauCapNhat();
    }

    public void GiamSoNguoiO()
    {
        if (SoNguoiDangO <= 0)
            throw new InvalidOperationException($"Phòng {MaPhong} hiện không có sinh viên nào.");

        SoNguoiDangO--;
        if (TrangThai != TrangThaiPhong.BaoTri)
        {
            TrangThai = TrangThaiPhong.ConTrong;
        }
        DanhDauCapNhat();
    }

    public void ChuyenBaoTri()
    {
        if (SoNguoiDangO > 0)
            throw new InvalidOperationException($"Không thể chuyển phòng {MaPhong} sang bảo trì khi vẫn còn {SoNguoiDangO} sinh viên đang ở.");

        TrangThai = TrangThaiPhong.BaoTri;
        DanhDauCapNhat();
    }

    public void KetThucBaoTri()
    {
        if (TrangThai != TrangThaiPhong.BaoTri)
            return;

        TrangThai = SoNguoiDangO >= SucChua ? TrangThaiPhong.DaDay : TrangThaiPhong.ConTrong;
        DanhDauCapNhat();
    }
}
