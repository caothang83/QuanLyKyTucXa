using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// Form Báo cáo Doanh thu theo kỳ (ChartRenderer) và Công nợ quá hạn (TV2 - frm031).
/// </summary>
public class frm031_bc_doanh_thu_cong_no : Form
{
    private readonly ReportService _reportService;
    private readonly ReportExporterFactory _exporterFactory;

    private IReadOnlyList<RevenueReportDto> _revenueData = Array.Empty<RevenueReportDto>();
    private IReadOnlyList<DebtReportDto> _debtData = Array.Empty<DebtReportDto>();

    // Tab 1: Doanh thu
    private NumericUpDown _numNam = null!;
    private DataGridView _dgvRevenue = null!;
    private Label _lblEmptyRevenue = null!;
    private Panel _chartPanel = null!;
    private Label _lblRevenueSummary = null!;

    // Tab 2: Công nợ
    private CheckBox _chkOnlyOverdue = null!;
    private DataGridView _dgvDebt = null!;
    private Label _lblEmptyDebt = null!;
    private Label _lblDebtSummary = null!;

    public frm031_bc_doanh_thu_cong_no(ReportService reportService, ReportExporterFactory exporterFactory)
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        _exporterFactory = exporterFactory ?? throw new ArgumentNullException(nameof(exporterFactory));

        InitializeLayout();
        Load += (_, _) =>
        {
            LoadRevenue();
            LoadDebt();
        };
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Báo cáo Doanh thu & Công nợ quá hạn");

        var tabControl = new TabControl { Dock = DockStyle.Fill };

        var tabRevenue = new TabPage("Doanh thu theo tháng/năm") { BackColor = DesignTokens.Canvas, Padding = new Padding(DesignTokens.Space2) };
        BuildRevenueTab(tabRevenue);

        var tabDebt = new TabPage("Công nợ & Hóa đơn quá hạn") { BackColor = DesignTokens.Canvas, Padding = new Padding(DesignTokens.Space2) };
        BuildDebtTab(tabDebt);

