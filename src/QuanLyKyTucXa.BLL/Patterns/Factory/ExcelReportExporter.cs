using ClosedXML.Excel;

namespace QuanLyKyTucXa.BLL.Patterns.Factory;

/// <summary>
/// Bộ xuất báo cáo Excel (.xlsx) chuẩn Unicode tiếng Việt dùng ClosedXML.
/// </summary>
public class ExcelReportExporter : IReportExporter
{
    public string FormatName => "Excel";
    public string FileExtension => ".xlsx";
    public string FileFilter => "Excel Workbook (*.xlsx)|*.xlsx";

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

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("BaoCao");
        var colCount = headers.Count;

        // Tiêu đề chính
        ws.Cell(1, 1).Value = title;
        ws.Range(1, 1, 1, colCount).Merge();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#1E3A8A");
        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Phụ đề & ngày xuất
        var metaText = string.IsNullOrWhiteSpace(subtitle)
            ? $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}"
            : $"{subtitle} | Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Cell(2, 1).Value = metaText;
        ws.Range(2, 1, 2, colCount).Merge();
        ws.Cell(2, 1).Style.Font.Italic = true;
        ws.Cell(2, 1).Style.Font.FontSize = 10;
        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Header bảng
        const int headerRow = 4;
        for (var c = 0; c < colCount; c++)
        {
            var cell = ws.Cell(headerRow, c + 1);
            cell.Value = headers[c];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E3A8A");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // Dữ liệu từng dòng
        var currentRow = headerRow + 1;
        if (rows is not null)
        {
            foreach (var row in rows)
            {
                for (var c = 0; c < colCount; c++)
                {
                    var cell = ws.Cell(currentRow, c + 1);
                    cell.Value = c < row.Count ? row[c] : string.Empty;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
                currentRow++;
            }
        }

        ws.Columns(1, colCount).AdjustToContents();
        workbook.SaveAs(filePath);
    }
}
