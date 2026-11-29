using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Patterns.Factory;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// 2 Báo cáo của TV1:
/// 1) Tỷ lệ lấp đầy phòng/giường theo tòa nhà (bảng + biểu đồ cột chuẩn GDI+).
/// 2) Danh sách sinh viên đang lưu trú & hợp đồng sắp hết hạn.
/// Hỗ trợ xuất Excel & PDF qua ReportExporterFactory.
/// </summary>
public class frm030_bc_luu_tru_lap_day : Form
{
    private readonly RoomManagementService _roomService;
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;
    private readonly ReportExporterFactory _exporterFactory;

    private IReadOnlyList<OccupancyReportDto> _occupancyData = Array.Empty<OccupancyReportDto>();
    private DataGridView _dgvOccupancy = null!;
    private Label _lblEmptyOccupancy = null!;
    private Panel _pnlChart = null!;
    private Label _lblOccupancyTotal = null!;

    private NumericUpDown _numDaysAhead = null!;
    private CheckBox _chkShowAllActive = null!;
    private DataGridView _dgvExpiring = null!;
    private Label _lblEmptyExpiring = null!;
    private Label _lblExpiringTotal = null!;

    public frm030_bc_luu_tru_lap_day(
        RoomManagementService roomService,
        ContractService contractService,
        StudentService studentService,
        ReportExporterFactory exporterFactory)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _exporterFactory = exporterFactory ?? throw new ArgumentNullException(nameof(exporterFactory));

        InitializeLayout();
        Load += (_, _) => TaiToanBoBaoCao();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Báo cáo Lưu trú & Tỷ lệ lấp đầy");

        var tabs = new TabControl { Dock = DockStyle.Fill };

        // ==================== TAB 1: TỶ LỆ LẤP ĐẦY ====================
        var tabOccupancy = new TabPage("1. Tỷ lệ lấp đầy theo tòa nhà")
        {
            BackColor = DesignTokens.Canvas,
            Padding = new Padding(DesignTokens.Space2)
        };

        var pnlOccFilter = UiComponentFactory.CreateFilterFlowBar();
        var btnRefreshOcc = UiComponentFactory.CreatePrimaryButton("Làm mới số liệu", width: 132, height: DesignTokens.ButtonHeightSm);
        btnRefreshOcc.Margin = new Padding(0, DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space1);
        btnRefreshOcc.Click += (_, _) => TaiBaoCaoLapDay();

        var btnExcelOcc = UiComponentFactory.CreateSecondaryButton("Xuất Excel", width: 100, height: DesignTokens.ButtonHeightSm);
        btnExcelOcc.Margin = new Padding(0, DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space1);
        btnExcelOcc.Click += (_, _) => XuatBaoCao(_dgvOccupancy, ReportExportFormat.Excel, "BaoCao_TyLeLapDay", "BÁO CÁO TỶ LỆ LẤP ĐẦY THEO TÒA NHÀ");

        var btnPdfOcc = UiComponentFactory.CreateSecondaryButton("Xuất PDF", width: 96, height: DesignTokens.ButtonHeightSm);
        btnPdfOcc.Margin = new Padding(0, DesignTokens.Space1, 0, DesignTokens.Space1);
        btnPdfOcc.Click += (_, _) => XuatBaoCao(_dgvOccupancy, ReportExportFormat.Pdf, "BaoCao_TyLeLapDay", "BÁO CÁO TỶ LỆ LẤP ĐẦY THEO TÒA NHÀ");

        pnlOccFilter.Controls.AddRange(new Control[] { btnRefreshOcc, btnExcelOcc, btnPdfOcc });

        var pnlOccSummary = UiComponentFactory.CreateSummaryBanner(out _lblOccupancyTotal);
        _lblOccupancyTotal.Text = "Toàn KTX: 0/0 giường đang sử dụng   •   Tỷ lệ lấp đầy chung: 0.00%";

