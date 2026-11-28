using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// Dashboard tổng hợp liên phân hệ đối chiếu số liệu TV1 (Lưu trú) ↔ TV2 (Tài chính) (frm032).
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

    public frm032_bc_dashboard_tong_hop(ReportService reportService, ReportExporterFactory exporterFactory)
    {
        _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        _exporterFactory = exporterFactory ?? throw new ArgumentNullException(nameof(exporterFactory));

        InitializeLayout();
        Load += (_, _) => LoadDashboard();
    }

    private void InitializeLayout()
    {
        Text = "Dashboard Tổng Hợp Liên Phân Hệ";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Padding = new Padding(12);

        // 1. Thanh chọn kỳ & nút xuất (Top)
        var topBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White, Padding = new Padding(10) };

        var lblKy = new Label { Text = "Kỳ đối chiếu (Tháng/Năm):", AutoSize = true, Location = new Point(12, 16) };
        _numThang = new NumericUpDown
        {
            Location = new Point(190, 12),
            Width = 56,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month
        };
        _numNam = new NumericUpDown
        {
            Location = new Point(252, 12),
            Width = 76,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year
        };

        var btnRefresh = CreateButton("Làm mới", new Point(342, 10), Color.FromArgb(37, 99, 235), 96);
        btnRefresh.Click += (_, _) => LoadDashboard();

        var btnExcel = CreateButton("Xuất Excel", new Point(448, 10), Color.FromArgb(22, 163, 74), 100);
        btnExcel.Click += (_, _) => ExportDashboard(ReportExportFormat.Excel);

        var btnPdf = CreateButton("Xuất PDF", new Point(558, 10), Color.FromArgb(220, 38, 38), 96);
        btnPdf.Click += (_, _) => ExportDashboard(ReportExportFormat.Pdf);

        topBar.Controls.AddRange(new Control[] { lblKy, _numThang, _numNam, btnRefresh, btnExcel, btnPdf });

        // 2. Lưới 6 thẻ KPI đối chiếu TV1 <-> TV2 (Top)
        var kpiLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 110,
            ColumnCount = 6,
            RowCount = 1,
            Padding = new Padding(0, 10, 0, 10)
        };
        for (var i = 0; i < 6; i++)
        {
            kpiLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6f));
        }

        kpiLayout.Controls.Add(CreateKpiCard("SV ĐANG LƯU TRÚ (TV1)", Color.FromArgb(30, 58, 138), out _lblValSvDangO), 0, 0);
        kpiLayout.Controls.Add(CreateKpiCard("GIƯỜNG DÙNG / TỔNG (TV1)", Color.FromArgb(14, 116, 144), out _lblValGiuong), 1, 0);
        kpiLayout.Controls.Add(CreateKpiCard("TỶ LỆ LẤP ĐẦY (TV1)", Color.FromArgb(79, 70, 229), out _lblValTyLeLapDay), 2, 0);
        kpiLayout.Controls.Add(CreateKpiCard("DOANH THU KỲ (TV2)", Color.FromArgb(22, 163, 74), out _lblValDoanhThu), 3, 0);
        kpiLayout.Controls.Add(CreateKpiCard("TỔNG CÔNG NỢ (TV2)", Color.FromArgb(217, 119, 6), out _lblValCongNo), 4, 0);
        kpiLayout.Controls.Add(CreateKpiCard("HÓA ĐƠN QUÁ HẠN (TV2)", Color.FromArgb(220, 38, 38), out _lblValQuaHan), 5, 0);

        // 3. Khu vực biểu đồ & bảng đối chiếu 6 tháng gần nhất (Fill)
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 240
        };

        _chartPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        _chartPanel.Paint += (_, e) => DrawRecent6Chart(e.Graphics, _chartPanel.ClientRectangle);
        _chartPanel.Resize += (_, _) => _chartPanel.Invalidate();
        split.Panel1.Controls.Add(_chartPanel);

        _dgvRecent6 = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            ScrollBars = ScrollBars.Both,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        _dgvRecent6.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        _dgvRecent6.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Ky", HeaderText = "Kỳ", DataPropertyName = "Ky", FillWeight = 12, MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "SoHoaDon", HeaderText = "Số hóa đơn", DataPropertyName = "SoHoaDon", FillWeight = 12, MinimumWidth = 85 },
            CreateMoneyCol("TongPhatSinh", "Phát sinh (VNĐ)", "TongPhatSinh", 22, 120),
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
        split.Panel2.Controls.Add(_dgvRecent6);

        Controls.Add(split);
        Controls.Add(kpiLayout);
        Controls.Add(topBar);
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
            _chartPanel.Invalidate();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void DrawRecent6Chart(Graphics g, Rectangle bounds)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var axisFont = new Font("Segoe UI", 8.5F);
        using var textBrush = new SolidBrush(Color.FromArgb(55, 65, 81));
        using var thuBrush = new SolidBrush(Color.FromArgb(22, 163, 74));
        using var noBrush = new SolidBrush(Color.FromArgb(234, 88, 12));
        using var axisPen = new Pen(Color.FromArgb(203, 213, 225), 1f);

        g.DrawString("Xu hướng Doanh thu thực thu (xanh) & Công nợ (cam) 6 tháng gần nhất", titleFont, textBrush, 14, 10);

        if (_currentSummary is null || _currentSummary.DoanhThu6ThangGanNhat.Count == 0)
            return;

        var data = _currentSummary.DoanhThu6ThangGanNhat;
        var left = 56;
        var right = bounds.Width - 20;
        var top = 40;
        var bottom = bounds.Height - 32;
        if (right <= left || bottom <= top)
            return;

        g.DrawLine(axisPen, left, bottom, right, bottom);
        g.DrawLine(axisPen, left, top, left, bottom);

        var maxVal = Math.Max(1m, data.Max(x => Math.Max(x.TongDaThu, x.TongConNo)));
        var slotW = (float)(right - left) / data.Count;
        var barW = Math.Max(12f, slotW * 0.28f);

        for (var i = 0; i < data.Count; i++)
        {
            var item = data[i];
            var hThu = (float)(item.TongDaThu / maxVal) * (bottom - top - 16);
            var hNo = (float)(item.TongConNo / maxVal) * (bottom - top - 16);

            var groupX = left + i * slotW + (slotW - barW * 2 - 4) / 2f;
            g.FillRectangle(thuBrush, groupX, bottom - hThu, barW, hThu);
            g.FillRectangle(noBrush, groupX + barW + 4, bottom - hNo, barW, hNo);
            g.DrawString(item.Ky, axisFont, textBrush, groupX, bottom + 6);
        }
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
                new[] { "Sinh viên đang lưu trú", _currentSummary.SoSinhVienDangO.ToString("#,##0"), "TV1 - Lưu trú" },
                new[] { "Giường đang sử dụng / Tổng giường", $"{_currentSummary.SoGiuongDangSuDung:#,##0} / {_currentSummary.TongSoGiuong:#,##0}", "TV1 - Lưu trú" },
                new[] { "Tỷ lệ lấp đầy (%)", $"{_currentSummary.TyLeLapDay:0.0}%", "TV1 - Lưu trú" },
                new[] { $"Doanh thu kỳ {_currentSummary.Thang:D2}/{_currentSummary.Nam} (VNĐ)", _currentSummary.DoanhThuThang.ToString("#,##0"), "TV2 - Tài chính" },
                new[] { "Tổng công nợ hiện tại (VNĐ)", _currentSummary.TongCongNo.ToString("#,##0"), "TV2 - Tài chính" },
                new[] { "Số hóa đơn quá hạn", _currentSummary.SoHoaDonQuaHan.ToString("#,##0"), "TV2 - Tài chính" }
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

    private static Panel CreateKpiCard(string title, Color accentColor, out Label valueLabel)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(4, 0, 4, 0),
            Padding = new Padding(10)
        };

        var bar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accentColor };
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 116, 139),
            TextAlign = ContentAlignment.BottomLeft
        };

        valueLabel = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = accentColor,
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        card.Controls.Add(bar);
        return card;
    }

    private static DataGridViewTextBoxColumn CreateMoneyCol(
        string name,
        string header,
        string prop,
        float weight,
        int minWidth = 110)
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
