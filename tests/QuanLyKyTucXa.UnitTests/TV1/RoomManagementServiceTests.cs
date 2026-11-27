using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV1;

public class RoomManagementServiceTests
{
    private static AuthorizationGuard CreateGuard(VaiTroType role)
    {
        var guard = new AuthorizationGuard();
        guard.SetCurrentUser(new NguoiDung("user", "hash", "Test User", (int)role, role, id: 1));
        return guard;
    }

    [Fact]
    public void DeleteBuilding_WhenRoomsExist_ThrowsBusinessRuleException()
    {
        // Arrange
        var building = new ToaNha("A1", "Tòa A1", 5, "Nam", id: 1);
        var room = new Phong("A101", "101", 1, 1, 1, 4, 800_000m, id: 10);
        var service = new RoomManagementService(
            new ContractServiceTests.FakeToaNhaRepository(building),
            new ContractServiceTests.FakePhongRepository(room),
            CreateGuard(VaiTroType.Admin));

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => service.DeleteBuilding(1));
    }

    [Fact]
    public void DeleteRoom_WhenOccupied_ThrowsBusinessRuleException()
    {
        // Arrange
        var room = new Phong("A101", "101", 1, 1, 1, 4, 800_000m, soNguoiDangO: 1, id: 10);
        var service = new RoomManagementService(
            new ContractServiceTests.FakeToaNhaRepository(),
            new ContractServiceTests.FakePhongRepository(room),
            CreateGuard(VaiTroType.QuanLyPhong));

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => service.DeleteRoom(10));
    }

    [Fact]
    public void CreateRoom_ByKeToanDichVuRole_ThrowsUnauthorizedAccessAppException()
    {
        // Arrange (RBAC: Kế toán dịch vụ không có quyền tạo phòng)
        var building = new ToaNha("A1", "Tòa A1", 5, "Nam", id: 1);
        var roomRepo = new ContractServiceTests.FakePhongRepository();
        roomRepo.AddRoomType(new LoaiPhong("LP4", "Phòng 4 người", 4, 800_000m, id: 1));

        var service = new RoomManagementService(
            new ContractServiceTests.FakeToaNhaRepository(building),
            roomRepo,
            CreateGuard(VaiTroType.KeToanDichVu));

        // Act & Assert
        Assert.Throws<UnauthorizedAccessAppException>(() =>
            service.CreateRoom("A105", "105", 1, 1, 1));
    }
}
