using Moq;
using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Observer;
using QuanLyKyTucXa.BLL.Patterns.Strategy;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV2;

public class BillingServiceTests
{
    private static (
        BillingService Service,
        Mock<IHoaDonRepository> HoaDonRepo,
        Mock<IPhieuThuRepository> PhieuThuRepo,
        Mock<IChiSoDienNuocRepository> ChiSoRepo,
        Mock<IDichVuRepository> DichVuRepo,
        Mock<IUnitOfWork> UnitOfWork,
        Mock<IContractQueryService> ContractQuery) CreateSut()
    {
        var hoaDonRepo = new Mock<IHoaDonRepository>();
        var phieuThuRepo = new Mock<IPhieuThuRepository>();
        var chiSoRepo = new Mock<IChiSoDienNuocRepository>();
        var dichVuRepo = new Mock<IDichVuRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var contractQuery = new Mock<IContractQueryService>();

        dichVuRepo.Setup(r => r.GetAll(true)).Returns(Array.Empty<DichVu>());
        hoaDonRepo.Setup(r => r.Add(It.IsAny<HoaDon>())).Returns<HoaDon>(hd =>
        {
            hd.GanId(100);
            return 100;
        });

        var service = new BillingService(
            hoaDonRepo.Object,
            phieuThuRepo.Object,
            chiSoRepo.Object,
            dichVuRepo.Object,
            unitOfWork.Object,
            new StandardTieredPricingStrategy(),
            new PolicyDiscountPricingStrategy(),
            contractQuery.Object);

        return (service, hoaDonRepo, phieuThuRepo, chiSoRepo, dichVuRepo, unitOfWork, contractQuery);
    }

    [Fact]
    public void CreateInvoice_MockContractQuery_SinhVienDienChinhSach_Giam30PhanTramTienPhong()
    {
        // Arrange
        var (service, _, _, _, _, uow, contractQuery) = CreateSut();
        contractQuery.Setup(q => q.IsStudentPolicyEligible(42)).Returns(true);

        var dto = new InvoiceCreateDto
        {
            HopDongId = 1,
            PhongId = 2,
            SinhVienId = 42,
            Thang = 5,
            Nam = 2026,
            NguoiLapId = 1,
            TienPhong = 1_000_000m,
            BaoGomDichVuBatBuoc = false
        };

        // Act
        var hoaDon = service.CreateInvoice(dto);

        // Assert
        Assert.Equal(700_000m, hoaDon.TongTien);
        contractQuery.Verify(q => q.IsStudentPolicyEligible(42), Times.Once);
        uow.Verify(u => u.BeginTransaction(), Times.Once);
        uow.Verify(u => u.Commit(), Times.Once);
    }

    [Fact]
    public void CreateInvoice_MockContractQuery_SinhVienThuong_TinhDu100PhanTramTienPhong()
    {
        // Arrange
        var (service, _, _, _, _, _, contractQuery) = CreateSut();
        contractQuery.Setup(q => q.IsStudentPolicyEligible(99)).Returns(false);

        var dto = new InvoiceCreateDto
        {
            HopDongId = 2,
            PhongId = 3,
            SinhVienId = 99,
            Thang = 5,
            Nam = 2026,
            NguoiLapId = 1,
            TienPhong = 1_200_000m,
            BaoGomDichVuBatBuoc = false
        };

        // Act
        var hoaDon = service.CreateInvoice(dto);

        // Assert
        Assert.Equal(1_200_000m, hoaDon.TongTien);
        contractQuery.Verify(q => q.IsStudentPolicyEligible(99), Times.Once);
    }

    [Fact]
    public void RecordPayment_ThuMotPhanVaThuDu_CapNhatDungTrangThaiHoaDon()
    {
        // Arrange
        var (service, hoaDonRepo, phieuThuRepo, _, _, uow, _) = CreateSut();
        var hoaDon = new HoaDon("HD202605-01", 1, 2, 3, 5, 2026, DateTime.Today, DateTime.Today.AddDays(10), 1, id: 10);
        hoaDon.ThemChiTiet(new ChiTietHoaDon(10, "TienPhong", "Tiền phòng tháng 05/2026", 1, 1_000_000m));
        hoaDonRepo.Setup(r => r.GetById(10)).Returns(hoaDon);

        // Act 1: Thu một phần
        service.RecordPayment(10, 400_000m, "TienMat", 1, "Thu đợt 1");

        // Assert 1
        Assert.Equal(TrangThaiHoaDon.ThanhToanMotPhan, hoaDon.TrangThai);
        Assert.Equal(600_000m, hoaDon.ConNo);

        // Act 2: Thu nốt phần còn lại
        service.RecordPayment(10, 600_000m, "ChuyenKhoan", 1, "Thu đợt 2");

        // Assert 2
        Assert.Equal(TrangThaiHoaDon.DaThanhToan, hoaDon.TrangThai);
        Assert.Equal(0m, hoaDon.ConNo);
        phieuThuRepo.Verify(r => r.Add(It.IsAny<PhieuThu>()), Times.Exactly(2));
        uow.Verify(u => u.Commit(), Times.Exactly(2));
    }