        tabControl.TabPages.AddRange(new[] { tabRevenue, tabDebt });
        Controls.Add(tabControl);
    }

    private void BuildRevenueTab(TabPage tab)
    {
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        var lblNam = UiComponentFactory.CreateFilterLabel("Năm báo cáo:");
        _numNam = new NumericUpDown
        {
            Width = 80,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var btnLoad = UiComponentFactory.CreatePrimaryButton("Xem báo cáo", 116, DesignTokens.ButtonHeightSm);
        btnLoad.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnLoad.Click += (_, _) => LoadRevenue();

        var btnExcel = UiComponentFactory.CreateSecondaryButton("Xuất Excel", 100, DesignTokens.ButtonHeightSm);
        btnExcel.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnExcel.Click += (_, _) => ExportRevenue(ReportExportFormat.Excel);

        var btnPdf = UiComponentFactory.CreateSecondaryButton("Xuất PDF", 96, DesignTokens.ButtonHeightSm);
        btnPdf.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnPdf.Click += (_, _) => ExportRevenue(ReportExportFormat.Pdf);

        filterBar.Controls.AddRange(new Control[] { lblNam, _numNam, btnLoad, btnExcel, btnPdf });

        var summaryBanner = UiComponentFactory.CreateSummaryBanner(out _lblRevenueSummary);

        _chartPanel = UiComponentFactory.CreateCardPanel(new Padding(1));
        _chartPanel.Dock = DockStyle.Bottom;
        _chartPanel.Height = 230;
        _chartPanel.Paint += (_, e) => DrawRevenueChart(e.Graphics, _chartPanel.ClientRectangle);
        _chartPanel.Resize += (_, _) => _chartPanel.Invalidate();

        _dgvRevenue = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.Fill);
        _dgvRevenue.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Ky", HeaderText = "Kỳ", DataPropertyName = "Ky", FillWeight = 12, MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "SoHoaDon", HeaderText = "Số hóa đơn", DataPropertyName = "SoHoaDon", FillWeight = 12, MinimumWidth = 85 },
            new DataGridViewTextBoxColumn { Name = "TongPhatSinh", HeaderText = "Tổng phát sinh (VNĐ)", DataPropertyName = "TongPhatSinh", FillWeight = 22, MinimumWidth = 130 },
            new DataGridViewTextBoxColumn { Name = "TongDaThu", HeaderText = "Thực thu (VNĐ)", DataPropertyName = "TongDaThu", FillWeight = 22, MinimumWidth = 120 },
            new DataGridViewTextBoxColumn { Name = "TongConNo", HeaderText = "Còn nợ (VNĐ)", DataPropertyName = "TongConNo", FillWeight = 20, MinimumWidth = 115 },
            new DataGridViewTextBoxColumn { Name = "TyLeThu", HeaderText = "Tỷ lệ thu (%)", DataPropertyName = "TyLeThu", FillWeight = 12, MinimumWidth = 95 }
        );
        UiComponentFactory.ConfigureNumberColumn(_dgvRevenue, "SoHoaDon", "Số hóa đơn");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRevenue, "TongPhatSinh", "Tổng phát sinh (VNĐ)");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRevenue, "TongDaThu", "Thực thu (VNĐ)");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRevenue, "TongConNo", "Còn nợ (VNĐ)");
        UiComponentFactory.ConfigureNumberColumn(_dgvRevenue, "TyLeThu", "Tỷ lệ thu (%)", "0.0");

        var gridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Controls.Add(_dgvRevenue);
        _lblEmptyRevenue = UiComponentFactory.CreateEmptyStateOverlay(gridCard, "Chưa có dữ liệu doanh thu cho năm đã chọn.");

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2) };
        gridWrap.Controls.Add(gridCard);

        tab.Controls.Add(gridWrap);
        tab.Controls.Add(_chartPanel);
        tab.Controls.Add(summaryBanner);
        tab.Controls.Add(filterBar);
    }

    private void BuildDebtTab(TabPage tab)
    {
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        _chkOnlyOverdue = new CheckBox
        {
            Text = "Chỉ hiện hóa đơn quá hạn",
            AutoSize = true,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2 + 3, DesignTokens.Space2, DesignTokens.Space2)
        };
        _chkOnlyOverdue.CheckedChanged += (_, _) => LoadDebt();

        var btnLoad = UiComponentFactory.CreatePrimaryButton("Làm mới", 96, DesignTokens.ButtonHeightSm);
        btnLoad.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnLoad.Click += (_, _) => LoadDebt();

        var btnExcel = UiComponentFactory.CreateSecondaryButton("Xuất Excel", 100, DesignTokens.ButtonHeightSm);
        btnExcel.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnExcel.Click += (_, _) => ExportDebt(ReportExportFormat.Excel);

        var btnPdf = UiComponentFactory.CreateSecondaryButton("Xuất PDF", 96, DesignTokens.ButtonHeightSm);
        btnPdf.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnPdf.Click += (_, _) => ExportDebt(ReportExportFormat.Pdf);

        filterBar.Controls.AddRange(new Control[] { _chkOnlyOverdue, btnLoad, btnExcel, btnPdf });

        var summaryBanner = UiComponentFactory.CreateSummaryBanner(
            out _lblDebtSummary,
            DesignTokens.Danger,
            DesignTokens.DangerSoft,
            DesignTokens.DangerText);

        _dgvDebt = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvDebt.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaHoaDon", HeaderText = "Mã hóa đơn", DataPropertyName = "MaHoaDon", MinimumWidth = 130 },
            new DataGridViewTextBoxColumn { Name = "KyHoaDon", HeaderText = "Kỳ", DataPropertyName = "KyHoaDon", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng", DataPropertyName = "PhongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "SinhVienId", HeaderText = "SV ID", DataPropertyName = "SinhVienId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "TongTien", HeaderText = "Tổng tiền", DataPropertyName = "TongTien", MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { Name = "DaThanhToan", HeaderText = "Đã thu", DataPropertyName = "DaThanhToan", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "ConNo", HeaderText = "Còn nợ", DataPropertyName = "ConNo", MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { Name = "HanThanhToan", HeaderText = "Hạn TT", DataPropertyName = "HanThanhToan", MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "SoNgayQuaHan", HeaderText = "Quá hạn (ngày)", DataPropertyName = "SoNgayQuaHan", MinimumWidth = 110 }
        );
        UiComponentFactory.ConfigureMoneyColumn(_dgvDebt, "TongTien", "Tổng tiền");
        UiComponentFactory.ConfigureMoneyColumn(_dgvDebt, "DaThanhToan", "Đã thu");
        UiComponentFactory.ConfigureMoneyColumn(_dgvDebt, "ConNo", "Còn nợ");
        UiComponentFactory.ConfigureDateColumn(_dgvDebt, "HanThanhToan", "Hạn TT");
        UiComponentFactory.ConfigureNumberColumn(_dgvDebt, "SoNgayQuaHan", "Quá hạn (ngày)");
        _dgvDebt.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex >= 0 && _dgvDebt.Rows[e.RowIndex].DataBoundItem is DebtReportDto dto && dto.SoNgayQuaHan > 0)
            {
                _dgvDebt.Rows[e.RowIndex].DefaultCellStyle.BackColor = DesignTokens.DangerSoft;
            }
        };

        var gridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Controls.Add(_dgvDebt);
        _lblEmptyDebt = UiComponentFactory.CreateEmptyStateOverlay(gridCard, "Không có hóa đơn công nợ hoặc quá hạn.");

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, 0) };
        gridWrap.Controls.Add(gridCard);

        tab.Controls.Add(gridWrap);
        tab.Controls.Add(summaryBanner);
        tab.Controls.Add(filterBar);
    }

    private void LoadRevenue()
    {
        try
        {
            _revenueData = _reportService.GetRevenueByYear((int)_numNam.Value);
            _dgvRevenue.DataSource = _revenueData.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvRevenue, _lblEmptyRevenue);

            var tongThu = _revenueData.Sum(x => x.TongDaThu);
            var tongNo = _revenueData.Sum(x => x.TongConNo);
            _lblRevenueSummary.Text = $"Năm {(int)_numNam.Value} — Tổng thực thu: {tongThu:#,##0} VNĐ | Tổng còn nợ: {tongNo:#,##0} VNĐ";
            _chartPanel.Invalidate();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void LoadDebt()
    {
        try
        {
            _debtData = _reportService.GetDebtAndOverdueReport(_chkOnlyOverdue.Checked);
            _dgvDebt.DataSource = _debtData.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvDebt, _lblEmptyDebt);

            var tongNo = _debtData.Sum(x => x.ConNo);
            var soQuaHan = _debtData.Count(x => x.SoNgayQuaHan > 0);
            _lblDebtSummary.Text = $"Số hóa đơn còn nợ: {_debtData.Count} (Quá hạn: {soQuaHan}) | Tổng công nợ: {tongNo:#,##0} VNĐ";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DrawRevenueChart(Graphics g, Rectangle bounds)
    {
        var chartData = _revenueData
            .Select(x => ($"T{x.Thang}", Math.Round(x.TongDaThu / 1_000_000m, 2)))
            .ToList();

        ChartRenderer.DrawBarChart(
            g,
            bounds,
            $"Biểu đồ doanh thu thực thu theo tháng — Năm {(int)_numNam.Value}",
            chartData,
            DesignTokens.Primary,
            "Triệu VNĐ",
            "0.#");
    }

    private void ExportRevenue(ReportExportFormat format)
    {
        var headers = new[] { "Kỳ", "Số hóa đơn", "Tổng phát sinh (VNĐ)", "Thực thu (VNĐ)", "Còn nợ (VNĐ)", "Tỷ lệ thu (%)" };
        var rows = _revenueData.Select(x => (IReadOnlyList<string>)new[]
        {
            x.Ky,
            x.SoHoaDon.ToString(),
            x.TongPhatSinh.ToString("#,##0"),
            x.TongDaThu.ToString("#,##0"),
            x.TongConNo.ToString("#,##0"),
            x.TyLeThu.ToString("0.0")
        }).ToList();

        ExportWithDialog(format, $"BaoCaoDoanhThu_{(int)_numNam.Value}", $"BÁO CÁO DOANH THU NĂM {(int)_numNam.Value}", headers, rows);
    }

    private void ExportDebt(ReportExportFormat format)
    {
        var headers = new[] { "Mã hóa đơn", "Kỳ", "Phòng ID", "SV ID", "Tổng tiền", "Đã thu", "Còn nợ", "Hạn TT", "Quá hạn (ngày)" };
        var rows = _debtData.Select(x => (IReadOnlyList<string>)new[]
        {
            x.MaHoaDon,
            x.KyHoaDon,
            x.PhongId.ToString(),
            x.SinhVienId.ToString(),
            x.TongTien.ToString("#,##0"),
            x.DaThanhToan.ToString("#,##0"),
            x.ConNo.ToString("#,##0"),
            x.HanThanhToan.ToString("dd/MM/yyyy"),
            x.SoNgayQuaHan.ToString()
        }).ToList();

        var title = _chkOnlyOverdue.Checked ? "BÁO CÁO HÓA ĐƠN QUÁ HẠN" : "BÁO CÁO CÔNG NỢ TỔNG HỢP";
        ExportWithDialog(format, "BaoCaoCongNo", title, headers, rows);
    }

    private void ExportWithDialog(
        ReportExportFormat format,
        string defaultFileName,
        string title,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows)
    {
        try
        {
            var exporter = _exporterFactory.CreateExporter(format);
            using var dialog = new SaveFileDialog
            {
                Filter = exporter.FileFilter,
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd}{exporter.FileExtension}"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            exporter.Export(dialog.FileName, title, headers, rows);
            MessageBox.Show($"Xuất báo cáo {exporter.FormatName} thành công:\n{dialog.FileName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }
}
