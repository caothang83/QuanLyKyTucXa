using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV1;

public class ContractServiceTests
{
    private static AuthorizationGuard CreateGuard(VaiTroType role = VaiTroType.QuanLyPhong)
    {
        var guard = new AuthorizationGuard();
        guard.SetCurrentUser(new NguoiDung("staff", "hash", "Nhân viên KTX", (int)role, role, id: 1));
        return guard;
    }

    [Fact]
    public void TerminateContract_WhenBillingStubReportsUnpaidDebt_ThrowsBusinessRuleException()
    {
        // Arrange (Stub IBillingQueryService từ phân hệ TV2 báo còn nợ)
        var contract = new HopDong("HD001", 1, 10, 1, new DateTime(2026, 1, 1), new DateTime(2026, 6, 30), 500_000m, 800_000m, TrangThaiHopDong.HieuLuc, id: 5);
        var room = new Phong("A101", "101", 1, 1, 1, 4, 800_000m, soNguoiDangO: 2, id: 10);
        var uow = new StubUnitOfWork();
        var billingStub = new StubBillingQueryService(hasUnpaidDebt: true, totalUnpaidDebt: 450_000m);

        var service = new ContractService(
            new FakeHopDongRepository(contract),
            new FakePhongRepository(room),
            new FakeToaNhaRepository(),
            new FakeSinhVienRepository(),
            uow,
            new RecordingEventDispatcher(),
            CreateGuard(),
            billingStub);

        // Act & Assert
        var ex = Assert.Throws<BusinessRuleException>(() => service.TerminateContract(5, "Ra trường"));
        Assert.Contains("450", ex.Message);
        Assert.Equal(TrangThaiHopDong.HieuLuc, contract.TrangThai);
        Assert.Equal(2, room.SoNguoiDangO);
        Assert.Equal(0, uow.CommitCount);
    }

    [Fact]
    public void TerminateContract_WhenBillingStubReportsNoDebt_TerminatesAndDecrementsRoomOccupancy()
    {
        // Arrange (Stub IBillingQueryService từ phân hệ TV2 báo hết nợ)
        var contract = new HopDong("HD002", 1, 10, 1, new DateTime(2026, 1, 1), new DateTime(2026, 6, 30), 500_000m, 800_000m, TrangThaiHopDong.HieuLuc, id: 6);
        var room = new Phong("A101", "101", 1, 1, 1, 4, 800_000m, soNguoiDangO: 2, id: 10);
        var uow = new StubUnitOfWork();
        var billingStub = new StubBillingQueryService(hasUnpaidDebt: false, totalUnpaidDebt: 0m);

        var service = new ContractService(
            new FakeHopDongRepository(contract),
            new FakePhongRepository(room),
            new FakeToaNhaRepository(),
            new FakeSinhVienRepository(),
            uow,
            new RecordingEventDispatcher(),
            CreateGuard(),
            billingStub);

        // Act
        service.TerminateContract(6, "Thanh lý đúng hạn");

        // Assert
        Assert.Equal(TrangThaiHopDong.DaThanhLy, contract.TrangThai);
        Assert.Equal(1, room.SoNguoiDangO);
        Assert.Equal(1, uow.CommitCount);
        Assert.Equal(0, uow.RollbackCount);
    }

    [Fact]
    public void CreateContract_ValidInput_IncrementsRoomDispatchesEventAndCommits()
    {
        // Arrange
        var building = new ToaNha("A1", "Tòa A1 Nam", 5, "Nam", id: 1);
        var room = new Phong("A101", "101", 1, 1, 1, 4, 800_000m, soNguoiDangO: 1, id: 10);
        var student = new SinhVien("SV001", "Nguyễn Văn A", new DateTime(2004, 5, 1), "Nam", "012345678901", id: 1);
        var uow = new StubUnitOfWork();
        var dispatcher = new RecordingEventDispatcher();

        var service = new ContractService(
            new FakeHopDongRepository(),
            new FakePhongRepository(room),
            new FakeToaNhaRepository(building),
            new FakeSinhVienRepository(student),
            uow,
            dispatcher,
            CreateGuard());

        // Act
        var contractId = service.CreateContract("HD-NEW-01", 1, 10, new DateTime(2026, 2, 1), new DateTime(2026, 8, 1), 500_000m);

        // Assert
        Assert.True(contractId > 0);
        Assert.Equal(2, room.SoNguoiDangO);
        Assert.Equal(1, uow.CommitCount);
        Assert.Single(dispatcher.DispatchedEvents);
        var evt = Assert.IsType<ContractCreatedEvent>(dispatcher.DispatchedEvents[0]);
        Assert.Equal(contractId, evt.HopDongId);
        Assert.Equal(500_000m, evt.TienCoc);
    }

