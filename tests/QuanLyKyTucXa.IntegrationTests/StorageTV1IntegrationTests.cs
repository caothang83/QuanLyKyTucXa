using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Patterns.Observer;
using QuanLyKyTucXa.BLL.Patterns.Strategy;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.DAL.Repositories;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.IntegrationTests;

/// <summary>
/// Bộ Integration Tests của TV1 chạy trực tiếp trên SQL Server thật (QuanLyKyTucXa):
/// Kiểm chứng lập/thanh lý HĐ, ACID Rollback, chuyển phòng, RBAC 3 vai trò và luồng liên phân hệ TV1 → TV2.
/// </summary>
public class StorageTV1IntegrationTests
{
    private static string GetConnectionString()
    {
        var env = Environment.GetEnvironmentVariable("QLKTX_TEST_CONNECTION");
        if (!string.IsNullOrWhiteSpace(env))
            return env;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        return config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Không tìm thấy DefaultConnection trong appsettings.json.");
    }

    private static (int UserId, int RoomTypeId) EnsureBaseSeed(SqlUnitOfWork uow, string tag)
    {
        const string ensureRolesSql = @"
            IF NOT EXISTS (SELECT 1 FROM VAI_TRO WHERE Id = 1)
                INSERT INTO VAI_TRO (Id, MaVaiTro, TenVaiTro, LoaiVaiTro) VALUES (1, N'ADMIN', N'Quản trị viên', 1);
            IF NOT EXISTS (SELECT 1 FROM VAI_TRO WHERE Id = 2)
                INSERT INTO VAI_TRO (Id, MaVaiTro, TenVaiTro, LoaiVaiTro) VALUES (2, N'QLP', N'Quản lý phòng', 2);
            IF NOT EXISTS (SELECT 1 FROM VAI_TRO WHERE Id = 3)
                INSERT INTO VAI_TRO (Id, MaVaiTro, TenVaiTro, LoaiVaiTro) VALUES (3, N'KTDV', N'Kế toán dịch vụ', 3);";
        using (var cmd = uow.CreateCommand(ensureRolesSql))
            cmd.ExecuteNonQuery();

        var hasher = new PasswordHasher();
        var userRepo = new NguoiDungRepository(uow);
        var userId = userRepo.Add(new NguoiDung($"it_admin_{tag}", hasher.Hash("Admin@123"), "Admin Test", 1, VaiTroType.Admin));

        int roomTypeId;
        const string insertRoomTypeSql = @"
            INSERT INTO LOAI_PHONG (MaLoaiPhong, TenLoaiPhong, SucChuaToiDa, GiaThueThang)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Phòng 4 người IT', 4, 800000);";
        using (var cmd = uow.CreateCommand(insertRoomTypeSql))
        {
            cmd.Parameters.AddWithValue("@Ma", $"LP_{tag}");
            roomTypeId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return (userId, roomTypeId);
    }

    private static void CleanupTestData(SqlUnitOfWork uow, int? contractId, int? studentId, int[] roomIds, int? buildingId, int? roomTypeId, int? userId)
    {
        if (contractId.HasValue)
        {
            ExecDelete(uow, "DELETE FROM PHIEU_THU WHERE HoaDonId IN (SELECT Id FROM HOA_DON WHERE HopDongId = @Id)", contractId.Value);
            ExecDelete(uow, "DELETE FROM CHI_TIET_HOA_DON WHERE HoaDonId IN (SELECT Id FROM HOA_DON WHERE HopDongId = @Id)", contractId.Value);
            ExecDelete(uow, "DELETE FROM VI_PHAM_KY_LUAT WHERE HopDongId = @Id", contractId.Value);
            ExecDelete(uow, "DELETE FROM HOA_DON WHERE HopDongId = @Id", contractId.Value);
            ExecDelete(uow, "DELETE FROM LICH_SU_CHUYEN_PHONG WHERE HopDongId = @Id", contractId.Value);
            ExecDelete(uow, "DELETE FROM HOP_DONG WHERE Id = @Id", contractId.Value);
        }

        if (studentId.HasValue)
            ExecDelete(uow, "DELETE FROM SINH_VIEN WHERE Id = @Id", studentId.Value);

        foreach (var rid in roomIds)
            ExecDelete(uow, "DELETE FROM PHONG WHERE Id = @Id", rid);

        if (buildingId.HasValue)
            ExecDelete(uow, "DELETE FROM TOA_NHA WHERE Id = @Id", buildingId.Value);

        if (roomTypeId.HasValue)
            ExecDelete(uow, "DELETE FROM LOAI_PHONG WHERE Id = @Id", roomTypeId.Value);

        if (userId.HasValue)
            ExecDelete(uow, "DELETE FROM NGUOI_DUNG WHERE Id = @Id", userId.Value);
    }

    private static void ExecDelete(SqlUnitOfWork uow, string sql, int id)
    {
        using var cmd = uow.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static AuthorizationGuard CreateGuard(int userId, VaiTroType role)
    {
        var guard = new AuthorizationGuard();
        guard.SetCurrentUser(new NguoiDung($"u_{userId}", "hash", "Test User", (int)role, role, id: userId));
        return guard;
    }

    [Fact]
    public void CreateAndTerminateContract_EndToEnd_UpdatesDatabaseAndRoomOccupancy()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);

        int? userId = null, roomTypeId = null, buildingId = null, roomId = null, studentId = null, contractId = null;
        try
        {
            (userId, roomTypeId) = EnsureBaseSeed(uow, tag);
            var guard = CreateGuard(userId.Value, VaiTroType.QuanLyPhong);

            var toaNhaRepo = new ToaNhaRepository(uow);
            var phongRepo = new PhongRepository(uow);
            var svRepo = new SinhVienRepository(uow);
            var hdRepo = new HopDongRepository(uow);

            var roomService = new RoomManagementService(toaNhaRepo, phongRepo, guard);
            var studentService = new StudentService(svRepo, guard);
            var contractService = new ContractService(hdRepo, phongRepo, toaNhaRepo, svRepo, uow, new NoOpDispatcher(), guard);

            buildingId = roomService.CreateBuilding($"T_{tag}", $"Tòa Test {tag}", 5, "Nam");
            roomId = roomService.CreateRoom($"P_{tag}", $"101_{tag}", buildingId.Value, roomTypeId.Value, 1);
            studentId = studentService.CreateStudent($"SV_{tag}", "Nguyễn Văn Integration", new DateTime(2004, 1, 15), "Nam", $"099{tag}001");

            // Act 1: Lập hợp đồng
            contractId = contractService.CreateContract($"HD_{tag}", studentId.Value, roomId.Value, DateTime.Today, DateTime.Today.AddMonths(6), 500_000m);

            // Assert 1: DB ghi nhận HĐ Hiệu lực & phòng tăng sĩ số lên 1
            var roomAfterCreate = phongRepo.GetById(roomId.Value);
            var contractAfterCreate = hdRepo.GetById(contractId.Value);
            Assert.NotNull(roomAfterCreate);
            Assert.NotNull(contractAfterCreate);
            Assert.Equal(1, roomAfterCreate!.SoNguoiDangO);
            Assert.Equal(TrangThaiHopDong.HieuLuc, contractAfterCreate!.TrangThai);

            // Act 2: Thanh lý hợp đồng
            contractService.TerminateContract(contractId.Value, "Hoàn thành kỳ học");

            // Assert 2: HĐ chuyển DaThanhLy & phòng giảm sĩ số về 0
            var roomAfterTerminate = phongRepo.GetById(roomId.Value);
            var contractAfterTerminate = hdRepo.GetById(contractId.Value);
            Assert.Equal(0, roomAfterTerminate!.SoNguoiDangO);
            Assert.Equal(TrangThaiHopDong.DaThanhLy, contractAfterTerminate!.TrangThai);
        }
        finally
        {
            CleanupTestData(uow, contractId, studentId, roomId.HasValue ? new[] { roomId.Value } : Array.Empty<int>(), buildingId, roomTypeId, userId);
        }
    }

