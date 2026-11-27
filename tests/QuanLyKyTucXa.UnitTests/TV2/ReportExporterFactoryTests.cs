using QuanLyKyTucXa.BLL.Patterns.Factory;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV2;

public class ReportExporterFactoryTests
{
    [Fact]
    public void CreateExporter_ExcelVaPdf_TraVeDungConcreteExporter()
    {
        // Arrange
        var factory = new ReportExporterFactory();

        // Act
        var excel = factory.CreateExporter(ReportExportFormat.Excel);
        var pdf = factory.CreateExporter("pdf");

        // Assert
        Assert.IsType<ExcelReportExporter>(excel);
        Assert.Equal(".xlsx", excel.FileExtension);
        Assert.IsType<PdfReportExporter>(pdf);
        Assert.Equal(".pdf", pdf.FileExtension);
    }

    [Fact]
    public void CreateExporter_DinhDangKhongHoTro_NemNotSupportedException()
    {
        // Arrange
        var factory = new ReportExporterFactory();

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => factory.CreateExporter("docx"));
    }

    [Fact]
    public void ExcelVaPdfExporters_XuatFileTiengVietThucTe_TaoFileHopLe()
    {
        // Arrange
        var factory = new ReportExporterFactory();
        var tempDir = Path.Combine(Path.GetTempPath(), $"KTX_ExportTest_{Guid.NewGuid():N}");
        var excelPath = Path.Combine(tempDir, "bao_cao_doanh_thu.xlsx");
        var pdfPath = Path.Combine(tempDir, "bao_cao_doanh_thu.pdf");

        var headers = new[] { "Kỳ", "Số hóa đơn", "Doanh thu (VNĐ)" };
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "05/2026", "12", "18,500,000" },
            new[] { "06/2026", "15", "22,000,000" }
        };

        try
        {
            // Act
            factory.CreateExporter(ReportExportFormat.Excel).Export(excelPath, "BÁO CÁO DOANH THU KÝ TÚC XÁ", headers, rows);
            factory.CreateExporter(ReportExportFormat.Pdf).Export(pdfPath, "BÁO CÁO DOANH THU KÝ TÚC XÁ", headers, rows);

            // Assert
            Assert.True(File.Exists(excelPath));
            Assert.True(new FileInfo(excelPath).Length > 0);
            Assert.True(File.Exists(pdfPath));
            Assert.True(new FileInfo(pdfPath).Length > 0);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
