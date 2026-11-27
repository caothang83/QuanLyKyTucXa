using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Patterns.State;

/// <summary>
/// Trạng thái kết thúc (Đã thanh lý / Đã hủy): chặn mọi chuyển đổi trạng thái tiếp theo.
/// </summary>
public class TerminatedContractState : IContractState
{
    public TrangThaiHopDong TrangThai { get; }

    public TerminatedContractState(TrangThaiHopDong trangThai = TrangThaiHopDong.DaThanhLy)
    {
        TrangThai = trangThai;
    }

    public void GiaHan(HopDong hopDong, DateTime ngayKetThucMoi)
        => throw BuildError(hopDong, "gia hạn");

    public LichSuChuyenPhong ChuyenPhong(HopDong hopDong, int phongMoiId, decimal giaThueMoi, string lyDo, int nguoiThucHienId)
        => throw BuildError(hopDong, "chuyển phòng");

    public void ThanhLy(HopDong hopDong, string? lyDo)
        => throw BuildError(hopDong, "thanh lý");

    public void DanhDauHetHan(HopDong hopDong)
        => throw BuildError(hopDong, "đánh dấu hết hạn");

    public void Huy(HopDong hopDong, string? lyDo)
        => throw BuildError(hopDong, "hủy");

    private BusinessRuleException BuildError(HopDong hopDong, string action)
        => new($"Hợp đồng '{hopDong.MaHopDong}' đang ở trạng thái kết thúc ({TrangThai}), không thể {action}.");
}
