using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.BLL.Patterns.State;

/// <summary>
/// GoF State Pattern: Định nghĩa các hành vi hợp lệ theo trạng thái vòng đời Hợp đồng.
/// </summary>
public interface IContractState
{
    TrangThaiHopDong TrangThai { get; }
    void GiaHan(HopDong hopDong, DateTime ngayKetThucMoi);
    LichSuChuyenPhong ChuyenPhong(HopDong hopDong, int phongMoiId, decimal giaThueMoi, string lyDo, int nguoiThucHienId);
    void ThanhLy(HopDong hopDong, string? lyDo);
    void DanhDauHetHan(HopDong hopDong);
    void Huy(HopDong hopDong, string? lyDo);
}

public static class ContractStateResolver
{
    public static IContractState Resolve(TrangThaiHopDong trangThai) => trangThai switch
    {
        TrangThaiHopDong.HieuLuc => new ActiveContractState(),
        TrangThaiHopDong.HetHan => new ExpiredContractState(),
        TrangThaiHopDong.DaThanhLy => new TerminatedContractState(TrangThaiHopDong.DaThanhLy),
        TrangThaiHopDong.DaHuy => new TerminatedContractState(TrangThaiHopDong.DaHuy),
        _ => throw new ArgumentOutOfRangeException(nameof(trangThai), trangThai, "Trạng thái hợp đồng không hợp lệ.")
    };
}
