using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts;

/// <summary>
/// Hợp đồng truy vấn dữ liệu lưu trú do TV1 cài đặt, TV2 gọi qua DI.
/// </summary>
public interface IContractQueryService
{
    HopDong? GetActiveContractByStudentId(int sinhVienId);
    IReadOnlyList<HopDong> GetActiveContractsByRoomId(int phongId);
    IReadOnlyList<HopDong> GetAllActiveContracts();
    bool IsStudentPolicyEligible(int sinhVienId);
    int CountActiveStudents();
    int CountTotalBeds();
    int CountOccupiedBeds();

    IReadOnlyList<BuildingLookupItem> GetBuildingLookups();
    IReadOnlyList<RoomLookupItem> GetRoomLookups(int? toaNhaId = null);
    IReadOnlyList<ActiveContractLookupItem> GetActiveContractLookups();
}
