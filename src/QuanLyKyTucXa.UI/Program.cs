using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Patterns.Observer;
using QuanLyKyTucXa.BLL.Patterns.Strategy;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.DAL.Repositories;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Forms;
using QuanLyKyTucXa.UI.Forms.BaoCao;
using QuanLyKyTucXa.UI.Forms.DanhMuc;
using QuanLyKyTucXa.UI.Forms.NghiepVu;

namespace QuanLyKyTucXa.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.ThreadException += (_, args) => HandleException(args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                HandleException(ex);
            }
        };

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        ConfigureServices(services, configuration);

        using var serviceProvider = services.BuildServiceProvider();
        var mainForm = serviceProvider.GetRequiredService<frm001_main_shell>();
        Application.Run(mainForm);
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // ==================== VÙNG ĐĂNG KÝ DÙNG CHUNG (SHARED) ====================
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:DefaultConnection trong appsettings.json.");

        services.AddSingleton(configuration);
        services.AddSingleton(new DbConnectionFactory(connectionString));
        services.AddScoped<SqlUnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SqlUnitOfWork>());
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddTransient<frm001_main_shell>();
        // ==========================================================================

        // ==================== VÙNG ĐĂNG KÝ SERVICE CỦA TV1 ====================
        // TV1 đăng ký Repositories, Services (Auth, Room, Student, Contract, Violation),
        // IContractQueryService và các Form (frm000, frm010..frm012, frm020..frm021, frm030) tại đây.
        services.AddSingleton<PasswordHasher>();
        services.AddSingleton<AuthorizationGuard>();
        services.AddScoped<INguoiDungRepository, NguoiDungRepository>();
        services.AddScoped<IToaNhaRepository, ToaNhaRepository>();
        services.AddScoped<IPhongRepository, PhongRepository>();
        services.AddScoped<ISinhVienRepository, SinhVienRepository>();
        services.AddScoped<IHopDongRepository, HopDongRepository>();
        services.AddScoped<IViPhamRepository, ViPhamRepository>();
        services.AddScoped<AuthService>();
        services.AddScoped<RoomManagementService>();
        services.AddScoped<StudentService>();
        services.AddScoped<ContractService>();
        services.AddScoped<IContractQueryService, ContractQueryService>();
        services.AddScoped<ViolationService>();
        services.AddTransient<frm000_dang_nhap>();
        services.AddTransient<frm010_dm_nguoi_dung>();
        services.AddTransient<frm011_dm_toa_nha_phong>();
        services.AddTransient<frm012_dm_sinh_vien>();
        services.AddTransient<frm020_nv_hop_dong>();
        services.AddTransient<frm021_nv_vi_pham_su_co>();
        services.AddTransient<frm030_bc_luu_tru_lap_day>();
        // ======================================================================

        // ==================== VÙNG ĐĂNG KÝ SERVICE CỦA TV2 ====================
        services.AddSingleton<StandardTieredPricingStrategy>();
        services.AddSingleton<PolicyDiscountPricingStrategy>();
        services.AddSingleton<ReportExporterFactory>();
        services.AddScoped<IDichVuRepository, DichVuRepository>();
        services.AddScoped<IChiSoDienNuocRepository, ChiSoDienNuocRepository>();
        services.AddScoped<IPhieuThuRepository, PhieuThuRepository>();
        services.AddScoped<IHoaDonRepository, HoaDonRepository>();
        services.AddScoped<ServiceCatalogService>();
        services.AddScoped<UtilityMeterService>();
        services.AddScoped<BillingService>();
        services.AddScoped<IBillingQueryService, BillingQueryService>();
        services.AddScoped<ReportService>();
        services.AddScoped<IDomainEventHandler<ContractCreatedEvent>, ContractCreatedInvoiceHandler>();
        services.AddScoped<IDomainEventHandler<ViolationRecordedEvent>, ViolationRecordedFeeHandler>();
        services.AddTransient<frm013_dm_dich_vu_bieu_gia>();
        services.AddTransient<frm022_nv_chot_dien_nuoc>();
        services.AddTransient<frm023_nv_hoa_don_thu_tien>();
        services.AddTransient<frm031_bc_doanh_thu_cong_no>();
        services.AddTransient<frm032_bc_dashboard_tong_hop>();
        // ======================================================================
    }

    private static void HandleException(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        var title = ex is DomainException ? "Thông báo nghiệp vụ" : "Lỗi hệ thống";
        MessageBox.Show(ex.Message, title, MessageBoxButtons.OK, icon);
    }
}
