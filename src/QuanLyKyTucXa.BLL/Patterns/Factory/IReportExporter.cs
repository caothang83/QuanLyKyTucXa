namespace QuanLyKyTucXa.BLL.Patterns.Factory;

/// <summary>
/// Hợp đồng Factory Method xuất báo cáo đa định dạng (chuẩn OCP).
/// </summary>
public interface IReportExporter
{
    string FormatName { get; }
    string FileExtension { get; }
    string FileFilter { get; }

    void Export(
        string filePath,
        string title,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        string? subtitle = null);
}
