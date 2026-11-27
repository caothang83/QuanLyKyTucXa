using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Entities;

public class HoaDon : BaseEntity
{
    private readonly List<ChiTietHoaDon> _chiTiets = new();
    private readonly List<PhieuThu> _phieuThus = new();

    public string MaHoaDon { get; private set; } = string.Empty;
    public int HopDongId { get; private set; }
    public int PhongId { get; private set; }
    public int SinhVienId { get; private set; }
    public int Thang { get; private set; }
    public int Nam { get; private set; }
    public DateTime NgayLap { get; private set; }
    public DateTime HanThanhToan { get; private set; }
    public int NguoiLapId { get; private set; }
    public TrangThaiHoaDon TrangThai { get; private set; } = TrangThaiHoaDon.ChuaThanhToan;
    public string? GhiChu { get; private set; }

    public IReadOnlyList<ChiTietHoaDon> ChiTiets => _chiTiets.AsReadOnly();
    public IReadOnlyList<PhieuThu> PhieuThus => _phieuThus.AsReadOnly();

    public decimal TongTien => _chiTiets.Sum(c => c.ThanhTien);
    public decimal DaThanhToan => _phieuThus.Sum(p => p.SoTienThu);
    public decimal ConNo => Math.Max(0, TongTien - DaThanhToan);

    protected HoaDon() { }

    public HoaDon(
        string maHoaDon,
        int hopDongId,
        int phongId,
        int sinhVienId,
        int thang,
        int nam,
        DateTime ngayLap,
        DateTime hanThanhToan,
        int nguoiLapId,
        TrangThaiHoaDon trangThai = TrangThaiHoaDon.ChuaThanhToan,
        string? ghiChu = null,
        int id = 0)
    {
        if (string.IsNullOrWhiteSpace(maHoaDon))
            throw new ArgumentException("Mã hóa đơn không được để trống.", nameof(maHoaDon));
        if (hopDongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(hopDongId), "Hợp đồng không hợp lệ.");
        if (phongId <= 0)
            throw new ArgumentOutOfRangeException(nameof(phongId), "Phòng không hợp lệ.");
        if (sinhVienId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sinhVienId), "Sinh viên không hợp lệ.");
        if (thang < 1 || thang > 12)
            throw new ArgumentOutOfRangeException(nameof(thang), "Tháng phải nằm trong khoảng 1–12.");
        if (nam < 2000)
            throw new ArgumentOutOfRangeException(nameof(nam), "Năm không hợp lệ.");
        if (hanThanhToan.Date < ngayLap.Date)
            throw new ArgumentException("Hạn thanh toán không được trước ngày lập.", nameof(hanThanhToan));
        if (nguoiLapId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiLapId), "Người lập không hợp lệ.");

        Id = id;
        MaHoaDon = maHoaDon.Trim().ToUpperInvariant();
        HopDongId = hopDongId;
        PhongId = phongId;
        SinhVienId = sinhVienId;
        Thang = thang;
        Nam = nam;
        NgayLap = ngayLap;
        HanThanhToan = hanThanhToan.Date;
        NguoiLapId = nguoiLapId;
        TrangThai = trangThai;
        GhiChu = ghiChu?.Trim();
    }

    public void ThemChiTiet(ChiTietHoaDon chiTiet)
    {
        ArgumentNullException.ThrowIfNull(chiTiet);
        if (TrangThai is TrangThaiHoaDon.DaThanhToan or TrangThaiHoaDon.DaHuy)
            throw new InvalidOperationException("Không thể thêm chi tiết vào hóa đơn đã thanh toán hoặc đã hủy.");

        _chiTiets.Add(chiTiet);
        CapNhatTrangThaiTheoThanhToan();
    }

    public void GhiNhanThanhToan(PhieuThu phieuThu)
    {
        ArgumentNullException.ThrowIfNull(phieuThu);
        if (TrangThai == TrangThaiHoaDon.DaHuy)
            throw new InvalidOperationException("Không thể thu tiền cho hóa đơn đã hủy.");
        if (TrangThai == TrangThaiHoaDon.DaThanhToan)
            throw new InvalidOperationException("Hóa đơn đã được thanh toán đủ.");
        if (phieuThu.SoTienThu > ConNo)
            throw new InvalidOperationException($"Số tiền thu ({phieuThu.SoTienThu:N0}) vượt quá số tiền còn nợ ({ConNo:N0}).");

        _phieuThus.Add(phieuThu);
        CapNhatTrangThaiTheoThanhToan();
    }

    public void NapDuLieuLienKet(IEnumerable<ChiTietHoaDon> chiTiets, IEnumerable<PhieuThu> phieuThus)
    {
        ArgumentNullException.ThrowIfNull(chiTiets);
        ArgumentNullException.ThrowIfNull(phieuThus);
        _chiTiets.Clear();
        _chiTiets.AddRange(chiTiets);
        _phieuThus.Clear();
        _phieuThus.AddRange(phieuThus);
    }

    public void DanhDauQuaHan()
    {
        if (TrangThai is TrangThaiHoaDon.ChuaThanhToan or TrangThaiHoaDon.ThanhToanMotPhan && DateTime.Today > HanThanhToan.Date)
        {
            TrangThai = TrangThaiHoaDon.QuaHan;
            DanhDauCapNhat();
        }
    }

    public void HuyHoaDon(string? lyDo = null)
    {
        if (DaThanhToan > 0)
            throw new InvalidOperationException("Không thể hủy hóa đơn đã có phiếu thu thanh toán.");

        TrangThai = TrangThaiHoaDon.DaHuy;
        if (!string.IsNullOrWhiteSpace(lyDo))
        {
            GhiChu = lyDo.Trim();
        }
        DanhDauCapNhat();
    }

    private void CapNhatTrangThaiTheoThanhToan()
    {
        if (TrangThai == TrangThaiHoaDon.DaHuy)
            return;

        if (TongTien > 0 && DaThanhToan >= TongTien)
            TrangThai = TrangThaiHoaDon.DaThanhToan;
        else if (DaThanhToan > 0)
            TrangThai = TrangThaiHoaDon.ThanhToanMotPhan;
        else if (DateTime.Today > HanThanhToan.Date)
            TrangThai = TrangThaiHoaDon.QuaHan;
        else
            TrangThai = TrangThaiHoaDon.ChuaThanhToan;

        DanhDauCapNhat();
    }
}
