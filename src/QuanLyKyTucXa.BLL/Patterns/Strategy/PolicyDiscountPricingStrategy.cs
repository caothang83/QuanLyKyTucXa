namespace QuanLyKyTucXa.BLL.Patterns.Strategy;

/// <summary>
/// Chiến lược miễn giảm cho sinh viên diện chính sách (mặc định giảm 30% tiền phòng, 20% tiền điện nước sau bậc thang).
/// </summary>
public class PolicyDiscountPricingStrategy : IPricingStrategy
{
    private readonly StandardTieredPricingStrategy _baseStrategy = new();

    public decimal TyLeGiamPhong { get; }
    public decimal TyLeGiamDienNuoc { get; }

    public string TenChienLuoc => $"Diện chính sách (Giảm {TyLeGiamPhong * 100:0}% phòng, {TyLeGiamDienNuoc * 100:0}% điện nước)";

    public PolicyDiscountPricingStrategy(decimal tyLeGiamPhong = 0.30m, decimal tyLeGiamDienNuoc = 0.20m)
    {
        if (tyLeGiamPhong < 0m || tyLeGiamPhong > 1m)
            throw new ArgumentOutOfRangeException(nameof(tyLeGiamPhong), "Tỷ lệ giảm phòng phải nằm trong khoảng [0, 1].");
        if (tyLeGiamDienNuoc < 0m || tyLeGiamDienNuoc > 1m)
            throw new ArgumentOutOfRangeException(nameof(tyLeGiamDienNuoc), "Tỷ lệ giảm điện nước phải nằm trong khoảng [0, 1].");

        TyLeGiamPhong = tyLeGiamPhong;
        TyLeGiamDienNuoc = tyLeGiamDienNuoc;
    }

    public decimal TinhTienDien(int soKwh, decimal donGiaCoBan)
    {
        var giaGoc = _baseStrategy.TinhTienDien(soKwh, donGiaCoBan);
        return Math.Round(giaGoc * (1m - TyLeGiamDienNuoc), 0, MidpointRounding.AwayFromZero);
    }

    public decimal TinhTienNuoc(int soKhoi, decimal donGiaCoBan)
    {
        var giaGoc = _baseStrategy.TinhTienNuoc(soKhoi, donGiaCoBan);
        return Math.Round(giaGoc * (1m - TyLeGiamDienNuoc), 0, MidpointRounding.AwayFromZero);
    }

    public decimal TinhTienPhong(decimal giaThueThang)
    {
        var giaGoc = _baseStrategy.TinhTienPhong(giaThueThang);
        return Math.Round(giaGoc * (1m - TyLeGiamPhong), 0, MidpointRounding.AwayFromZero);
    }
}
