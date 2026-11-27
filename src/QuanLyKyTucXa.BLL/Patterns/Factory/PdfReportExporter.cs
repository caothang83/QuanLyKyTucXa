using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuanLyKyTucXa.BLL.Patterns.Factory;

/// <summary>
/// Bộ xuất báo cáo PDF (.pdf) chuẩn font tiếng Việt dùng QuestPDF (Community License).
/// </summary>
public class PdfReportExporter : IReportExporter
{
    static PdfReportExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public string FormatName => "PDF";
    public string FileExtension => ".pdf";
    public string FileFilter => "PDF Document (*.pdf)|*.pdf";

    public void Export(
        string filePath,
        string title,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        string? subtitle = null)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Đường dẫn tệp xuất không được để trống.", nameof(filePath));
        if (headers is null || headers.Count == 0)
            throw new ArgumentException("Danh sách cột tiêu đề không được rỗng.", nameof(headers));

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var safeRows = rows ?? Array.Empty<IReadOnlyList<string>>();

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text(title).Bold().FontSize(15).FontColor("#1E3A8A");
                    var meta = string.IsNullOrWhiteSpace(subtitle)
                        ? $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}"
                        : $"{subtitle} | Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
                    col.Item().PaddingTop(3).PaddingBottom(8).AlignCenter().Text(meta).Italic().FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        for (var i = 0; i < headers.Count; i++)
                        {
                            columns.RelativeColumn();
                        }
                    });

                    table.Header(header =>
                    {
                        foreach (var h in headers)
                        {
                            header.Cell()
                                .Background("#1E3A8A")
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Lighten1)
                                .Padding(5)
                                .AlignCenter()
                                .Text(h)
                                .Bold()
                                .FontColor(Colors.White);
                        }
                    });

                    var rowIndex = 0;
                    foreach (var row in safeRows)
                    {
                        var bg = rowIndex % 2 == 1 ? "#F8FAFC" : "#FFFFFF";
                        for (var i = 0; i < headers.Count; i++)
                        {
                            var val = i < row.Count ? row[i] : string.Empty;
                            table.Cell()
                                .Background(bg)
                                .Border(0.5f)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(5)
                                .Text(val);
                        }
                        rowIndex++;
                    }
                });

                page.Footer().AlignRight().Text(text =>
                {
                    text.Span("Trang ").FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                    text.Span(" / ").FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8.5f).FontColor(Colors.Grey.Darken1);
                });
            });
        }).GeneratePdf(filePath);
    }
}
