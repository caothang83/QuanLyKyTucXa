using Moq;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV2;

public class UtilityMeterServiceTests
{
    [Fact]
    public void RecordReading_HopLe_TinhDungTieuThuVaLuuRepository()
    {
        // Arrange
        var repoMock = new Mock<IChiSoDienNuocRepository>();
        repoMock.Setup(r => r.GetByPhongAndPeriod(10, 5, 2026)).Returns((ChiSoDienNuoc?)null);
        repoMock.Setup(r => r.Add(It.IsAny<ChiSoDienNuoc>())).Returns(101);
        var service = new UtilityMeterService(repoMock.Object);

        // Act
        var result = service.RecordReading(10, 5, 2026, 100, 165, 20, 29, 1);

        // Assert
        Assert.Equal(65, result.SoDienTieuThu);
        Assert.Equal(9, result.SoNuocTieuThu);
        repoMock.Verify(r => r.Add(It.IsAny<ChiSoDienNuoc>()), Times.Once);
    }

    [Fact]
    public void RecordReading_TrungKyDaChot_NemBusinessRuleException()
    {
        // Arrange
        var repoMock = new Mock<IChiSoDienNuocRepository>();
        repoMock.Setup(r => r.GetByPhongAndPeriod(10, 5, 2026))
            .Returns(new ChiSoDienNuoc(10, 5, 2026, 100, 150, 20, 25, DateTime.Now, 1, false, 1));
        var service = new UtilityMeterService(repoMock.Object);

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => service.RecordReading(10, 5, 2026, 150, 180, 25, 30, 1));
        repoMock.Verify(r => r.Add(It.IsAny<ChiSoDienNuoc>()), Times.Never);
    }

    [Fact]
    public void UpdateReading_DaLapHoaDon_NemBusinessRuleException()
    {
        // Arrange
        var repoMock = new Mock<IChiSoDienNuocRepository>();
        repoMock.Setup(r => r.GetById(5))
            .Returns(new ChiSoDienNuoc(10, 5, 2026, 100, 150, 20, 25, DateTime.Now, 1, daLapHoaDon: true, id: 5));
        var service = new UtilityMeterService(repoMock.Object);

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => service.UpdateReading(5, 160, 26));
        repoMock.Verify(r => r.Update(It.IsAny<ChiSoDienNuoc>()), Times.Never);
    }
}