    [Fact]
    public void CreateContract_WhenErrorOccursMidTransaction_RollsBackAllTablesCleanly()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);

        int? userId = null, roomTypeId = null, buildingId = null, roomId = null, studentId = null;
        try
        {
            (userId, roomTypeId) = EnsureBaseSeed(uow, tag);
            var guard = CreateGuard(userId.Value, VaiTroType.QuanLyPhong);

            var toaNhaRepo = new ToaNhaRepository(uow);
            var phongRepo = new PhongRepository(uow);
            var svRepo = new SinhVienRepository(uow);
            var hdRepo = new HopDongRepository(uow);

            var roomService = new RoomManagementService(toaNhaRepo, phongRepo, guard);
            var studentService = new StudentService(svRepo, guard);
            var contractService = new ContractService(hdRepo, phongRepo, toaNhaRepo, svRepo, uow, new FailingDispatcher(), guard);

            buildingId = roomService.CreateBuilding($"TR_{tag}", $"Tòa Rollback {tag}", 4, "HonHop");
            roomId = roomService.CreateRoom($"PR_{tag}", $"201_{tag}", buildingId.Value, roomTypeId.Value, 2);
            studentId = studentService.CreateStudent($"SVR_{tag}", "Trần Rollback", new DateTime(2004, 3, 20), "Nu", $"088{tag}002");

            // Act: Tiêm lỗi sau khi đã INSERT HOP_DONG & UPDATE PHONG
            Assert.Throws<InvalidOperationException>(() =>
                contractService.CreateContract($"HDR_{tag}", studentId.Value, roomId.Value, DateTime.Today, DateTime.Today.AddMonths(6), 500_000m));

            // Assert: Rollback sạch — không có HĐ trong DB và sĩ số phòng vẫn là 0
            Assert.Null(hdRepo.GetActiveBySinhVienId(studentId.Value));
            Assert.Equal(0, phongRepo.GetById(roomId.Value)!.SoNguoiDangO);
        }
        finally
        {
            CleanupTestData(uow, null, studentId, roomId.HasValue ? new[] { roomId.Value } : Array.Empty<int>(), buildingId, roomTypeId, userId);
        }
    }

    [Fact]
    public void TransferRoom_EndToEnd_UpdatesBothRoomsAndInsertsTransferHistory()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);

        int? userId = null, roomTypeId = null, buildingId = null, room1Id = null, room2Id = null, studentId = null, contractId = null;
        try
        {
            (userId, roomTypeId) = EnsureBaseSeed(uow, tag);
            var guard = CreateGuard(userId.Value, VaiTroType.QuanLyPhong);

            var toaNhaRepo = new ToaNhaRepository(uow);
            var phongRepo = new PhongRepository(uow);
            var svRepo = new SinhVienRepository(uow);
            var hdRepo = new HopDongRepository(uow);

            var roomService = new RoomManagementService(toaNhaRepo, phongRepo, guard);
            var studentService = new StudentService(svRepo, guard);
            var contractService = new ContractService(hdRepo, phongRepo, toaNhaRepo, svRepo, uow, new NoOpDispatcher(), guard);

            buildingId = roomService.CreateBuilding($"TT_{tag}", $"Tòa Transfer {tag}", 4, "Nam");
            room1Id = roomService.CreateRoom($"P1_{tag}", $"301_{tag}", buildingId.Value, roomTypeId.Value, 3);
            room2Id = roomService.CreateRoom($"P2_{tag}", $"302_{tag}", buildingId.Value, roomTypeId.Value, 3);
            studentId = studentService.CreateStudent($"SVT_{tag}", "Lê Chuyển Phòng", new DateTime(2004, 4, 10), "Nam", $"077{tag}003");

            contractId = contractService.CreateContract($"HDT_{tag}", studentId.Value, room1Id.Value, DateTime.Today, DateTime.Today.AddMonths(6), 500_000m);

            // Act: Chuyển từ phòng 1 sang phòng 2
            contractService.TransferRoom(contractId.Value, room2Id.Value, "Chuyển cùng bạn học");

            // Assert
            Assert.Equal(0, phongRepo.GetById(room1Id.Value)!.SoNguoiDangO);
            Assert.Equal(1, phongRepo.GetById(room2Id.Value)!.SoNguoiDangO);
            Assert.Equal(room2Id.Value, hdRepo.GetById(contractId.Value)!.PhongId);

            var history = hdRepo.GetLichSuChuyenPhong(contractId.Value);
            Assert.Single(history);
            Assert.Equal(room1Id.Value, history[0].PhongCuId);
            Assert.Equal(room2Id.Value, history[0].PhongMoiId);
        }
        finally
        {
            var rooms = new[] { room1Id, room2Id }.Where(x => x.HasValue).Select(x => x!.Value).ToArray();
            CleanupTestData(uow, contractId, studentId, rooms, buildingId, roomTypeId, userId);
        }
    }

    [Fact]
    public void RbacEnforcement_ThreeRoles_AllowsAuthorizedAndBlocksUnauthorized()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);

        int? userId = null, roomTypeId = null;
        try
        {
            (userId, roomTypeId) = EnsureBaseSeed(uow, tag);

            var userRepo = new NguoiDungRepository(uow);
            var hasher = new PasswordHasher();

            // 1. Vai trò QuanLyPhong bị chặn khi gọi AuthService.GetAllUsers (chỉ Admin)
            var qlpGuard = CreateGuard(userId.Value, VaiTroType.QuanLyPhong);
            var authServiceForQlp = new AuthService(userRepo, hasher, qlpGuard);
            Assert.Throws<UnauthorizedAccessAppException>(() => authServiceForQlp.GetAllUsers());

            // 2. Vai trò KeToanDichVu bị chặn khi tạo tòa nhà (chỉ Admin/QuanLyPhong)
            var ktGuard = CreateGuard(userId.Value, VaiTroType.KeToanDichVu);
            var roomServiceForKt = new RoomManagementService(new ToaNhaRepository(uow), new PhongRepository(uow), ktGuard);
            Assert.Throws<UnauthorizedAccessAppException>(() => roomServiceForKt.CreateBuilding($"B_{tag}", "Tòa cấm", 3, "Nam"));

            // 3. Vai trò Admin được phép gọi AuthService.GetAllUsers thành công trên DB thật
            var adminGuard = CreateGuard(userId.Value, VaiTroType.Admin);
            var authServiceForAdmin = new AuthService(userRepo, hasher, adminGuard);
            var users = authServiceForAdmin.GetAllUsers();
            Assert.Contains(users, u => u.Id == userId.Value);
        }
        finally
        {
            CleanupTestData(uow, null, null, Array.Empty<int>(), null, roomTypeId, userId);
        }
    }

    [Fact]
    public void RecordViolation_WithFine_TriggersTv2HandlerAndCreatesPenaltyInvoice()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var factory = new DbConnectionFactory(GetConnectionString());

        var services = new ServiceCollection();
        services.AddSingleton(factory);
        services.AddScoped<SqlUnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SqlUnitOfWork>());
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddSingleton<AuthorizationGuard>();
        services.AddSingleton<StandardTieredPricingStrategy>();
        services.AddSingleton<PolicyDiscountPricingStrategy>();

        services.AddScoped<IToaNhaRepository, ToaNhaRepository>();
        services.AddScoped<IPhongRepository, PhongRepository>();
        services.AddScoped<ISinhVienRepository, SinhVienRepository>();
        services.AddScoped<IHopDongRepository, HopDongRepository>();
        services.AddScoped<IViPhamRepository, ViPhamRepository>();
        services.AddScoped<IDichVuRepository, DichVuRepository>();
        services.AddScoped<IChiSoDienNuocRepository, ChiSoDienNuocRepository>();
        services.AddScoped<IPhieuThuRepository, PhieuThuRepository>();
        services.AddScoped<IHoaDonRepository, HoaDonRepository>();

        services.AddScoped<RoomManagementService>();
        services.AddScoped<StudentService>();
        services.AddScoped<ContractService>();
        services.AddScoped<IContractQueryService, ContractQueryService>();
        services.AddScoped<ViolationService>();
        services.AddScoped<BillingService>();
        services.AddScoped<IBillingQueryService>(sp => sp.GetRequiredService<BillingService>());
        services.AddScoped<IDomainEventHandler<ViolationRecordedEvent>, ViolationRecordedFeeHandler>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var sp = scope.ServiceProvider;
        var uow = sp.GetRequiredService<SqlUnitOfWork>();

        int? userId = null, roomTypeId = null, buildingId = null, roomId = null, studentId = null, contractId = null;
        try
        {
            (userId, roomTypeId) = EnsureBaseSeed(uow, tag);
            var guard = sp.GetRequiredService<AuthorizationGuard>();
            guard.SetCurrentUser(new NguoiDung($"qlp_{tag}", "hash", "QLP CrossModule", 2, VaiTroType.QuanLyPhong, id: userId.Value));

            var roomService = sp.GetRequiredService<RoomManagementService>();
            var studentService = sp.GetRequiredService<StudentService>();
            var contractService = sp.GetRequiredService<ContractService>();
            var violationService = sp.GetRequiredService<ViolationService>();
            var billingQuery = sp.GetRequiredService<IBillingQueryService>();
            var hoaDonRepo = sp.GetRequiredService<IHoaDonRepository>();

            buildingId = roomService.CreateBuilding($"TX_{tag}", $"Tòa Cross {tag}", 4, "Nam");
            roomId = roomService.CreateRoom($"PX_{tag}", $"401_{tag}", buildingId.Value, roomTypeId.Value, 4);
            studentId = studentService.CreateStudent($"SVX_{tag}", "Phạm Liên Phân Hệ", new DateTime(2004, 8, 1), "Nam", $"066{tag}004");
            contractId = contractService.CreateContract($"HDX_{tag}", studentId.Value, roomId.Value, DateTime.Today, DateTime.Today.AddMonths(6), 500_000m);

            // Act: TV1 ghi nhận vi phạm phạt 200.000đ → phát ViolationRecordedEvent → TV2 tự tạo Hóa đơn phạt
            violationService.RecordViolation(contractId.Value, "Hư hỏng tài sản", "Hỏng quạt trần", DateTime.Today, 200_000m);

            // Assert: TV2 đã tạo hóa đơn phạt và IBillingQueryService báo còn nợ 200.000đ → chặn thanh lý HĐ!
            var invoices = hoaDonRepo.GetByHopDongId(contractId.Value);
            Assert.NotEmpty(invoices);
            Assert.True(billingQuery.HasUnpaidDebt(contractId.Value));
            Assert.Equal(200_000m, billingQuery.GetTotalUnpaidDebt(contractId.Value));
            Assert.Throws<BusinessRuleException>(() => contractService.TerminateContract(contractId.Value, "Thử thanh lý khi còn nợ"));
        }
        finally
        {
            CleanupTestData(uow, contractId, studentId, roomId.HasValue ? new[] { roomId.Value } : Array.Empty<int>(), buildingId, roomTypeId, userId);
        }
    }

    private sealed class NoOpDispatcher : IDomainEventDispatcher
    {
        public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent { }
    }

    private sealed class FailingDispatcher : IDomainEventDispatcher
    {
        public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent
            => throw new InvalidOperationException("Injected fault to verify ACID rollback.");
    }
}
