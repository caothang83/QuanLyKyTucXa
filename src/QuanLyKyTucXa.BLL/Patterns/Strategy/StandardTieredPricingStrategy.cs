namespace QuanLyKyTucXa.BLL.Patterns.Strategy;

/// <summary>
/// Chiến lược tính giá bậc thang tiêu chuẩn:
/// - Điện: 0–50 kWh (x1.0), 51–100 kWh (x1.15), >100 kWh (x1.30).
/// - Nước: 0–10 m3 (x1.0), >10 m3 (x1.25).
/// - Tiền phòng: 100% giá niêm yết.
/// </summary>
public class StandardTieredPricingStrategy : IPricingStrategy
{
    public virtual string TenChienLuoc => "Tiêu chuẩn (Bậc thang)";

    public virtual decimal TinhTienDien(int soKwh, decimal donGiaCoBan)
    {
        if (soKwh < 0)
            throw new ArgumentOutOfRangeException(nameof(soKwh), "Số kWh điện tiêu thụ không được âm.");
        if (donGiaCoBan < 0)
            throw new ArgumentOutOfRangeException(nameof(donGiaCoBan), "Đơn giá điện không được âm.");

        if (soKwh == 0 || donGiaCoBan == 0)
            return 0m;

        var bac1 = Math.Min(soKwh, 50);
        var bac2 = Math.Clamp(soKwh - 50, 0, 50);
        var bac3 = Math.Max(0, soKwh - 100);

        var tong = (bac1 * donGiaCoBan)
                 + (bac2 * donGiaCoBan * 1.15m)
                 + (bac3 * donGiaCoBan * 1.30m);

        return Math.Round(tong, 0, MidpointRounding.AwayFromZero);
    }

    public virtual decimal TinhTienNuoc(int soKhoi, decimal donGiaCoBan)
    {
        if (soKhoi < 0)
            throw new ArgumentOutOfRangeException(nameof(soKhoi), "Số m3 nước tiêu thụ không được âm.");
        if (donGiaCoBan < 0)
            throw new ArgumentOutOfRangeException(nameof(donGiaCoBan), "Đơn giá nước không được âm.");

        if (soKhoi == 0 || donGiaCoBan == 0)
            return 0m;

        var bac1 = Math.Min(soKhoi, 10);
        var bac2 = Math.Max(0, soKhoi - 10);

        var tong = (bac1 * donGiaCoBan) + (bac2 * donGiaCoBan * 1.25m);
        return Math.Round(tong, 0, MidpointRounding.AwayFromZero);
    }

    public virtual decimal TinhTienPhong(decimal giaThueThang)
    {
        if (giaThueThang < 0)
            throw new ArgumentOutOfRangeException(nameof(giaThueThang), "Giá thuê phòng không được âm.");

        return Math.Round(giaThueThang, 0, MidpointRounding.AwayFromZero);
    }
}
