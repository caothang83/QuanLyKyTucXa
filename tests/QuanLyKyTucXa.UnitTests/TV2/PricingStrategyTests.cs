using QuanLyKyTucXa.BLL.Patterns.Strategy;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV2;

public class PricingStrategyTests
{
    [Fact]
    public void StandardStrategy_TinhTienDien_3BacThang_ChinhXac()
    {
        // Arrange
        var strategy = new StandardTieredPricingStrategy();
        const int soKwh = 120; // 50*1.0 + 50*1.15 + 20*1.30 = 133.5 * donGia
        const decimal donGia = 3_000m;

        // Act
        var actual = strategy.TinhTienDien(soKwh, donGia);

        // Assert
        const decimal expected = (50 * 3_000m) + (50 * 3_000m * 1.15m) + (20 * 3_000m * 1.30m);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void StandardStrategy_TinhTienNuoc_2BacThang_ChinhXac()
    {
        // Arrange
        var strategy = new StandardTieredPricingStrategy();
        const int soKhoi = 14; // 10*1.0 + 4*1.25
        const decimal donGia = 10_000m;

        // Act
        var actual = strategy.TinhTienNuoc(soKhoi, donGia);

        // Assert
        const decimal expected = (10 * 10_000m) + (4 * 10_000m * 1.25m);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void PolicyDiscountStrategy_Giam30PhanTramPhongVa20PhanTramDienNuoc()
    {
        // Arrange
        var standard = new StandardTieredPricingStrategy();
        var policy = new PolicyDiscountPricingStrategy(0.30m, 0.20m);

        // Act
        var tienPhong = policy.TinhTienPhong(1_000_000m);
        var tienDien = policy.TinhTienDien(80, 3_000m);
        var tienNuoc = policy.TinhTienNuoc(12, 10_000m);

        // Assert
        Assert.Equal(700_000m, tienPhong);
        Assert.Equal(Math.Round(standard.TinhTienDien(80, 3_000m) * 0.80m, 0, MidpointRounding.AwayFromZero), tienDien);
        Assert.Equal(Math.Round(standard.TinhTienNuoc(12, 10_000m) * 0.80m, 0, MidpointRounding.AwayFromZero), tienNuoc);
    }

    [Fact]
    public void StandardStrategy_SoKwhAm_NemArgumentOutOfRangeException()
    {
        // Arrange
        var strategy = new StandardTieredPricingStrategy();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => strategy.TinhTienDien(-5, 3_000m));
    }
}
