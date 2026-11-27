namespace QuanLyKyTucXa.BLL.Patterns.Factory;

public enum ReportExportFormat
{
    Excel = 1,
    Pdf = 2
}

/// <summary>
/// Factory Method khởi tạo IReportExporter theo định dạng yêu cầu (dễ mở rộng thêm CSV/HTML chuẩn OCP).
/// </summary>
public class ReportExporterFactory
{
    public virtual IReportExporter CreateExporter(ReportExportFormat format)
    {
        return format switch
        {
            ReportExportFormat.Excel => new ExcelReportExporter(),
            ReportExportFormat.Pdf => new PdfReportExporter(),
            _ => throw new NotSupportedException($"Định dạng xuất báo cáo '{format}' chưa được hỗ trợ.")
        };
    }

    public virtual IReportExporter CreateExporter(string formatName)
    {
        if (string.IsNullOrWhiteSpace(formatName))
            throw new ArgumentException("Tên định dạng xuất không được để trống.", nameof(formatName));

        return formatName.Trim().ToLowerInvariant() switch
        {
            "excel" or "xlsx" => CreateExporter(ReportExportFormat.Excel),
            "pdf" => CreateExporter(ReportExportFormat.Pdf),
            _ => throw new NotSupportedException($"Định dạng xuất báo cáo '{formatName}' chưa được hỗ trợ.")
        };
    }
}
