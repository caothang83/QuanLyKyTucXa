using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Patterns.State;

/// <summary>
/// Trạng thái Hiệu lực: cho phép gia hạn, chuyển phòng, thanh lý, hết hạn hoặc hủy.
/// </summary>
public class ActiveContractState : IContractState
{
    public TrangThaiHopDong TrangThai => TrangThaiHopDong.HieuLuc;

    public void GiaHan(HopDong hopDong, DateTime ngayKetThucMoi)
    {
        try
        {
            hopDong.GiaHan(ngayKetThucMoi);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException(ex.Message);
        }
    }

    public LichSuChuyenPhong ChuyenPhong(HopDong hopDong, int phongMoiId, decimal giaThueMoi, string lyDo, int nguoiThucHienId)
    {
        try
        {
            return hopDong.ChuyenPhong(phongMoiId, giaThueMoi, lyDo, nguoiThucHienId);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new BusinessRuleException(ex.Message);
        }
    }

    public void ThanhLy(HopDong hopDong, string? lyDo)
    {
        hopDong.CapNhatTrangThai(TrangThaiHopDong.DaThanhLy, lyDo);
    }

    public void DanhDauHetHan(HopDong hopDong)
    {
        hopDong.CapNhatTrangThai(TrangThaiHopDong.HetHan);
    }

    public void Huy(HopDong hopDong, string? lyDo)
    {
        hopDong.CapNhatTrangThai(TrangThaiHopDong.DaHuy, lyDo);
    }
}
