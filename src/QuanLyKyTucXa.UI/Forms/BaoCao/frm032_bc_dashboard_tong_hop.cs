using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// Dashboard tổng hợp liên phân hệ đối chiếu số liệu Lưu trú ↔ Tài chính (frm032),
/// chuẩn hóa theo DesignTokens & ChartRenderer.
/// </summary>
public class frm032_bc_dashboard_tong_hop : Form
{
    private readonly ReportService _reportService;
    private readonly ReportExporterFactory _exporterFactory;
    private DashboardSummaryDto? _currentSummary;

    private NumericUpDown _numThang = null!;
    private NumericUpDown _numNam = null!;

    private Label _lblValSvDangO = null!;
    private Label _lblValGiuong = null!;
    private Label _lblValTyLeLapDay = null!;
    private Label _lblValDoanhThu = null!;
    private Label _lblValCongNo = null!;
    private Label _lblValQuaHan = null!;

    private Panel _chartPanel = null!;
    private DataGridView _dgvRecent6 = null!;
    private Label _lblEmptyRecent = null!;

    public frm032_bc_dashboard_tong_hop(ReportService reportService, ReportExporterFactory exporterFactory)
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        _exporterFactory = exporterFactory ?? throw new ArgumentNullException(nameof(exporterFactory));

        InitializeLayout();
        Load += (_, _) => LoadDashboard();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Dashboard Tổng Hợp Liên Phân Hệ");

