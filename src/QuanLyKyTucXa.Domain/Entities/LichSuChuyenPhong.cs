namespace QuanLyKyTucXa.Domain.Entities;

public class LichSuChuyenPhong : BaseEntity
{
    public int HopDongId { get; private set; }
    public int PhongCuId { get; private set; }
    public int PhongMoiId { get; private set; }
    public DateTime NgayChuyen { get; private set; }
    public string LyDo { get; private set; } = string.Empty;
    public int NguoiThucHienId { get; private set; }

    protected LichSuChuyenPhong() { }

    public LichSuChuyenPhong(
        int hopDongId,
        int phongCuId,
        int phongMoiId,
        DateTime ngayChuyen,
        string lyDo,
        int nguoiThucHienId,
        int id = 0)
    {
        if (phongCuId <= 0 || phongMoiId <= 0)
            throw new ArgumentOutOfRangeException(nameof(phongMoiId), "Phòng cũ và phòng mới phải hợp lệ.");
        if (phongCuId == phongMoiId)
            throw new ArgumentException("Phòng mới phải khác phòng cũ.", nameof(phongMoiId));
        if (string.IsNullOrWhiteSpace(lyDo))
            throw new ArgumentException("Lý do chuyển phòng không được để trống.", nameof(lyDo));
        if (nguoiThucHienId <= 0)
            throw new ArgumentOutOfRangeException(nameof(nguoiThucHienId), "Người thực hiện không hợp lệ.");

        Id = id;
        HopDongId = hopDongId;
        PhongCuId = phongCuId;
        PhongMoiId = phongMoiId;
        NgayChuyen = ngayChuyen;
        LyDo = lyDo.Trim();
        NguoiThucHienId = nguoiThucHienId;
    }
}