    [Fact]
    public void RecordPayment_ThuVuotSoTienConNo_NemBusinessRuleException()
    {
        // Arrange
        var (service, hoaDonRepo, phieuThuRepo, _, _, _, _) = CreateSut();
        var hoaDon = new HoaDon("HD202605-02", 1, 2, 3, 5, 2026, DateTime.Today, DateTime.Today.AddDays(10), 1, id: 11);
        hoaDon.ThemChiTiet(new ChiTietHoaDon(11, "TienPhong", "Tiền phòng", 1, 500_000m));
        hoaDonRepo.Setup(r => r.GetById(11)).Returns(hoaDon);

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => service.RecordPayment(11, 600_000m, "TienMat", 1));
        phieuThuRepo.Verify(r => r.Add(It.IsAny<PhieuThu>()), Times.Never);
    }

    [Fact]
    public void ObserverHandlers_ContractCreatedVaViolationRecorded_TaoVaCongPhiTuDong()
    {
        // Arrange
        var (service, hoaDonRepo, _, _, _, _, contractQuery) = CreateSut();
        var contractHandler = new ContractCreatedInvoiceHandler(service);
        var violationHandler = new ViolationRecordedFeeHandler(service, hoaDonRepo.Object, contractQuery.Object);

        var openInvoice = new HoaDon("HD202605-99", 5, 8, 12, 5, 2026, DateTime.Today, DateTime.Today.AddDays(10), 1, id: 99);
        openInvoice.ThemChiTiet(new ChiTietHoaDon(99, "TienPhong", "Tiền phòng", 1, 1_000_000m));
        hoaDonRepo.Setup(r => r.GetByHopDongAndPeriod(5, 5, 2026)).Returns(openInvoice);
        hoaDonRepo.Setup(r => r.GetById(99)).Returns(openInvoice);

        // Act
        contractHandler.Handle(new ContractCreatedEvent(5, 12, 8, 500_000m, 1_000_000m, new DateTime(2026, 5, 1), 1));
        violationHandler.Handle(new ViolationRecordedEvent(77, 12, 5, "Quá giờ", "Về sau 23h", 150_000m, new DateTime(2026, 5, 15), 1));

        // Assert
        hoaDonRepo.Verify(r => r.Add(It.IsAny<HoaDon>()), Times.Once);
        Assert.Equal(1_150_000m, openInvoice.TongTien);
        Assert.Contains(openInvoice.ChiTiets, c => c.LoaiKhoanThu == "PhiPhat" && c.ThanhTien == 150_000m);
    }

    [Fact]
    public void ReportService_GetDashboardSummary_MockContractQuery_DoiChieuLienPhanHeChinhXac()
    {
        // Arrange
        var hoaDonRepo = new Mock<IHoaDonRepository>();
        var phieuThuRepo = new Mock<IPhieuThuRepository>();
        var billingQuery = new Mock<IBillingQueryService>();
        var contractQuery = new Mock<IContractQueryService>();

        hoaDonRepo.Setup(r => r.Search(It.IsAny<int?>(), It.IsAny<int?>(), null, null))
            .Returns(Array.Empty<HoaDon>());
        contractQuery.Setup(q => q.CountActiveStudents()).Returns(120);
        contractQuery.Setup(q => q.CountTotalBeds()).Returns(200);
        contractQuery.Setup(q => q.CountOccupiedBeds()).Returns(150);

        billingQuery.Setup(q => q.GetTotalRevenue(It.IsAny<int>(), It.IsAny<int>())).Returns(45_000_000m);
        billingQuery.Setup(q => q.GetTotalOutstandingDebt()).Returns(12_500_000m);
        billingQuery.Setup(q => q.CountOverdueInvoices()).Returns(4);

        var reportService = new ReportService(hoaDonRepo.Object, phieuThuRepo.Object, billingQuery.Object, contractQuery.Object);

        // Act
        var summary = reportService.GetDashboardSummary(5, 2026);

        // Assert
        Assert.Equal(120, summary.SoSinhVienDangO);
        Assert.Equal(75.0m, summary.TyLeLapDay);
        Assert.Equal(45_000_000m, summary.DoanhThuThang);
        Assert.Equal(12_500_000m, summary.TongCongNo);
        Assert.Equal(4, summary.SoHoaDonQuaHan);
        Assert.Equal(6, summary.DoanhThu6ThangGanNhat.Count);
    }
}
