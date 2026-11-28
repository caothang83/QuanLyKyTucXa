using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// Form Báo cáo Doanh thu theo kỳ (có biểu đồ) và Công nợ quá hạn (TV2 - frm031).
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
    private Panel _chartPanel = null!;
    private Label _lblRevenueSummary = null!;

    // Tab 2: Công nợ
    private CheckBox _chkOnlyOverdue = null!;
    private DataGridView _dgvDebt = null!;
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
        Text = "Báo cáo Doanh thu & Công nợ quá hạn";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Padding = new Padding(12);

        var tabControl = new TabControl { Dock = DockStyle.Fill };

        var tabRevenue = new TabPage("Doanh thu theo tháng/năm") { BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(8) };
        BuildRevenueTab(tabRevenue);

        var tabDebt = new TabPage("Công nợ & Hóa đơn quá hạn") { BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(8) };
        BuildDebtTab(tabDebt);

        tabControl.TabPages.AddRange(new[] { tabRevenue, tabDebt });
        Controls.Add(tabControl);
    }

    private void BuildRevenueTab(TabPage tab)
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White, Padding = new Padding(10) };
        var lblNam = new Label { Text = "Năm báo cáo:", AutoSize = true, Location = new Point(12, 16) };
        _numNam = new NumericUpDown
        {
            Location = new Point(106, 12),
            Width = 80,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year
        };

        var btnLoad = CreateButton("Xem báo cáo", new Point(198, 10), Color.FromArgb(37, 99, 235), 110);
        btnLoad.Click += (_, _) => LoadRevenue();

        var btnExcel = CreateButton("Xuất Excel", new Point(320, 10), Color.FromArgb(22, 163, 74), 100);
        btnExcel.Click += (_, _) => ExportRevenue(ReportExportFormat.Excel);

        var btnPdf = CreateButton("Xuất PDF", new Point(430, 10), Color.FromArgb(220, 38, 38), 96);
        btnPdf.Click += (_, _) => ExportRevenue(ReportExportFormat.Pdf);

        _lblRevenueSummary = new Label
        {
            AutoSize = true,
            Location = new Point(544, 16),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };

        topBar.Controls.AddRange(new Control[] { lblNam, _numNam, btnLoad, btnExcel, btnPdf, _lblRevenueSummary });

        _chartPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 220,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        _chartPanel.Paint += (_, e) => DrawRevenueChart(e.Graphics, _chartPanel.ClientRectangle);
        _chartPanel.Resize += (_, _) => _chartPanel.Invalidate();

        _dgvRevenue = CreateGrid();
        _dgvRevenue.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Ky", HeaderText = "Kỳ", DataPropertyName = "Ky", FillWeight = 12, MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "SoHoaDon", HeaderText = "Số hóa đơn", DataPropertyName = "SoHoaDon", FillWeight = 12, MinimumWidth = 85 },
            CreateMoneyCol("TongPhatSinh", "Tổng phát sinh (VNĐ)", "TongPhatSinh", 22, 130),
            CreateMoneyCol("TongDaThu", "Thực thu (VNĐ)", "TongDaThu", 22, 120),
            CreateMoneyCol("TongConNo", "Còn nợ (VNĐ)", "TongConNo", 20, 115),
            new DataGridViewTextBoxColumn
            {
                Name = "TyLeThu",
                HeaderText = "Tỷ lệ thu (%)",
                DataPropertyName = "TyLeThu",
                FillWeight = 12,
                MinimumWidth = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "0.0", Alignment = DataGridViewContentAlignment.MiddleRight }
            }
        );

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        gridWrap.Controls.Add(_dgvRevenue);

        tab.Controls.Add(gridWrap);
        tab.Controls.Add(_chartPanel);
        tab.Controls.Add(topBar);
    }

    private void BuildDebtTab(TabPage tab)
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White, Padding = new Padding(10) };

        _chkOnlyOverdue = new CheckBox { Text = "Chỉ hiện hóa đơn quá hạn", AutoSize = true, Location = new Point(12, 16) };
        _chkOnlyOverdue.CheckedChanged += (_, _) => LoadDebt();

        var btnLoad = CreateButton("Làm mới", new Point(210, 10), Color.FromArgb(37, 99, 235), 96);
        btnLoad.Click += (_, _) => LoadDebt();

        var btnExcel = CreateButton("Xuất Excel", new Point(316, 10), Color.FromArgb(22, 163, 74), 100);
        btnExcel.Click += (_, _) => ExportDebt(ReportExportFormat.Excel);

        var btnPdf = CreateButton("Xuất PDF", new Point(426, 10), Color.FromArgb(220, 38, 38), 96);
        btnPdf.Click += (_, _) => ExportDebt(ReportExportFormat.Pdf);

        _lblDebtSummary = new Label
        {
            AutoSize = true,
            Location = new Point(540, 16),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(185, 28, 28)
        };

        topBar.Controls.AddRange(new Control[] { _chkOnlyOverdue, btnLoad, btnExcel, btnPdf, _lblDebtSummary });

        _dgvDebt = CreateGrid(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvDebt.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaHoaDon", HeaderText = "Mã hóa đơn", DataPropertyName = "MaHoaDon", MinimumWidth = 130 },
            new DataGridViewTextBoxColumn { Name = "KyHoaDon", HeaderText = "Kỳ", DataPropertyName = "KyHoaDon", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng", DataPropertyName = "PhongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "SinhVienId", HeaderText = "SV ID", DataPropertyName = "SinhVienId", MinimumWidth = 65 },
            CreateMoneyCol("TongTien", "Tổng tiền", "TongTien", 13, 110),
            CreateMoneyCol("DaThanhToan", "Đã thu", "DaThanhToan", 12, 105),
            CreateMoneyCol("ConNo", "Còn nợ", "ConNo", 13, 110),
            new DataGridViewTextBoxColumn
            {
                Name = "HanThanhToan",
                HeaderText = "Hạn TT",
                DataPropertyName = "HanThanhToan",
                MinimumWidth = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            },
            new DataGridViewTextBoxColumn { Name = "SoNgayQuaHan", HeaderText = "Quá hạn (ngày)", DataPropertyName = "SoNgayQuaHan", MinimumWidth = 110 }
        );
        _dgvDebt.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex >= 0 && _dgvDebt.Rows[e.RowIndex].DataBoundItem is DebtReportDto dto && dto.SoNgayQuaHan > 0)
            {
                _dgvDebt.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
            }
        };

        var gridWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        gridWrap.Controls.Add(_dgvDebt);

        tab.Controls.Add(gridWrap);
        tab.Controls.Add(topBar);
    }

    private void LoadRevenue()
    {
        try
        {
            _revenueData = _reportService.GetRevenueByYear((int)_numNam.Value);
            _dgvRevenue.DataSource = _revenueData.ToList();

            var tongThu = _revenueData.Sum(x => x.TongDaThu);
            var tongNo = _revenueData.Sum(x => x.TongConNo);
            _lblRevenueSummary.Text = $"Tổng thực thu: {tongThu:#,##0} VNĐ | Còn nợ: {tongNo:#,##0} VNĐ";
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

            var tongNo = _debtData.Sum(x => x.ConNo);
            var soQuaHan = _debtData.Count(x => x.SoNgayQuaHan > 0);
            _lblDebtSummary.Text = $"Số HĐ nợ: {_debtData.Count} (Quá hạn: {soQuaHan}) | Tổng công nợ: {tongNo:#,##0} VNĐ";
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DrawRevenueChart(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        using var titleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var axisFont = new Font("Segoe UI", 8F);
        using var barBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
        using var textBrush = new SolidBrush(Color.FromArgb(55, 65, 81));
        using var axisPen = new Pen(Color.FromArgb(203, 213, 225), 1f);

        g.DrawString($"Biểu đồ doanh thu thực thu theo tháng - Năm {(int)_numNam.Value}", titleFont, textBrush, 14, 10);

        if (_revenueData.Count == 0)
            return;

        var left = 56;
        var right = bounds.Width - 20;
        var top = 38;
        var bottom = bounds.Height - 32;
        if (right <= left || bottom <= top)
            return;

        g.DrawLine(axisPen, left, bottom, right, bottom);
        g.DrawLine(axisPen, left, top, left, bottom);

        var maxVal = Math.Max(1m, _revenueData.Max(x => x.TongDaThu));
        var slotWidth = (float)(right - left) / _revenueData.Count;
        var barWidth = Math.Max(12f, slotWidth * 0.55f);

        for (var i = 0; i < _revenueData.Count; i++)
        {
            var item = _revenueData[i];
            var ratio = (float)(item.TongDaThu / maxVal);
            var barHeight = ratio * (bottom - top - 16);
            var x = left + i * slotWidth + (slotWidth - barWidth) / 2f;
            var y = bottom - barHeight;

            g.FillRectangle(barBrush, x, y, barWidth, barHeight);
            g.DrawString($"T{item.Thang}", axisFont, textBrush, x, bottom + 6);
        }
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

    private static DataGridView CreateGrid(
        DataGridViewAutoSizeColumnsMode autoSizeMode = DataGridViewAutoSizeColumnsMode.Fill)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            ScrollBars = ScrollBars.Both,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode = autoSizeMode
        };
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        return grid;
    }

    private static DataGridViewTextBoxColumn CreateMoneyCol(
        string name,
        string header,
        string prop,
        float weight,
        int minWidth = 105)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = prop,
            FillWeight = weight,
            MinimumWidth = minWidth,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
        };
    }

    private static Button CreateButton(string text, Point loc, Color color, int width)
    {
        var btn = new Button
        {
            Text = text,
            Location = loc,
            Size = new Size(width, 32),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }
}