    [Fact]
    public void CreateContract_WhenEventDispatcherThrows_RollsBackTransaction()
    {
        // Arrange
        var building = new ToaNha("A1", "Tòa A1", 5, "HonHop", id: 1);
        var room = new Phong("A102", "102", 1, 1, 1, 4, 800_000m, soNguoiDangO: 0, id: 11);
        var student = new SinhVien("SV002", "Trần Thị B", new DateTime(2004, 6, 1), "Nu", "012345678902", id: 2);
        var uow = new StubUnitOfWork();

        var service = new ContractService(
            new FakeHopDongRepository(),
            new FakePhongRepository(room),
            new FakeToaNhaRepository(building),
            new FakeSinhVienRepository(student),
            uow,
            new ThrowingEventDispatcher(),
            CreateGuard());

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            service.CreateContract("HD-FAIL-01", 2, 11, new DateTime(2026, 2, 1), new DateTime(2026, 8, 1), 500_000m));
        Assert.Equal(0, uow.CommitCount);
        Assert.Equal(1, uow.RollbackCount);
    }

    [Fact]
    public void CreateContract_WrongGenderBuilding_ThrowsBusinessRuleException()
    {
        // Arrange
        var femaleBuilding = new ToaNha("B1", "Tòa B1 Nữ", 5, "Nu", id: 2);
        var room = new Phong("B101", "101", 2, 1, 1, 4, 800_000m, soNguoiDangO: 0, id: 12);
        var maleStudent = new SinhVien("SV003", "Lê Văn C", new DateTime(2004, 7, 1), "Nam", "012345678903", id: 3);

        var service = new ContractService(
            new FakeHopDongRepository(),
            new FakePhongRepository(room),
            new FakeToaNhaRepository(femaleBuilding),
            new FakeSinhVienRepository(maleStudent),
            new StubUnitOfWork(),
            new RecordingEventDispatcher(),
            CreateGuard());

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            service.CreateContract("HD-GENDER-01", 3, 12, new DateTime(2026, 2, 1), new DateTime(2026, 8, 1), 500_000m));
    }

    // ==================== Hand-written Stubs / Fakes ====================

    private sealed class StubBillingQueryService : IBillingQueryService
    {
        private readonly bool _hasUnpaidDebt;
        private readonly decimal _totalUnpaidDebt;

        public StubBillingQueryService(bool hasUnpaidDebt, decimal totalUnpaidDebt)
        {
            _hasUnpaidDebt = hasUnpaidDebt;
            _totalUnpaidDebt = totalUnpaidDebt;
        }

        public bool HasUnpaidDebt(int hopDongId) => _hasUnpaidDebt;
        public decimal GetTotalUnpaidDebt(int hopDongId) => _totalUnpaidDebt;
        public decimal GetTotalRevenue(int thang, int nam) => 0m;
        public decimal GetTotalOutstandingDebt() => _totalUnpaidDebt;
        public int CountOverdueInvoices() => _hasUnpaidDebt ? 1 : 0;
    }

    internal sealed class StubUnitOfWork : IUnitOfWork
    {
        public bool IsInTransaction { get; private set; }
        public int CommitCount { get; private set; }
        public int RollbackCount { get; private set; }

        public void BeginTransaction() => IsInTransaction = true;
        public void Commit() { IsInTransaction = false; CommitCount++; }
        public void Rollback() { IsInTransaction = false; RollbackCount++; }
        public void Dispose() { }
    }

    internal sealed class RecordingEventDispatcher : IDomainEventDispatcher
    {
        public List<IDomainEvent> DispatchedEvents { get; } = new();
        public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent => DispatchedEvents.Add(domainEvent);
    }

    private sealed class ThrowingEventDispatcher : IDomainEventDispatcher
    {
        public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent
            => throw new InvalidOperationException("Simulated downstream failure.");
    }

    internal sealed class FakeHopDongRepository : IHopDongRepository
    {
        private readonly List<HopDong> _items = new();
        private readonly List<LichSuChuyenPhong> _history = new();
        private int _nextId = 1;

        public FakeHopDongRepository(params HopDong[] seed)
        {
            _items.AddRange(seed);
            if (_items.Count > 0) _nextId = _items.Max(x => x.Id) + 1;
        }

        public HopDong? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
        public HopDong? GetActiveBySinhVienId(int sinhVienId) => _items.FirstOrDefault(x => x.SinhVienId == sinhVienId && x.TrangThai == TrangThaiHopDong.HieuLuc);
        public IReadOnlyList<HopDong> GetAll() => _items.ToList();
        public IReadOnlyList<HopDong> GetByTrangThai(TrangThaiHopDong trangThai) => _items.Where(x => x.TrangThai == trangThai).ToList();
        public IReadOnlyList<HopDong> GetActiveByPhongId(int phongId) => _items.Where(x => x.PhongId == phongId && x.TrangThai == TrangThaiHopDong.HieuLuc).ToList();
        public IReadOnlyList<HopDong> GetExpiringWithinDays(int days) => _items.Where(x => x.TrangThai == TrangThaiHopDong.HieuLuc && x.NgayKetThuc <= DateTime.Today.AddDays(days)).ToList();
        public IReadOnlyList<LichSuChuyenPhong> GetLichSuChuyenPhong(int hopDongId) => _history.Where(x => x.HopDongId == hopDongId).ToList();
        public int Add(HopDong hopDong) { hopDong.GanId(_nextId++); _items.Add(hopDong); return hopDong.Id; }
        public void Update(HopDong hopDong) { }
        public int AddLichSuChuyenPhong(LichSuChuyenPhong lichSu) { lichSu.GanId(_history.Count + 1); _history.Add(lichSu); return lichSu.Id; }
    }

    internal sealed class FakePhongRepository : IPhongRepository
    {
        private readonly List<Phong> _rooms = new();
        private readonly List<LoaiPhong> _types = new();

        public FakePhongRepository(params Phong[] rooms) => _rooms.AddRange(rooms);

        public void AddRoomType(LoaiPhong type) => _types.Add(type);
        public Phong? GetById(int id) => _rooms.FirstOrDefault(r => r.Id == id);
        public Phong? GetByCode(string maPhong) => _rooms.FirstOrDefault(r => r.MaPhong.Equals(maPhong, StringComparison.OrdinalIgnoreCase));
        public IReadOnlyList<Phong> GetAll() => _rooms.ToList();
        public IReadOnlyList<Phong> GetByToaNhaId(int toaNhaId) => _rooms.Where(r => r.ToaNhaId == toaNhaId).ToList();
        public IReadOnlyList<Phong> Search(int? toaNhaId, TrangThaiPhong? trangThai, string? keyword) => _rooms.ToList();
        public IReadOnlyList<LoaiPhong> GetAllLoaiPhongs() => _types.ToList();
        public LoaiPhong? GetLoaiPhongById(int loaiPhongId) => _types.FirstOrDefault(t => t.Id == loaiPhongId);
        public int Add(Phong phong) { phong.GanId(_rooms.Count + 1); _rooms.Add(phong); return phong.Id; }
        public void Update(Phong phong) { }
        public void Delete(int id) => _rooms.RemoveAll(r => r.Id == id);
    }

    internal sealed class FakeToaNhaRepository : IToaNhaRepository
    {
        private readonly List<ToaNha> _items = new();
        public FakeToaNhaRepository(params ToaNha[] items) => _items.AddRange(items);

        public ToaNha? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
        public ToaNha? GetByCode(string maToaNha) => _items.FirstOrDefault(x => x.MaToaNha.Equals(maToaNha, StringComparison.OrdinalIgnoreCase));
        public IReadOnlyList<ToaNha> GetAll() => _items.ToList();
        public int Add(ToaNha toaNha) { toaNha.GanId(_items.Count + 1); _items.Add(toaNha); return toaNha.Id; }
        public void Update(ToaNha toaNha) { }
        public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
    }

    private sealed class FakeSinhVienRepository : ISinhVienRepository
    {
        private readonly List<SinhVien> _items = new();
        public FakeSinhVienRepository(params SinhVien[] items) => _items.AddRange(items);

        public SinhVien? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
        public SinhVien? GetByMaSinhVien(string maSinhVien) => _items.FirstOrDefault(x => x.MaSinhVien.Equals(maSinhVien, StringComparison.OrdinalIgnoreCase));
        public IReadOnlyList<SinhVien> GetAll() => _items.ToList();
        public IReadOnlyList<SinhVien> Search(string? keyword, string? khoa, string? gioiTinh, bool? dienChinhSach) => _items.ToList();
        public int Add(SinhVien sinhVien) { sinhVien.GanId(_items.Count + 1); _items.Add(sinhVien); return sinhVien.Id; }
        public void Update(SinhVien sinhVien) { }
        public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
    }
}
