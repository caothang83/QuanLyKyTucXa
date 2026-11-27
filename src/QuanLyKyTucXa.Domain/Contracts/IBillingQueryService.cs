namespace QuanLyKyTucXa.Domain.Contracts;

/// <summary>
/// Hợp đồng truy vấn công nợ & tài chính do TV2 cài đặt, TV1 gọi qua DI.
/// </summary>
public interface IBillingQueryService
{
    bool HasUnpaidDebt(int hopDongId);
    decimal GetTotalUnpaidDebt(int hopDongId);
    decimal GetTotalRevenue(int thang, int nam);
    decimal GetTotalOutstandingDebt();
    int CountOverdueInvoices();
}