        // 1. Thanh chọn kỳ & nút xuất (Top)
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        var lblKy = UiComponentFactory.CreateFilterLabel("Kỳ đối chiếu (Tháng/Năm):");
        _numThang = new NumericUpDown
        {
            Width = 56,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space1, DesignTokens.Space2)
        };
        _numNam = new NumericUpDown
        {
            Width = 76,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var btnRefresh = UiComponentFactory.CreatePrimaryButton("Làm mới", 96, DesignTokens.ButtonHeightSm);
        btnRefresh.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnRefresh.Click += (_, _) => LoadDashboard();

        var btnExcel = UiComponentFactory.CreateSecondaryButton("Xuất Excel", 100, DesignTokens.ButtonHeightSm);
        btnExcel.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnExcel.Click += (_, _) => ExportDashboard(ReportExportFormat.Excel);

        var btnPdf = UiComponentFactory.CreateSecondaryButton("Xuất PDF", 96, DesignTokens.ButtonHeightSm);
        btnPdf.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnPdf.Click += (_, _) => ExportDashboard(ReportExportFormat.Pdf);

        filterBar.Controls.AddRange(new Control[] { lblKy, _numThang, _numNam, btnRefresh, btnExcel, btnPdf });

        // 2. Lưới 6 thẻ KPI đối chiếu Lưu trú <-> Tài chính (Top)
        var kpiLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 116,
            ColumnCount = 6,
            RowCount = 1,
            Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2)
        };
        for (var i = 0; i < 6; i++)
        {
            kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));
        }

        kpiLayout.Controls.Add(CreateKpiCard("SV ĐANG LƯU TRÚ", "Phân hệ Lưu trú", DesignTokens.Primary, out _lblValSvDangO), 0, 0);
        kpiLayout.Controls.Add(CreateKpiCard("GIƯỜNG ĐANG DÙNG", "Phân hệ Lưu trú", Color.FromArgb(14, 116, 144), out _lblValGiuong), 1, 0);
        kpiLayout.Controls.Add(CreateKpiCard("TỶ LỆ LẤP ĐẦY", "Phân hệ Lưu trú", Color.FromArgb(79, 70, 229), out _lblValTyLeLapDay), 2, 0);
        kpiLayout.Controls.Add(CreateKpiCard("DOANH THU KỲ", "Phân hệ Tài chính", DesignTokens.Success, out _lblValDoanhThu), 3, 0);
        kpiLayout.Controls.Add(CreateKpiCard("TỔNG CÔNG NỢ", "Phân hệ Tài chính", DesignTokens.Warning, out _lblValCongNo), 4, 0);
        kpiLayout.Controls.Add(CreateKpiCard("HÓA ĐƠN QUÁ HẠN", "Phân hệ Tài chính", DesignTokens.Danger, out _lblValQuaHan), 5, 0);

        // 3. Biểu đồ ghép 6 tháng + Bảng đối chiếu (Fill)
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 240
        };

        _chartPanel = UiComponentFactory.CreateCardPanel(new Padding(1));
        _chartPanel.Dock = DockStyle.Fill;
        _chartPanel.Paint += (_, e) => DrawRecent6Chart(e.Graphics, _chartPanel.ClientRectangle);
        _chartPanel.Resize += (_, _) => _chartPanel.Invalidate();
        split.Panel1.Controls.Add(_chartPanel);

        _dgvRecent6 = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.Fill);
        _dgvRecent6.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Ky", HeaderText = "Kỳ", DataPropertyName = "Ky", FillWeight = 12, MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "SoHoaDon", HeaderText = "Số hóa đơn", DataPropertyName = "SoHoaDon", FillWeight = 12, MinimumWidth = 85 },
            new DataGridViewTextBoxColumn { Name = "TongPhatSinh", HeaderText = "Phát sinh (VNĐ)", DataPropertyName = "TongPhatSinh", FillWeight = 22, MinimumWidth = 120 },
            new DataGridViewTextBoxColumn { Name = "TongDaThu", HeaderText = "Thực thu (VNĐ)", DataPropertyName = "TongDaThu", FillWeight = 22, MinimumWidth = 120 },
            new DataGridViewTextBoxColumn { Name = "TongConNo", HeaderText = "Còn nợ (VNĐ)", DataPropertyName = "TongConNo", FillWeight = 20, MinimumWidth = 115 },
            new DataGridViewTextBoxColumn { Name = "TyLeThu", HeaderText = "Tỷ lệ thu (%)", DataPropertyName = "TyLeThu", FillWeight = 12, MinimumWidth = 95 }
        );
        UiComponentFactory.ConfigureNumberColumn(_dgvRecent6, "SoHoaDon", "Số hóa đơn");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRecent6, "TongPhatSinh", "Phát sinh (VNĐ)");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRecent6, "TongDaThu", "Thực thu (VNĐ)");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRecent6, "TongConNo", "Còn nợ (VNĐ)");
        UiComponentFactory.ConfigureNumberColumn(_dgvRecent6, "TyLeThu", "Tỷ lệ thu (%)", "0.0");

        var gridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Controls.Add(_dgvRecent6);
        _lblEmptyRecent = UiComponentFactory.CreateEmptyStateOverlay(gridCard, "Chưa có dữ liệu 6 tháng gần nhất.");
        split.Panel2.Controls.Add(gridCard);

        Controls.Add(split);
        Controls.Add(kpiLayout);
        Controls.Add(filterBar);
    }

    private void LoadDashboard()
    {
        try
        {
            _currentSummary = _reportService.GetDashboardSummary((int)_numThang.Value, (int)_numNam.Value);

            _lblValSvDangO.Text = $"{_currentSummary.SoSinhVienDangO:#,##0}";
            _lblValGiuong.Text = $"{_currentSummary.SoGiuongDangSuDung:#,##0} / {_currentSummary.TongSoGiuong:#,##0}";
            _lblValTyLeLapDay.Text = $"{_currentSummary.TyLeLapDay:0.0}%";
            _lblValDoanhThu.Text = $"{_currentSummary.DoanhThuThang:#,##0} đ";
            _lblValCongNo.Text = $"{_currentSummary.TongCongNo:#,##0} đ";
            _lblValQuaHan.Text = $"{_currentSummary.SoHoaDonQuaHan:#,##0} HĐ";

            _dgvRecent6.DataSource = _currentSummary.DoanhThu6ThangGanNhat.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvRecent6, _lblEmptyRecent);
            _chartPanel.Invalidate();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DrawRecent6Chart(Graphics g, Rectangle bounds)
    {
        var data = _currentSummary?.DoanhThu6ThangGanNhat
            .Select(x => (
                x.Ky,
                Math.Round(x.TongDaThu / 1_000_000m, 2),
                Math.Round(x.TongConNo / 1_000_000m, 2)))
            .ToList()
            ?? new List<(string, decimal, decimal)>();

        ChartRenderer.DrawGroupedBarChart(
            g,
            bounds,
            "Xu hướng Doanh thu thực thu & Công nợ 6 tháng gần nhất",
            data,
            "Thực thu",
            DesignTokens.Success,
            "Còn nợ",
            DesignTokens.Warning,
            "Triệu VNĐ",
            "0.#");
    }

    private void ExportDashboard(ReportExportFormat format)
    {
        if (_currentSummary is null)
            return;

        try
        {
            var exporter = _exporterFactory.CreateExporter(format);
            using var dialog = new SaveFileDialog
            {
                Filter = exporter.FileFilter,
                FileName = $"DashboardTongHop_{_currentSummary.Nam}{_currentSummary.Thang:D2}{exporter.FileExtension}"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            var headers = new[] { "Chỉ tiêu đối chiếu", "Giá trị", "Nguồn phân hệ" };
            var rows = new List<IReadOnlyList<string>>
            {
                new[] { "Sinh viên đang lưu trú", _currentSummary.SoSinhVienDangO.ToString("#,##0"), "Lưu trú" },
                new[] { "Giường đang sử dụng / Tổng giường", $"{_currentSummary.SoGiuongDangSuDung:#,##0} / {_currentSummary.TongSoGiuong:#,##0}", "Lưu trú" },
                new[] { "Tỷ lệ lấp đầy (%)", $"{_currentSummary.TyLeLapDay:0.0}%", "Lưu trú" },
                new[] { $"Doanh thu kỳ {_currentSummary.Thang:D2}/{_currentSummary.Nam} (VNĐ)", _currentSummary.DoanhThuThang.ToString("#,##0"), "Tài chính" },
                new[] { "Tổng công nợ hiện tại (VNĐ)", _currentSummary.TongCongNo.ToString("#,##0"), "Tài chính" },
                new[] { "Số hóa đơn quá hạn", _currentSummary.SoHoaDonQuaHan.ToString("#,##0"), "Tài chính" }
            };

            exporter.Export(
                dialog.FileName,
                $"BÁO CÁO TỔNG HỢP LIÊN PHÂN HỆ KỲ {_currentSummary.Thang:D2}/{_currentSummary.Nam}",
                headers,
                rows);

            MessageBox.Show($"Xuất Dashboard {exporter.FormatName} thành công:\n{dialog.FileName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private static Panel CreateKpiCard(string title, string subtitle, Color accentColor, out Label valueLabel)
    {
        var card = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2));
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(4, 0, 4, 0);

        var bar = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = accentColor };
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 20,
            Font = DesignTokens.FontCaptionBold,
            ForeColor = DesignTokens.TextSecondary,
            TextAlign = ContentAlignment.BottomLeft
        };

        var lblSub = new Label
        {
            Text = subtitle,
            Dock = DockStyle.Bottom,
            Height = 16,
            Font = DesignTokens.FontCaption,
            ForeColor = DesignTokens.TextSecondary,
            TextAlign = ContentAlignment.TopLeft
        };

        valueLabel = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            Font = DesignTokens.FontKpiValue,
            ForeColor = accentColor,
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblSub);
        card.Controls.Add(lblTitle);
        card.Controls.Add(bar);
        return card;
    }

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }
}
