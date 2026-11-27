using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Observer;
using QuanLyKyTucXa.BLL.Patterns.Strategy;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.DAL.Repositories;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using Xunit;

namespace QuanLyKyTucXa.IntegrationTests;

/// <summary>
/// Bộ Integration Tests phân hệ Tài chính & Dịch vụ (TV2) chạy trực tiếp trên SQL Server thật.
/// </summary>
public class BillingFinanceTV2Tests
{
    private static string GetConnectionString()
    {
        return Environment.GetEnvironmentVariable("KTX_TEST_CONNECTION")
            ?? "Server=localhost\\SQLEXPRESS;Database=QuanLyKyTucXa;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    private sealed record SeedIds(
        int NguoiDungId,
        int ToaNhaId,
        int LoaiPhongId,
        int PhongId,
        int SinhVienId,
        int HopDongId,
        int DichVuDienId,
        int DichVuNuocId);

    private static SeedIds SeedMinimalGraph(SqlUnitOfWork uow, string tag)
    {
        // Đảm bảo VAI_TRO(1) tồn tại
        using (var cmd = uow.CreateCommand(@"
            IF NOT EXISTS (SELECT 1 FROM VAI_TRO WHERE Id = 1)
                INSERT INTO VAI_TRO (Id, MaVaiTro, TenVaiTro, LoaiVaiTro) VALUES (1, N'ADMIN', N'Quản trị viên', 1);"))
        {
            cmd.ExecuteNonQuery();
        }

        int nguoiDungId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO NGUOI_DUNG (TenDangNhap, MatKhauHash, HoTen, VaiTroId, DangHoatDong)
            OUTPUT INSERTED.Id
            VALUES (@User, N'hash_test', N'Kế toán Test', 1, 1);"))
        {
            cmd.Parameters.AddWithValue("@User", $"kt_{tag}");
            nguoiDungId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int toaNhaId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO TOA_NHA (MaToaNha, TenToaNha, SoTang, GioiTinhQuyDinh)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Tòa Test', 4, N'HonHop');"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"TN{tag}");
            toaNhaId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int loaiPhongId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO LOAI_PHONG (MaLoaiPhong, TenLoaiPhong, SucChuaToiDa, GiaThueThang)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Phòng 4 người Test', 4, 1000000);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"LP{tag}");
            loaiPhongId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int phongId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO PHONG (MaPhong, SoPhong, ToaNhaId, LoaiPhongId, Tang, SucChua, SoNguoiDangO, GiaThueThang, TrangThai)
            OUTPUT INSERTED.Id
            VALUES (@Ma, @So, @ToaNhaId, @LoaiPhongId, 1, 4, 1, 1000000, 1);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"P{tag}");
            cmd.Parameters.AddWithValue("@So", tag);
            cmd.Parameters.AddWithValue("@ToaNhaId", toaNhaId);
            cmd.Parameters.AddWithValue("@LoaiPhongId", loaiPhongId);
            phongId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int sinhVienId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO SINH_VIEN (MaSinhVien, HoTen, NgaySinh, GioiTinh, Cccd, DienChinhSach)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Nguyễn Văn Test', '2004-05-10', N'Nam', @Cccd, 0);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"SV{tag}");
            cmd.Parameters.AddWithValue("@Cccd", $"079{tag}");
            sinhVienId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int hopDongId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO HOP_DONG (MaHopDong, SinhVienId, PhongId, NguoiLapId, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThang, TrangThai)
            OUTPUT INSERTED.Id
            VALUES (@Ma, @SvId, @PhongId, @NguoiLapId, '2026-01-01', '2026-12-31', 500000, 1000000, 1);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"HD{tag}");
            cmd.Parameters.AddWithValue("@SvId", sinhVienId);
            cmd.Parameters.AddWithValue("@PhongId", phongId);
            cmd.Parameters.AddWithValue("@NguoiLapId", nguoiDungId);
            hopDongId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int dvDienId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO DICH_VU (MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Điện sinh hoạt', N'kWh', 3000, 0, 1);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"DIEN{tag}");
            dvDienId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        int dvNuocId;
        using (var cmd = uow.CreateCommand(@"
            INSERT INTO DICH_VU (MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung)
            OUTPUT INSERTED.Id
            VALUES (@Ma, N'Nước sinh hoạt', N'm3', 10000, 0, 1);"))
        {
            cmd.Parameters.AddWithValue("@Ma", $"NUOC{tag}");
            dvNuocId = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return new SeedIds(nguoiDungId, toaNhaId, loaiPhongId, phongId, sinhVienId, hopDongId, dvDienId, dvNuocId);
    }

    private static void CleanupGraph(SqlUnitOfWork uow, SeedIds ids)
    {
        var statements = new[]
        {
            "DELETE FROM PHIEU_THU WHERE HoaDonId IN (SELECT Id FROM HOA_DON WHERE HopDongId = @HopDongId);",
            "DELETE FROM CHI_TIET_HOA_DON WHERE HoaDonId IN (SELECT Id FROM HOA_DON WHERE HopDongId = @HopDongId);",
            "DELETE FROM HOA_DON WHERE HopDongId = @HopDongId;",
            "DELETE FROM CHI_SO_DIEN_NUOC WHERE PhongId = @PhongId;",
            "DELETE FROM DICH_VU WHERE Id IN (@DvDienId, @DvNuocId);",
            "DELETE FROM HOP_DONG WHERE Id = @HopDongId;",
            "DELETE FROM SINH_VIEN WHERE Id = @SinhVienId;",
            "DELETE FROM PHONG WHERE Id = @PhongId;",
            "DELETE FROM LOAI_PHONG WHERE Id = @LoaiPhongId;",
            "DELETE FROM TOA_NHA WHERE Id = @ToaNhaId;",
            "DELETE FROM NGUOI_DUNG WHERE Id = @NguoiDungId;"
        };

        foreach (var sql in statements)
        {
            using var cmd = uow.CreateCommand(sql);
            cmd.Parameters.AddWithValue("@HopDongId", ids.HopDongId);
            cmd.Parameters.AddWithValue("@PhongId", ids.PhongId);
            cmd.Parameters.AddWithValue("@DvDienId", ids.DichVuDienId);
            cmd.Parameters.AddWithValue("@DvNuocId", ids.DichVuNuocId);
            cmd.Parameters.AddWithValue("@SinhVienId", ids.SinhVienId);
            cmd.Parameters.AddWithValue("@LoaiPhongId", ids.LoaiPhongId);
            cmd.Parameters.AddWithValue("@ToaNhaId", ids.ToaNhaId);
            cmd.Parameters.AddWithValue("@NguoiDungId", ids.NguoiDungId);
            cmd.ExecuteNonQuery();
        }
    }

    [Fact]
    public void EndToEnd_ChotDienNuoc_LapHoaDon_ThuMotPhanVaThuDu_CapNhatChinhXacTrenDb()
    {
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);
        var tag = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var ids = SeedMinimalGraph(uow, tag);

        try
        {
            var dichVuRepo = new DichVuRepository(uow);
            var chiSoRepo = new ChiSoDienNuocRepository(uow);
            var phieuThuRepo = new PhieuThuRepository(uow);
            var hoaDonRepo = new HoaDonRepository(uow, phieuThuRepo);

            var utilityService = new UtilityMeterService(chiSoRepo);
            var billingService = new BillingService(
                hoaDonRepo, phieuThuRepo, chiSoRepo, dichVuRepo, uow,
                new StandardTieredPricingStrategy(), new PolicyDiscountPricingStrategy());

            // 1. Chốt chỉ số điện nước (50 kWh, 10 m3)
            var chiSo = utilityService.RecordReading(ids.PhongId, 6, 2026, 100, 150, 20, 30, ids.NguoiDungId);

            // Tính tổng kỳ vọng theo đơn giá điện/nước đang áp dụng thực tế trong DB (độc lập với seed data)
            var activeServices = dichVuRepo.GetAll(onlyActive: true);
            var donGiaDien = activeServices.First(s =>
                s.MaDichVu.Contains("DIEN", StringComparison.OrdinalIgnoreCase)
                || s.TenDichVu.Contains("Điện", StringComparison.OrdinalIgnoreCase)).DonGia;
            var donGiaNuoc = activeServices.First(s =>
                s.MaDichVu.Contains("NUOC", StringComparison.OrdinalIgnoreCase)
                || s.TenDichVu.Contains("Nước", StringComparison.OrdinalIgnoreCase)).DonGia;
            var expectedTotal = 1_000_000m + (50 * donGiaDien) + (10 * donGiaNuoc);

            // 2. Lập hóa đơn tổng hợp
            var hoaDon = billingService.CreateInvoice(new InvoiceCreateDto
            {
                HopDongId = ids.HopDongId,
                PhongId = ids.PhongId,
                SinhVienId = ids.SinhVienId,
                Thang = 6,
                Nam = 2026,
                NguoiLapId = ids.NguoiDungId,
                TienPhong = 1_000_000m,
                ChiSoDienNuocId = chiSo.Id,
                ApDungChinhSach = false,
                BaoGomDichVuBatBuoc = false
            });

            // Kiểm tra chỉ số điện nước đã được đánh dấu DaLapHoaDon trên DB thật
            var chiSoReloaded = chiSoRepo.GetById(chiSo.Id);
            Assert.NotNull(chiSoReloaded);
            Assert.True(chiSoReloaded!.DaLapHoaDon);
            Assert.Equal(expectedTotal, hoaDon.TongTien);

            // 3. Thu tiền đợt 1 (500,000) -> ThanhToanMotPhan
            var remainingAfterPay1 = expectedTotal - 500_000m;
            billingService.RecordPayment(hoaDon.Id, 500_000m, "TienMat", ids.NguoiDungId, "Đợt 1");
            var hdAfterPay1 = hoaDonRepo.GetById(hoaDon.Id)!;
            Assert.Equal(TrangThaiHoaDon.ThanhToanMotPhan, hdAfterPay1.TrangThai);
            Assert.Equal(remainingAfterPay1, hdAfterPay1.ConNo);

            // 4. Thu tiền đợt 2 (phần còn lại) -> DaThanhToan
            billingService.RecordPayment(hoaDon.Id, remainingAfterPay1, "ChuyenKhoan", ids.NguoiDungId, "Đợt 2");
            var hdAfterPay2 = hoaDonRepo.GetById(hoaDon.Id)!;
            Assert.Equal(TrangThaiHoaDon.DaThanhToan, hdAfterPay2.TrangThai);
            Assert.Equal(0m, hdAfterPay2.ConNo);
            Assert.Equal(2, hdAfterPay2.PhieuThus.Count);
        }
        finally
        {
            CleanupGraph(uow, ids);
        }
    }

    [Fact]
    public void AcidTransaction_LoiGiuaChung_RollbackSachKhongDeLaiHoaDonMoCoi()
    {
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);
        var tag = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var ids = SeedMinimalGraph(uow, tag);

        try
        {
            var phieuThuRepo = new PhieuThuRepository(uow);
            var hoaDonRepo = new HoaDonRepository(uow, phieuThuRepo);

            uow.BeginTransaction();
            var insertedId = hoaDonRepo.Add(new Domain.Entities.HoaDon(
                $"HD_RB_{tag}", ids.HopDongId, ids.PhongId, ids.SinhVienId,
                7, 2026, DateTime.Now, DateTime.Today.AddDays(10), ids.NguoiDungId));

            Assert.True(insertedId > 0);

            // Giả lập sự cố giữa chừng -> Rollback
            uow.Rollback();

            var reloaded = hoaDonRepo.GetById(insertedId);
            Assert.Null(reloaded);
        }
        finally
        {
            CleanupGraph(uow, ids);
        }
    }

    [Fact]
    public void ObserverHandlers_ContractCreatedVaViolationRecorded_TuDongGhiDuLieuTrenDb()
    {
        var factory = new DbConnectionFactory(GetConnectionString());
        using var uow = new SqlUnitOfWork(factory);
        var tag = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var ids = SeedMinimalGraph(uow, tag);

        try
        {
            var dichVuRepo = new DichVuRepository(uow);
            var chiSoRepo = new ChiSoDienNuocRepository(uow);
            var phieuThuRepo = new PhieuThuRepository(uow);
            var hoaDonRepo = new HoaDonRepository(uow, phieuThuRepo);

            var billingService = new BillingService(
                hoaDonRepo, phieuThuRepo, chiSoRepo, dichVuRepo, uow,
                new StandardTieredPricingStrategy(), new PolicyDiscountPricingStrategy());

            var contractHandler = new ContractCreatedInvoiceHandler(billingService);
            var violationHandler = new ViolationRecordedFeeHandler(billingService, hoaDonRepo);

            // 1. Sự kiện lập hợp đồng -> sinh hóa đơn 500,000 cọc + 1,000,000 phòng = 1,500,000
            contractHandler.Handle(new ContractCreatedEvent(
                ids.HopDongId, ids.SinhVienId, ids.PhongId,
                500_000m, 1_000_000m, new DateTime(2026, 8, 1), ids.NguoiDungId));

            // 2. Sự kiện ghi nhận vi phạm trong cùng kỳ -> tự cộng thêm 200,000 phí phạt
            violationHandler.Handle(new ViolationRecordedEvent(
                901, ids.SinhVienId, ids.HopDongId,
                "Hư hỏng tài sản", "Vỡ kính cửa sổ", 200_000m, new DateTime(2026, 8, 15), ids.NguoiDungId));

            var invoice = hoaDonRepo.GetByHopDongAndPeriod(ids.HopDongId, 8, 2026);
            Assert.NotNull(invoice);
            Assert.Equal(1_700_000m, invoice!.TongTien);
            Assert.Contains(invoice.ChiTiets, c => c.LoaiKhoanThu == "TienCoc" && c.ThanhTien == 500_000m);
            Assert.Contains(invoice.ChiTiets, c => c.LoaiKhoanThu == "PhiPhat" && c.ThanhTien == 200_000m);
        }
        finally
        {
            CleanupGraph(uow, ids);
        }
    }

    [Fact]
    public void ReportServiceVaDiContainer_DoiChieuDoanhThuCongNoVaKhongVongLapDi()
    {
        var services = new ServiceCollection();
        services.AddSingleton(new DbConnectionFactory(GetConnectionString()));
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
        services.AddScoped<IDichVuRepository, DichVuRepository>();
        services.AddScoped<IChiSoDienNuocRepository, ChiSoDienNuocRepository>();
        services.AddScoped<IPhieuThuRepository, PhieuThuRepository>();
        services.AddScoped<IHoaDonRepository, HoaDonRepository>();
        services.AddScoped<ContractService>();
        services.AddScoped<IContractQueryService>(sp => sp.GetRequiredService<ContractService>());
        services.AddScoped<BillingService>();
        services.AddScoped<IBillingQueryService, BillingQueryService>();
        services.AddScoped<ReportService>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Xác minh không còn Circular Dependency khi resolve đồng thời TV1 + TV2
        var contractService = scope.ServiceProvider.GetRequiredService<ContractService>();
        var billingService = scope.ServiceProvider.GetRequiredService<BillingService>();
        var billingQuery = scope.ServiceProvider.GetRequiredService<IBillingQueryService>();
        var reportService = scope.ServiceProvider.GetRequiredService<ReportService>();
        var uow = scope.ServiceProvider.GetRequiredService<SqlUnitOfWork>();

        Assert.NotNull(contractService);
        Assert.NotNull(billingService);

        var tag = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var ids = SeedMinimalGraph(uow, tag);

        try
        {
            var hoaDon = billingService.CreateInvoice(new InvoiceCreateDto
            {
                HopDongId = ids.HopDongId,
                PhongId = ids.PhongId,
                SinhVienId = ids.SinhVienId,
                Thang = 9,
                Nam = 2026,
                NguoiLapId = ids.NguoiDungId,
                TienPhong = 1_000_000m,
                ApDungChinhSach = false,
                BaoGomDichVuBatBuoc = false
            });

            billingService.RecordPayment(hoaDon.Id, 400_000m, "TienMat", ids.NguoiDungId);

            // Đối chiếu số liệu công nợ từ IBillingQueryService và ReportService
            Assert.True(billingQuery.HasUnpaidDebt(ids.HopDongId));
            Assert.Equal(600_000m, billingQuery.GetTotalUnpaidDebt(ids.HopDongId));

            var debts = reportService.GetDebtAndOverdueReport(onlyOverdue: false);
            var matched = debts.FirstOrDefault(d => d.HoaDonId == hoaDon.Id);
            Assert.NotNull(matched);
            Assert.Equal(600_000m, matched!.ConNo);
        }
        finally
        {
            CleanupGraph(uow, ids);
        }
    }
}