        var splitOcc = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 240,
            SplitterWidth = 8,
            BackColor = DesignTokens.Canvas
        };

        var pnlOccGridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        pnlOccGridCard.Dock = DockStyle.Fill;
        _dgvOccupancy = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        pnlOccGridCard.Controls.Add(_dgvOccupancy);
        _lblEmptyOccupancy = UiComponentFactory.CreateEmptyStateOverlay(pnlOccGridCard, "Chưa có dữ liệu tòa nhà / phòng ở.");
        splitOcc.Panel1.Controls.Add(pnlOccGridCard);

        _pnlChart = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        _pnlChart.Dock = DockStyle.Fill;
        _pnlChart.Paint += VeBieuDoLapDay;
        _pnlChart.Resize += (_, _) => _pnlChart.Invalidate();
        splitOcc.Panel2.Controls.Add(_pnlChart);

        var spacerOcc = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        tabOccupancy.Controls.Add(splitOcc);
        tabOccupancy.Controls.Add(spacerOcc);
        tabOccupancy.Controls.Add(pnlOccSummary);
        tabOccupancy.Controls.Add(pnlOccFilter);

        // ==================== TAB 2: SV LƯU TRÚ & SẮP HẾT HẠN ====================
        var tabExpiring = new TabPage("2. Sinh viên lưu trú & Hợp đồng sắp hết hạn")
        {
            BackColor = DesignTokens.Canvas,
            Padding = new Padding(DesignTokens.Space2)
        };

        var pnlExpFilter = UiComponentFactory.CreateFilterFlowBar();
        pnlExpFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Sắp hết hạn trong (ngày):"));
        _numDaysAhead = new NumericUpDown
        {
            Width = 72,
            Minimum = 1,
            Maximum = 365,
            Value = 30,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2)
        };
        pnlExpFilter.Controls.Add(_numDaysAhead);

        _chkShowAllActive = new CheckBox
        {
            Text = "Hiển thị tất cả HĐ đang hiệu lực",
            AutoSize = true,
            ForeColor = DesignTokens.TextPrimary,
            Margin = new Padding(0, DesignTokens.Space2 + 2, DesignTokens.Space3, DesignTokens.Space2)
        };
        _chkShowAllActive.CheckedChanged += (_, _) => _numDaysAhead.Enabled = !_chkShowAllActive.Checked;
        pnlExpFilter.Controls.Add(_chkShowAllActive);

        var btnFilterExp = UiComponentFactory.CreatePrimaryButton("Xem báo cáo", width: 112, height: DesignTokens.ButtonHeightSm);
        btnFilterExp.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnFilterExp.Click += (_, _) => TaiBaoCaoSapHetHan();
        pnlExpFilter.Controls.Add(btnFilterExp);

        var btnExcelExp = UiComponentFactory.CreateSecondaryButton("Xuất Excel", width: 100, height: DesignTokens.ButtonHeightSm);
        btnExcelExp.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnExcelExp.Click += (_, _) => XuatBaoCao(_dgvExpiring, ReportExportFormat.Excel, "BaoCao_SinhVien_SapHetHanHD", "DANH SÁCH SINH VIÊN LƯU TRÚ & HỢP ĐỒNG SẮP HẾT HẠN");
        pnlExpFilter.Controls.Add(btnExcelExp);

        var btnPdfExp = UiComponentFactory.CreateSecondaryButton("Xuất PDF", width: 96, height: DesignTokens.ButtonHeightSm);
        btnPdfExp.Margin = new Padding(0, DesignTokens.Space2 - 2, 0, DesignTokens.Space2);
        btnPdfExp.Click += (_, _) => XuatBaoCao(_dgvExpiring, ReportExportFormat.Pdf, "BaoCao_SinhVien_SapHetHanHD", "DANH SÁCH SINH VIÊN LƯU TRÚ & HỢP ĐỒNG SẮP HẾT HẠN");
        pnlExpFilter.Controls.Add(btnPdfExp);

        var pnlExpSummary = UiComponentFactory.CreateSummaryBanner(
            out _lblExpiringTotal,
            DesignTokens.Warning,
            DesignTokens.WarningSoft,
            DesignTokens.WarningText);
        _lblExpiringTotal.Text = "Số hợp đồng sắp hết hạn: 0";

        var pnlExpGridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        pnlExpGridCard.Dock = DockStyle.Fill;
        _dgvExpiring = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        pnlExpGridCard.Controls.Add(_dgvExpiring);
        _lblEmptyExpiring = UiComponentFactory.CreateEmptyStateOverlay(pnlExpGridCard, "Không có hợp đồng nào khớp điều kiện thống kê.");

        var spacerExp = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        tabExpiring.Controls.Add(pnlExpGridCard);
        tabExpiring.Controls.Add(spacerExp);
        tabExpiring.Controls.Add(pnlExpSummary);
        tabExpiring.Controls.Add(pnlExpFilter);

        tabs.TabPages.AddRange(new[] { tabOccupancy, tabExpiring });
        Controls.Add(tabs);
    }

    private void TaiToanBoBaoCao()
    {
        TaiBaoCaoLapDay();
        TaiBaoCaoSapHetHan();
    }

    private void TaiBaoCaoLapDay()
    {
        var buildings = _roomService.GetAllBuildings();
        var allRooms = _roomService.SearchRooms(null, null, null);

        _occupancyData = buildings.Select(b =>
        {
            var rooms = allRooms.Where(r => r.ToaNhaId == b.Id).ToList();
            return new OccupancyReportDto
            {
                ToaNhaId = b.Id,
                MaToaNha = b.MaToaNha,
                TenToaNha = b.TenToaNha,
                TongPhong = rooms.Count,
                PhongConTrong = rooms.Count(r => r.TrangThai == TrangThaiPhong.ConTrong),
                PhongDaDay = rooms.Count(r => r.TrangThai == TrangThaiPhong.DaDay),
                PhongBaoTri = rooms.Count(r => r.TrangThai == TrangThaiPhong.BaoTri),
                TongSucChua = rooms.Sum(r => r.SucChua),
                SoNguoiDangO = rooms.Sum(r => r.SoNguoiDangO)
            };
        }).ToList();

        _dgvOccupancy.DataSource = _occupancyData.Select(x => new
        {
            x.MaToaNha,
            x.TenToaNha,
            x.TongPhong,
            x.PhongConTrong,
            x.PhongDaDay,
            x.PhongBaoTri,
            x.TongSucChua,
            x.SoNguoiDangO,
            x.SoChoTrong,
            x.TyLeLapDayPhanTram
        }).ToList();

        UiComponentFactory.SetHeaderTexts(_dgvOccupancy, new Dictionary<string, string>
        {
            ["MaToaNha"] = "Mã tòa",
            ["TenToaNha"] = "Tên tòa nhà"
        });
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "TongPhong", "Tổng phòng", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "PhongConTrong", "Còn trống", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "PhongDaDay", "Đã đầy", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "PhongBaoTri", "Bảo trì", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "TongSucChua", "Tổng sức chứa", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "SoNguoiDangO", "Đang ở", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "SoChoTrong", "Chỗ trống", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvOccupancy, "TyLeLapDayPhanTram", "Tỷ lệ lấp đầy (%)", "0.00");

        var totalBeds = _occupancyData.Sum(x => x.TongSucChua);
        var occupied = _occupancyData.Sum(x => x.SoNguoiDangO);
        var rate = totalBeds == 0 ? 0m : Math.Round((decimal)occupied * 100m / totalBeds, 2);
        _lblOccupancyTotal.Text = $"Toàn KTX: {occupied:#,##0}/{totalBeds:#,##0} giường đang sử dụng   •   Tỷ lệ lấp đầy chung: {rate:0.00}%";

        UiComponentFactory.ToggleEmptyState(_dgvOccupancy, _lblEmptyOccupancy);
        _pnlChart.Invalidate();
    }

    private void TaiBaoCaoSapHetHan()
    {
        var studentMap = _studentService.GetAllStudents().ToDictionary(s => s.Id);
        var roomMap = _roomService.SearchRooms(null, null, null).ToDictionary(r => r.Id);

        IReadOnlyList<HopDong> contracts = _chkShowAllActive.Checked
            ? _contractService.GetContractsByStatus(TrangThaiHopDong.HieuLuc)
            : _contractService.GetExpiringContracts((int)_numDaysAhead.Value);

        _dgvExpiring.DataSource = contracts.Select(c =>
        {
            studentMap.TryGetValue(c.SinhVienId, out var sv);
            roomMap.TryGetValue(c.PhongId, out var p);
            var daysLeft = (c.NgayKetThuc.Date - DateTime.Today).Days;

            return new
            {
                c.MaHopDong,
                MaSinhVien = sv?.MaSinhVien ?? $"SV#{c.SinhVienId}",
                HoTen = sv?.HoTen ?? string.Empty,
                SoDienThoai = sv?.SoDienThoai ?? string.Empty,
                MaPhong = p?.MaPhong ?? $"P#{c.PhongId}",
                c.NgayBatDau,
                c.NgayKetThuc,
                SoNgayConLai = daysLeft
            };
        }).ToList();

        UiComponentFactory.SetHeaderTexts(_dgvExpiring, new Dictionary<string, string>
        {
            ["MaHopDong"] = "Mã hợp đồng",
            ["MaSinhVien"] = "Mã SV",
            ["HoTen"] = "Họ và tên",
            ["SoDienThoai"] = "Điện thoại",
            ["MaPhong"] = "Mã phòng"
        });
        UiComponentFactory.ConfigureDateColumn(_dgvExpiring, "NgayBatDau", "Ngày bắt đầu");
        UiComponentFactory.ConfigureDateColumn(_dgvExpiring, "NgayKetThuc", "Ngày kết thúc");
        UiComponentFactory.ConfigureNumberColumn(_dgvExpiring, "SoNgayConLai", "Số ngày còn lại", "0");

        _lblExpiringTotal.Text = _chkShowAllActive.Checked
            ? $"Tổng số sinh viên đang lưu trú (HĐ hiệu lực): {contracts.Count}"
            : $"Số hợp đồng sắp hết hạn trong {_numDaysAhead.Value} ngày tới: {contracts.Count}";

        UiComponentFactory.ToggleEmptyState(_dgvExpiring, _lblEmptyExpiring);
    }

    private void VeBieuDoLapDay(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var titleBrush = new SolidBrush(DesignTokens.TextHeading);
        using var textBrush = new SolidBrush(DesignTokens.TextPrimary);
        using var mutedBrush = new SolidBrush(DesignTokens.TextSecondary);
        using var axisPen = new Pen(DesignTokens.Border, 1f);
        using var gridPen = new Pen(DesignTokens.BorderSubtle, 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
        using var barBrush = new SolidBrush(DesignTokens.Primary);

        g.DrawString("Biểu đồ tỷ lệ lấp đầy (%) theo tòa nhà", DesignTokens.FontSection, titleBrush, 16, 12);

        if (_occupancyData.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu tòa nhà để hiển thị biểu đồ.", DesignTokens.FontBody, mutedBrush, 16, 46);
            return;
        }

        int marginLeft = 56, marginBottom = 42, marginTop = 48, marginRight = 24;
        int chartWidth = Math.Max(120, _pnlChart.ClientSize.Width - marginLeft - marginRight);
        int chartHeight = Math.Max(80, _pnlChart.ClientSize.Height - marginTop - marginBottom);

        // Vẽ trục Y với 5 mốc 0% -> 100% và đường lưới ngang
        using var rightFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        for (int step = 0; step <= 4; step++)
        {
            int pct = step * 25;
            int yTick = marginTop + chartHeight - (int)(chartHeight * (pct / 100.0));
            g.DrawLine(step == 0 ? axisPen : gridPen, marginLeft, yTick, marginLeft + chartWidth, yTick);
            g.DrawString($"{pct}%", DesignTokens.FontCaption, mutedBrush, new RectangleF(4, yTick - 10, marginLeft - 10, 20), rightFormat);
        }
        g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + chartHeight);

        int slotWidth = chartWidth / _occupancyData.Count;
        int barWidth = Math.Clamp(slotWidth - 28, 28, 72);
        using var centerFormat = new StringFormat { Alignment = StringAlignment.Center };

        for (int i = 0; i < _occupancyData.Count; i++)
        {
            var item = _occupancyData[i];
            int barHeight = (int)(chartHeight * (double)Math.Min(100m, item.TyLeLapDayPhanTram) / 100.0);
            int x = marginLeft + i * slotWidth + (slotWidth - barWidth) / 2;
            int y = marginTop + chartHeight - barHeight;

            g.FillRectangle(barBrush, x, y, barWidth, barHeight);

            var valueRect = new RectangleF(x - 10, Math.Max(marginTop - 18, y - 18), barWidth + 20, 16);
            g.DrawString($"{item.TyLeLapDayPhanTram:0.#}%", DesignTokens.FontCaptionBold, textBrush, valueRect, centerFormat);

            var labelRect = new RectangleF(x - 12, marginTop + chartHeight + 8, barWidth + 24, 18);
            g.DrawString(item.MaToaNha, DesignTokens.FontCaption, mutedBrush, labelRect, centerFormat);
        }
    }

    private void XuatBaoCao(DataGridView grid, ReportExportFormat format, string defaultFileName, string reportTitle)
    {
        if (grid.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var exporter = _exporterFactory.CreateExporter(format);
            using var sfd = new SaveFileDialog
            {
                Filter = exporter.FileFilter,
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd}{exporter.FileExtension}"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var visibleCols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            var headers = visibleCols.Select(c => c.HeaderText).ToList();
            var rows = new List<IReadOnlyList<string>>();

            foreach (DataGridViewRow row in grid.Rows)
            {
                var values = visibleCols.Select(c =>
                {
                    var val = row.Cells[c.Index].Value;
                    return val switch
                    {
                        DateTime dt => dt.ToString("dd/MM/yyyy"),
                        decimal dec => dec.ToString(c.DefaultCellStyle.Format is { Length: > 0 } fmt ? fmt : "#,##0"),
                        _ => Convert.ToString(val) ?? string.Empty
                    };
                }).ToList();
                rows.Add(values);
            }

            exporter.Export(sfd.FileName, reportTitle, headers, rows);
            MessageBox.Show($"Xuất báo cáo {exporter.FormatName} thành công:\n{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
            MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
        }
    }
}
