using System.Text;
using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.UI.Forms.BaoCao;

/// <summary>
/// 2 Báo cáo của TV1:
/// 1) Tỷ lệ lấp đầy phòng/giường theo tòa nhà (bảng + biểu đồ cột GDI+).
/// 2) Danh sách sinh viên đang lưu trú & hợp đồng sắp hết hạn.
/// </summary>
public class frm030_bc_luu_tru_lap_day : Form
{
    private readonly RoomManagementService _roomService;
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;

    private IReadOnlyList<OccupancyReportDto> _occupancyData = Array.Empty<OccupancyReportDto>();
    private DataGridView _dgvOccupancy = null!;
    private Panel _pnlChart = null!;
    private Label _lblOccupancyTotal = null!;

    private NumericUpDown _numDaysAhead = null!;
    private CheckBox _chkShowAllActive = null!;
    private DataGridView _dgvExpiring = null!;
    private Label _lblExpiringTotal = null!;

    public frm030_bc_luu_tru_lap_day(
        RoomManagementService roomService,
        ContractService contractService,
        StudentService studentService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));

        InitializeLayout();
        Load += (_, _) => TaiToanBoBaoCao();
    }

    private void InitializeLayout()
    {
        Text = "Báo cáo Lưu trú & Tỷ lệ lấp đầy";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        var tabs = new TabControl { Dock = DockStyle.Fill };

        // ==================== TAB 1: TỶ LỆ LẤP ĐẦY ====================
        var tabOccupancy = new TabPage("1. Tỷ lệ lấp đầy theo tòa nhà") { BackColor = Color.White, Padding = new Padding(10) };

        var pnlOccTop = new Panel { Dock = DockStyle.Top, Height = 44 };
        _lblOccupancyTotal = new Label
        {
            Location = new Point(4, 12),
            Size = new Size(650, 22),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };
        var btnRefreshOcc = CreateButton("Làm mới", new Point(670, 6), 95, Color.FromArgb(30, 58, 138));
        btnRefreshOcc.Click += (_, _) => TaiBaoCaoLapDay();
        var btnExportOcc = CreateButton("Xuất CSV", new Point(772, 6), 95, Color.FromArgb(22, 163, 74));
        btnExportOcc.Click += (_, _) => XuatCsv(_dgvOccupancy, "BaoCao_TyLeLapDay");
        pnlOccTop.Controls.AddRange(new Control[] { _lblOccupancyTotal, btnRefreshOcc, btnExportOcc });

        var splitOcc = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 260
        };

        _dgvOccupancy = CreateGrid();
        splitOcc.Panel1.Controls.Add(_dgvOccupancy);

        _pnlChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(249, 250, 251), BorderStyle = BorderStyle.FixedSingle };
        _pnlChart.Paint += VeBieuDoLapDay;
        _pnlChart.Resize += (_, _) => _pnlChart.Invalidate();
        splitOcc.Panel2.Controls.Add(_pnlChart);

        tabOccupancy.Controls.Add(splitOcc);
        tabOccupancy.Controls.Add(pnlOccTop);

        // ==================== TAB 2: SV LƯU TRÚ & SẮP HẾT HẠN ====================
        var tabExpiring = new TabPage("2. SV lưu trú & Hợp đồng sắp hết hạn") { BackColor = Color.White, Padding = new Padding(10) };

        var pnlExpTop = new Panel { Dock = DockStyle.Top, Height = 56 };
        pnlExpTop.Controls.Add(new Label { Text = "Sắp hết hạn trong (ngày):", Location = new Point(4, 10), AutoSize = true });
        _numDaysAhead = new NumericUpDown { Location = new Point(172, 7), Width = 70, Minimum = 1, Maximum = 365, Value = 30 };
        _chkShowAllActive = new CheckBox { Text = "Hiển thị tất cả HĐ đang hiệu lực", Location = new Point(256, 9), AutoSize = true };

        var btnFilterExp = CreateButton("Xem báo cáo", new Point(490, 5), 110, Color.FromArgb(30, 58, 138));
        btnFilterExp.Click += (_, _) => TaiBaoCaoSapHetHan();
        var btnExportExp = CreateButton("Xuất CSV", new Point(608, 5), 95, Color.FromArgb(22, 163, 74));
        btnExportExp.Click += (_, _) => XuatCsv(_dgvExpiring, "BaoCao_SinhVien_SapHetHanHD");

        _lblExpiringTotal = new Label
        {
            Location = new Point(4, 34),
            Size = new Size(700, 20),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(180, 83, 9)
        };
        pnlExpTop.Controls.AddRange(new Control[] { _numDaysAhead, _chkShowAllActive, btnFilterExp, btnExportExp, _lblExpiringTotal });

        _dgvExpiring = CreateGrid();
        tabExpiring.Controls.Add(_dgvExpiring);
        tabExpiring.Controls.Add(pnlExpTop);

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
            TyLeLapDay = $"{x.TyLeLapDayPhanTram:0.00}%"
        }).ToList();

        DatTieuDeCot(_dgvOccupancy, new Dictionary<string, string>
        {
            ["MaToaNha"] = "Mã tòa",
            ["TenToaNha"] = "Tên tòa nhà",
            ["TongPhong"] = "Tổng phòng",
            ["PhongConTrong"] = "Còn trống",
            ["PhongDaDay"] = "Đã đầy",
            ["PhongBaoTri"] = "Bảo trì",
            ["TongSucChua"] = "Tổng sức chứa",
            ["SoNguoiDangO"] = "Đang ở",
            ["SoChoTrong"] = "Chỗ trống",
            ["TyLeLapDay"] = "Tỷ lệ lấp đầy"
        });

        var totalBeds = _occupancyData.Sum(x => x.TongSucChua);
        var occupied = _occupancyData.Sum(x => x.SoNguoiDangO);
        var rate = totalBeds == 0 ? 0m : Math.Round((decimal)occupied * 100m / totalBeds, 2);
        _lblOccupancyTotal.Text = $"Toàn KTX: {occupied}/{totalBeds} giường đang sử dụng — Tỷ lệ lấp đầy chung: {rate:0.00}%";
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
                NgayBatDau = c.NgayBatDau.ToString("dd/MM/yyyy"),
                NgayKetThuc = c.NgayKetThuc.ToString("dd/MM/yyyy"),
                SoNgayConLai = daysLeft
            };
        }).ToList();

        DatTieuDeCot(_dgvExpiring, new Dictionary<string, string>
        {
            ["MaHopDong"] = "Mã hợp đồng",
            ["MaSinhVien"] = "Mã SV",
            ["HoTen"] = "Họ và tên",
            ["SoDienThoai"] = "Điện thoại",
            ["MaPhong"] = "Mã phòng",
            ["NgayBatDau"] = "Ngày bắt đầu",
            ["NgayKetThuc"] = "Ngày kết thúc",
            ["SoNgayConLai"] = "Số ngày còn lại"
        });

        _lblExpiringTotal.Text = _chkShowAllActive.Checked
            ? $"Tổng số sinh viên đang lưu trú (HĐ hiệu lực): {contracts.Count}"
            : $"Số hợp đồng sắp hết hạn trong {_numDaysAhead.Value} ngày tới: {contracts.Count}";
    }

    private void VeBieuDoLapDay(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var titleFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var labelFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        g.DrawString("BIỂU ĐỒ TỶ LỆ LẤP ĐẦY (%) THEO TÒA NHÀ", titleFont, Brushes.MidnightBlue, 16, 10);

        if (_occupancyData.Count == 0)
        {
            g.DrawString("Chưa có dữ liệu tòa nhà.", labelFont, Brushes.Gray, 16, 42);
            return;
        }

        int marginLeft = 45, marginBottom = 42, marginTop = 44, marginRight = 24;
        int chartWidth = Math.Max(100, _pnlChart.ClientSize.Width - marginLeft - marginRight);
        int chartHeight = Math.Max(80, _pnlChart.ClientSize.Height - marginTop - marginBottom);

        using var axisPen = new Pen(Color.Gray, 1);
        g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + chartHeight);
        g.DrawLine(axisPen, marginLeft, marginTop + chartHeight, marginLeft + chartWidth, marginTop + chartHeight);

        int slotWidth = chartWidth / _occupancyData.Count;
        int barWidth = Math.Clamp(slotWidth - 28, 24, 72);

        using var barBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
        for (int i = 0; i < _occupancyData.Count; i++)
        {
            var item = _occupancyData[i];
            int barHeight = (int)(chartHeight * (double)Math.Min(100m, item.TyLeLapDayPhanTram) / 100.0);
            int x = marginLeft + i * slotWidth + (slotWidth - barWidth) / 2;
            int y = marginTop + chartHeight - barHeight;

            g.FillRectangle(barBrush, x, y, barWidth, barHeight);
            g.DrawString($"{item.TyLeLapDayPhanTram:0.#}%", labelFont, Brushes.Black, x, Math.Max(marginTop - 16, y - 18));
            g.DrawString(item.MaToaNha, labelFont, Brushes.Black, x, marginTop + chartHeight + 6);
        }
    }

    private static void XuatCsv(DataGridView grid, string defaultFileName)
    {
        if (grid.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV (UTF-8)|*.csv",
            FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        var sb = new StringBuilder();
        var visibleCols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
        sb.AppendLine(string.Join(",", visibleCols.Select(c => $"\"{c.HeaderText.Replace("\"", "\"\"")}\"")));

        foreach (DataGridViewRow row in grid.Rows)
        {
            var values = visibleCols.Select(c =>
            {
                var text = Convert.ToString(row.Cells[c.Index].Value) ?? string.Empty;
                return $"\"{text.Replace("\"", "\"\"")}\"";
            });
            sb.AppendLine(string.Join(",", values));
        }

        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        MessageBox.Show($"Xuất báo cáo thành công:\n{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            ScrollBars = ScrollBars.Both,
            RowHeadersVisible = false
        };
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        return grid;
    }

    private static void DatTieuDeCot(DataGridView grid, Dictionary<string, string> headers)
    {
        foreach (var (colName, text) in headers)
        {
            if (grid.Columns[colName] is DataGridViewColumn col)
                col.HeaderText = text;
        }
    }

    private static Button CreateButton(string text, Point location, int width, Color backColor)
    {
        var btn = new Button
        {
            Text = text,
            Location = location,
            Size = new Size(width, 30),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
