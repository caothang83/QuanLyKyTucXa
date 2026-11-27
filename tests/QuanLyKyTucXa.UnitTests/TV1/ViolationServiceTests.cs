using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV1;

public class ViolationServiceTests
{
    private static AuthorizationGuard CreateGuard()
    {
        var guard = new AuthorizationGuard();
        guard.SetCurrentUser(new NguoiDung("qlp", "hash", "Quản lý phòng", 2, VaiTroType.QuanLyPhong, id: 2));
        return guard;
    }

    [Fact]
    public void RecordViolation_WithPositiveFine_DispatchesViolationRecordedEventAndCommits()
    {
        // Arrange
        var contract = new HopDong("HD010", 5, 10, 1, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), 500_000m, 800_000m, TrangThaiHopDong.HieuLuc, id: 10);
        var uow = new ContractServiceTests.StubUnitOfWork();
        var dispatcher = new ContractServiceTests.RecordingEventDispatcher();
        var service = new ViolationService(
            new FakeViPhamRepository(),
            new ContractServiceTests.FakeHopDongRepository(contract),
            uow,
            dispatcher,
            CreateGuard());

        // Act
        var violationId = service.RecordViolation(10, "Hư hỏng tài sản", "Vỡ bóng đèn phòng", new DateTime(2026, 3, 15), 150_000m);

        // Assert
        Assert.True(violationId > 0);
        Assert.Equal(1, uow.CommitCount);
        Assert.Single(dispatcher.DispatchedEvents);
        var evt = Assert.IsType<ViolationRecordedEvent>(dispatcher.DispatchedEvents[0]);
        Assert.Equal(violationId, evt.ViPhamId);
        Assert.Equal(150_000m, evt.MucPhat);
    }

    [Fact]
    public void RecordViolation_WithZeroFine_DoesNotDispatchEvent()
    {
        // Arrange
        var contract = new HopDong("HD011", 5, 10, 1, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), 500_000m, 800_000m, TrangThaiHopDong.HieuLuc, id: 11);
        var dispatcher = new ContractServiceTests.RecordingEventDispatcher();
        var service = new ViolationService(
            new FakeViPhamRepository(),
            new ContractServiceTests.FakeHopDongRepository(contract),
            new ContractServiceTests.StubUnitOfWork(),
            dispatcher,
            CreateGuard());

        // Act
        service.RecordViolation(11, "Nhắc nhở giờ giấc", "Về muộn lần đầu", new DateTime(2026, 3, 16), 0m);

        // Assert
        Assert.Empty(dispatcher.DispatchedEvents);
    }

    [Fact]
    public void RecordViolation_OnTerminatedContract_ThrowsBusinessRuleException()
    {
        // Arrange
        var contract = new HopDong("HD012", 5, 10, 1, new DateTime(2026, 1, 1), new DateTime(2026, 6, 30), 500_000m, 800_000m, TrangThaiHopDong.DaThanhLy, id: 12);
        var service = new ViolationService(
            new FakeViPhamRepository(),
            new ContractServiceTests.FakeHopDongRepository(contract),
            new ContractServiceTests.StubUnitOfWork(),
            new ContractServiceTests.RecordingEventDispatcher(),
            CreateGuard());

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            service.RecordViolation(12, "Nội quy", "Vi phạm sau khi thanh lý", new DateTime(2026, 7, 1), 100_000m));
    }

    private sealed class FakeViPhamRepository : IViPhamRepository
    {
        private readonly List<ViPhamKyLuat> _items = new();
        public ViPhamKyLuat? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
        public IReadOnlyList<ViPhamKyLuat> GetAll() => _items.ToList();
        public IReadOnlyList<ViPhamKyLuat> GetBySinhVienId(int sinhVienId) => _items.Where(x => x.SinhVienId == sinhVienId).ToList();
        public IReadOnlyList<ViPhamKyLuat> GetByHopDongId(int hopDongId) => _items.Where(x => x.HopDongId == hopDongId).ToList();
        public IReadOnlyList<ViPhamKyLuat> GetUnbilledByHopDongId(int hopDongId) => _items.Where(x => x.HopDongId == hopDongId && !x.DaChuyenHoaDon && x.MucPhat > 0).ToList();
        public int Add(ViPhamKyLuat viPham) { viPham.GanId(_items.Count + 1); _items.Add(viPham); return viPham.Id; }
        public void Update(ViPhamKyLuat viPham) { }
    }
}
