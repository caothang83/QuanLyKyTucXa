using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Patterns.State;

/// <summary>
/// Trạng thái Hết hạn: chỉ cho phép gia hạn (quay lại Hiệu lực) hoặc thanh lý.
/// </summary>
public class ExpiredContractState : IContractState
{
    public TrangThaiHopDong TrangThai => TrangThaiHopDong.HetHan;

    public void GiaHan(HopDong hopDong, DateTime ngayKetThucMoi)
    {
        try
        {
            hopDong.GiaHan(ngayKetThucMoi);
            hopDong.CapNhatTrangThai(TrangThaiHopDong.HieuLuc);
        }
        catch (ArgumentException ex)
        {
            throw new ValidationException(ex.Message);
        }
    }

    public LichSuChuyenPhong ChuyenPhong(HopDong hopDong, int phongMoiId, decimal giaThueMoi, string lyDo, int nguoiThucHienId)
    {
        throw new BusinessRuleException($"Hợp đồng '{hopDong.MaHopDong}' đã hết hạn, không thể chuyển phòng. Vui lòng gia hạn trước.");
    }

    public void ThanhLy(HopDong hopDong, string? lyDo)
    {
        hopDong.CapNhatTrangThai(TrangThaiHopDong.DaThanhLy, lyDo);
    }

    public void DanhDauHetHan(HopDong hopDong)
    {
        throw new BusinessRuleException($"Hợp đồng '{hopDong.MaHopDong}' đã ở trạng thái hết hạn.");
    }

    public void Huy(HopDong hopDong, string? lyDo)
    {
        throw new BusinessRuleException($"Hợp đồng '{hopDong.MaHopDong}' đã hết hạn, vui lòng thực hiện thanh lý thay vì hủy.");
    }
}
