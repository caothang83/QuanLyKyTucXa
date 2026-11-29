using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Master-Detail lập hóa đơn tổng hợp & thu tiền (TV2 - frm023):
/// chọn Hợp đồng hiệu lực trực quan qua IContractQueryService, Việt hóa Enum/Phương thức TT,
/// Validation 2 lớp với ErrorProvider và Empty State.
/// </summary>
public class frm023_nv_hoa_don_thu_tien : Form
{
    private readonly BillingService _billingService;
    private readonly IContractQueryService _contractQueryService;
    private readonly AuthService _authService;

    private HoaDon? _selectedHoaDon;
    private ErrorProvider _errorProvider = null!;

    // Master filter controls
    private CheckBox _chkLocKy = null!;
    private NumericUpDown _numFilterThang = null!;
    private NumericUpDown _numFilterNam = null!;
    private ComboBox _cboFilterTrangThai = null!;
    private TextBox _txtKeyword = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvHoaDon = null!;
    private Label _lblEmptyMaster = null!;

    // Detail Tab 1: Chi tiết & Lập hóa đơn
    private DataGridView _dgvChiTiet = null!;
    private Label _lblEmptyChiTiet = null!;
    private ComboBox _cboHopDong = null!;
    private NumericUpDown _numThangLap = null!;
    private NumericUpDown _numNamLap = null!;
    private NumericUpDown _numTienPhong = null!;
    private NumericUpDown _numTienCoc = null!;
    private CheckBox _chkChinhSach = null!;
    private CheckBox _chkDichVuBatBuoc = null!;
    private TextBox _txtGhiChuHd = null!;
    private Button _btnLapHoaDon = null!;

    // Detail Tab 2: Phiếu thu & Thu tiền
    private DataGridView _dgvPhieuThu = null!;
    private Label _lblEmptyPhieuThu = null!;
    private Label _lblSelectedInvoiceInfo = null!;
    private NumericUpDown _numSoTienThu = null!;
    private ComboBox _cboPhuongThuc = null!;
    private TextBox _txtGhiChuPt = null!;
    private Button _btnThuTien = null!;
    private Button _btnHuyHoaDon = null!;

    public frm023_nv_hoa_don_thu_tien(
        BillingService billingService,
        IContractQueryService contractQueryService,
        AuthService authService)
    {
        _billingService = billingService ?? throw new ArgumentNullException(nameof(billingService));
        _contractQueryService = contractQueryService ?? throw new ArgumentNullException(nameof(contractQueryService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));

        InitializeLayout();
        Load += (_, _) =>
        {
            LoadActiveContracts();
            LoadInvoices();
        };
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Quản lý Hóa đơn & Thu tiền");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Thanh lọc Master FlowLayoutPanel (Top)
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        _chkLocKy = new CheckBox
        {
            Text = "Kỳ:",
            AutoSize = true,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2 + 3, DesignTokens.Space1, DesignTokens.Space2)
        };
        _numFilterThang = new NumericUpDown
        {
            Width = 54,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month,
            Enabled = false,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space1, DesignTokens.Space2)
        };
        _numFilterNam = new NumericUpDown
        {
            Width = 72,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year,
            Enabled = false,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };
        _chkLocKy.CheckedChanged += (_, _) =>
        {
            _numFilterThang.Enabled = _chkLocKy.Checked;
            _numFilterNam.Enabled = _chkLocKy.Checked;
        };

        var lblTrangThai = UiComponentFactory.CreateFilterLabel("Trạng thái:");
        _cboFilterTrangThai = new ComboBox
        {
            Width = 155,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2),
            DisplayMember = nameof(StatusFilterOption.DisplayText)
        };
        _cboFilterTrangThai.DataSource = new List<StatusFilterOption>
        {
            new(null, "Tất cả"),
            new(TrangThaiHoaDon.ChuaThanhToan, DisplayTextFormatter.FormatTrangThaiHoaDon(TrangThaiHoaDon.ChuaThanhToan)),
            new(TrangThaiHoaDon.ThanhToanMotPhan, DisplayTextFormatter.FormatTrangThaiHoaDon(TrangThaiHoaDon.ThanhToanMotPhan)),
            new(TrangThaiHoaDon.DaThanhToan, DisplayTextFormatter.FormatTrangThaiHoaDon(TrangThaiHoaDon.DaThanhToan)),
            new(TrangThaiHoaDon.QuaHan, DisplayTextFormatter.FormatTrangThaiHoaDon(TrangThaiHoaDon.QuaHan)),
            new(TrangThaiHoaDon.DaHuy, DisplayTextFormatter.FormatTrangThaiHoaDon(TrangThaiHoaDon.DaHuy))
        };

        var lblKey = UiComponentFactory.CreateFilterLabel("Từ khóa:");
        _txtKeyword = new TextBox
        {
            Width = 180,
            PlaceholderText = "Mã hóa đơn, ghi chú...",
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var btnSearch = UiComponentFactory.CreateSecondaryButton("Lọc", 76, DesignTokens.ButtonHeightSm);
        btnSearch.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnSearch.Click += (_, _) => LoadInvoices();

        var btnClearFilter = UiComponentFactory.CreateSecondaryButton("Xóa lọc", 86, DesignTokens.ButtonHeightSm);
        btnClearFilter.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnClearFilter.Click += (_, _) =>
        {
            _chkLocKy.Checked = false;
            _cboFilterTrangThai.SelectedIndex = 0;
            _txtKeyword.Clear();
            LoadInvoices();
        };

        filterBar.Controls.AddRange(new Control[]
        {
            _chkLocKy, _numFilterThang, _numFilterNam,
            lblTrangThai, _cboFilterTrangThai, lblKey, _txtKeyword, btnSearch, btnClearFilter
        });

        // 2. Summary Banner
        var summaryBanner = UiComponentFactory.CreateSummaryBanner(out _lblSummary);

        // 3. Khu vực Detail với TabControl (Bottom)
        var tabControl = new TabControl
        {
            Dock = DockStyle.Bottom,
            Height = 315
        };

        var tabChiTiet = new TabPage("Chi tiết hóa đơn & Lập hóa đơn mới") { BackColor = DesignTokens.Surface, Padding = new Padding(DesignTokens.Space2) };
        BuildChiTietAndCreateTab(tabChiTiet);

        var tabPhieuThu = new TabPage("Phiếu thu & Thanh toán") { BackColor = DesignTokens.Surface, Padding = new Padding(DesignTokens.Space2) };
        BuildPhieuThuTab(tabPhieuThu);

        tabControl.TabPages.AddRange(new[] { tabChiTiet, tabPhieuThu });

        // 4. Bảng Master danh sách hóa đơn (12 cột -> DisplayedCells + MinimumWidth)
        _dgvHoaDon = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvHoaDon.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", MinimumWidth = 45 },
            new DataGridViewTextBoxColumn { Name = "MaHoaDon", HeaderText = "Mã hóa đơn", DataPropertyName = "MaHoaDon", MinimumWidth = 135 },
            new DataGridViewTextBoxColumn { Name = "HopDongId", HeaderText = "HĐ ID", DataPropertyName = "HopDongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng", DataPropertyName = "PhongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "SinhVienId", HeaderText = "SV ID", DataPropertyName = "SinhVienId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "Thang", HeaderText = "Tháng", DataPropertyName = "Thang", MinimumWidth = 60 },
            new DataGridViewTextBoxColumn { Name = "Nam", HeaderText = "Năm", DataPropertyName = "Nam", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "TongTien", HeaderText = "Tổng tiền", DataPropertyName = "TongTien", MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { Name = "DaThanhToan", HeaderText = "Đã thu", DataPropertyName = "DaThanhToan", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "ConNo", HeaderText = "Còn nợ", DataPropertyName = "ConNo", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "HanThanhToan", HeaderText = "Hạn TT", DataPropertyName = "HanThanhToan", MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", DataPropertyName = "TrangThai", MinimumWidth = 125 }
        );
        UiComponentFactory.ConfigureMoneyColumn(_dgvHoaDon, "TongTien", "Tổng tiền");
        UiComponentFactory.ConfigureMoneyColumn(_dgvHoaDon, "DaThanhToan", "Đã thu");
        UiComponentFactory.ConfigureMoneyColumn(_dgvHoaDon, "ConNo", "Còn nợ");
        UiComponentFactory.ConfigureDateColumn(_dgvHoaDon, "HanThanhToan", "Hạn TT");
        _dgvHoaDon.CellFormatting += (_, e) =>
        {
            if (_dgvHoaDon.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value is TrangThaiHoaDon st)
            {
                e.Value = DisplayTextFormatter.FormatTrangThaiHoaDon(st);
                e.FormattingApplied = true;
            }
        };
        _dgvHoaDon.SelectionChanged += (_, _) => BindSelectedInvoice();

        var masterCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        masterCard.Dock = DockStyle.Fill;
        masterCard.Controls.Add(_dgvHoaDon);
        _lblEmptyMaster = UiComponentFactory.CreateEmptyStateOverlay(masterCard, "Không có hóa đơn nào phù hợp với bộ lọc.");

        var masterContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2) };
        masterContainer.Controls.Add(masterCard);

        Controls.Add(masterContainer);
        Controls.Add(tabControl);
        Controls.Add(summaryBanner);
        Controls.Add(filterBar);
    }

    private void BuildChiTietAndCreateTab(TabPage tab)
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 480
        };

        // Trái: Bảng chi tiết hóa đơn đang chọn
        _dgvChiTiet = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.Fill);
        _dgvChiTiet.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "LoaiKhoanThu", HeaderText = "Loại khoản", DataPropertyName = "LoaiKhoanThu", FillWeight = 18, MinimumWidth = 85 },
            new DataGridViewTextBoxColumn { Name = "MoTa", HeaderText = "Mô tả", DataPropertyName = "MoTa", FillWeight = 44, MinimumWidth = 140 },
            new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL", DataPropertyName = "SoLuong", FillWeight = 10, MinimumWidth = 50 },
            new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn giá", DataPropertyName = "DonGia", FillWeight = 14, MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "Thành tiền", DataPropertyName = "ThanhTien", FillWeight = 16, MinimumWidth = 100 }
        );
        UiComponentFactory.ConfigureMoneyColumn(_dgvChiTiet, "DonGia", "Đơn giá");
        UiComponentFactory.ConfigureMoneyColumn(_dgvChiTiet, "ThanhTien", "Thành tiền");

        var leftCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        leftCard.Dock = DockStyle.Fill;
        leftCard.Controls.Add(_dgvChiTiet);
        _lblEmptyChiTiet = UiComponentFactory.CreateEmptyStateOverlay(leftCard, "Chọn một hóa đơn phía trên để xem chi tiết khoản thu.");
        split.Panel1.Controls.Add(leftCard);

        // Phải: Form lập hóa đơn mới (chọn Hợp đồng hiệu lực qua ComboBox)
        var createPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(DesignTokens.Space2) };

        var lblHd = new Label { Text = "Hợp đồng (*):", AutoSize = true, Location = new Point(8, 14), ForeColor = DesignTokens.TextSecondary };
        _cboHopDong = new ComboBox
        {
            Location = new Point(106, 10),
            Width = 340,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboHopDong.SelectedIndexChanged += (_, _) =>
        {
            _errorProvider.SetError(_cboHopDong, string.Empty);
            if (_cboHopDong.SelectedItem is ActiveContractLookupItem item)
            {
                _numTienPhong.Value = Math.Clamp(item.GiaThueThang, _numTienPhong.Minimum, _numTienPhong.Maximum);
                _chkChinhSach.Checked = item.DienChinhSach;
            }
        };

        var lblKy = new Label { Text = "Kỳ (Tháng/Năm):", AutoSize = true, Location = new Point(8, 50), ForeColor = DesignTokens.TextSecondary };
        _numThangLap = new NumericUpDown { Location = new Point(116, 46), Width = 54, Minimum = 1, Maximum = 12, Value = DateTime.Today.Month };
        _numNamLap = new NumericUpDown { Location = new Point(176, 46), Width = 72, Minimum = 2000, Maximum = 2100, Value = DateTime.Today.Year };

        var lblNguoiLap = new Label
        {
            Text = $"Người lập: {_authService.CurrentUser?.HoTen ?? "Kế toán"}",
            AutoSize = true,
            Location = new Point(268, 50),
            ForeColor = DesignTokens.TextSecondary
        };

        var lblTienPhong = new Label { Text = "Tiền phòng:", AutoSize = true, Location = new Point(8, 86), ForeColor = DesignTokens.TextSecondary };
        _numTienPhong = new NumericUpDown { Location = new Point(106, 82), Width = 130, Minimum = 0, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true, Value = 1_200_000 };

        var lblTienCoc = new Label { Text = "Tiền cọc:", AutoSize = true, Location = new Point(248, 86), ForeColor = DesignTokens.TextSecondary };
        _numTienCoc = new NumericUpDown { Location = new Point(316, 82), Width = 130, Minimum = 0, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true, Value = 0 };

        _chkChinhSach = new CheckBox { Text = "Áp dụng diện chính sách miễn giảm", AutoSize = true, Location = new Point(106, 118) };
        _chkDichVuBatBuoc = new CheckBox { Text = "Gồm dịch vụ bắt buộc", AutoSize = true, Checked = true, Location = new Point(106, 144) };

        var lblGhiChu = new Label { Text = "Ghi chú:", AutoSize = true, Location = new Point(8, 178), ForeColor = DesignTokens.TextSecondary };
        _txtGhiChuHd = new TextBox { Location = new Point(106, 174), Width = 340, MaxLength = 500 };

        _btnLapHoaDon = UiComponentFactory.CreatePrimaryButton("Lập hóa đơn tổng hợp", 180);
        _btnLapHoaDon.Location = new Point(106, 212);
        _btnLapHoaDon.Click += (_, _) => HandleCreateInvoice();

        createPanel.Controls.AddRange(new Control[]
        {
            lblHd, _cboHopDong, lblKy, _numThangLap, _numNamLap, lblNguoiLap,
            lblTienPhong, _numTienPhong, lblTienCoc, _numTienCoc,
            _chkChinhSach, _chkDichVuBatBuoc, lblGhiChu, _txtGhiChuHd, _btnLapHoaDon
        });

        split.Panel2.Controls.Add(createPanel);
        tab.Controls.Add(split);
    }

    private void BuildPhieuThuTab(TabPage tab)
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 480
        };

        // Trái: Bảng phiếu thu
        _dgvPhieuThu = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.Fill);
        _dgvPhieuThu.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaPhieuThu", HeaderText = "Mã phiếu thu", DataPropertyName = "MaPhieuThu", FillWeight = 28, MinimumWidth = 115 },
            new DataGridViewTextBoxColumn { Name = "NgayThu", HeaderText = "Ngày thu", DataPropertyName = "NgayThu", FillWeight = 18, MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "SoTienThu", HeaderText = "Số tiền thu", DataPropertyName = "SoTienThu", FillWeight = 18, MinimumWidth = 100 },
            new DataGridViewTextBoxColumn { Name = "PhuongThucThanhToan", HeaderText = "Phương thức", DataPropertyName = "PhuongThucThanhToan", FillWeight = 16, MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", DataPropertyName = "GhiChu", FillWeight = 22, MinimumWidth = 110 }
        );
        UiComponentFactory.ConfigureMoneyColumn(_dgvPhieuThu, "SoTienThu", "Số tiền thu");
        UiComponentFactory.ConfigureDateColumn(_dgvPhieuThu, "NgayThu", "Ngày thu");
        _dgvPhieuThu.CellFormatting += (_, e) =>
        {
            if (_dgvPhieuThu.Columns[e.ColumnIndex].Name == "PhuongThucThanhToan" && e.Value is string raw)
            {
                e.Value = DisplayTextFormatter.FormatPhuongThucThanhToan(raw);
                e.FormattingApplied = true;
            }
        };

        var leftCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        leftCard.Dock = DockStyle.Fill;
        leftCard.Controls.Add(_dgvPhieuThu);
        _lblEmptyPhieuThu = UiComponentFactory.CreateEmptyStateOverlay(leftCard, "Hóa đơn này chưa có phiếu thu nào.");
        split.Panel1.Controls.Add(leftCard);

        // Phải: Form thu tiền & hủy hóa đơn
        var payPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(DesignTokens.Space3) };

        _lblSelectedInvoiceInfo = new Label
        {
            Text = "Chưa chọn hóa đơn nào.",
            AutoSize = true,
            Location = new Point(10, 12),
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextHeading
        };

        var lblSoTien = new Label { Text = "Số tiền thu (VNĐ):", AutoSize = true, Location = new Point(10, 50), ForeColor = DesignTokens.TextSecondary };
        _numSoTienThu = new NumericUpDown
        {
            Location = new Point(140, 46),
            Width = 175,
            Minimum = 0,
            Maximum = 500_000_000,
            Increment = 50_000,
            ThousandsSeparator = true
        };
        _numSoTienThu.ValueChanged += (_, _) => _errorProvider.SetError(_numSoTienThu, string.Empty);

        var lblPt = new Label { Text = "Phương thức:", AutoSize = true, Location = new Point(10, 88), ForeColor = DesignTokens.TextSecondary };
        _cboPhuongThuc = new ComboBox
        {
            Location = new Point(140, 84),
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(PaymentMethodOption.DisplayText)
        };
        _cboPhuongThuc.DataSource = new List<PaymentMethodOption>
        {
            new("TienMat", "Tiền mặt"),
            new("ChuyenKhoan", "Chuyển khoản")
        };

        var lblGhiChu = new Label { Text = "Ghi chú:", AutoSize = true, Location = new Point(10, 126), ForeColor = DesignTokens.TextSecondary };
        _txtGhiChuPt = new TextBox { Location = new Point(140, 122), Width = 260, MaxLength = 500 };

        _btnThuTien = UiComponentFactory.CreatePrimaryButton("Lập phiếu thu", 136);
        _btnThuTien.Location = new Point(140, 168);
        _btnThuTien.Enabled = false;
        _btnThuTien.Click += (_, _) => HandleRecordPayment();

        _btnHuyHoaDon = UiComponentFactory.CreateDangerOutlineButton("Hủy hóa đơn", 118);
        _btnHuyHoaDon.Location = new Point(286, 168);
        _btnHuyHoaDon.Enabled = false;
        _btnHuyHoaDon.Click += (_, _) => HandleCancelInvoice();

        payPanel.Controls.AddRange(new Control[]
        {
            _lblSelectedInvoiceInfo,
            lblSoTien, _numSoTienThu,
            lblPt, _cboPhuongThuc,
            lblGhiChu, _txtGhiChuPt,
            _btnThuTien, _btnHuyHoaDon
        });

        split.Panel2.Controls.Add(payPanel);
        tab.Controls.Add(split);
    }

    private void LoadActiveContracts()
    {
        try
        {
            var contracts = _contractQueryService.GetActiveContractLookups();
            _cboHopDong.DataSource = contracts.ToList();
            _cboHopDong.DisplayMember = nameof(ActiveContractLookupItem.DisplayText);
            _cboHopDong.ValueMember = nameof(ActiveContractLookupItem.HopDongId);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void LoadInvoices()
    {
        try
        {
            int? thang = _chkLocKy.Checked ? (int)_numFilterThang.Value : null;
            int? nam = _chkLocKy.Checked ? (int)_numFilterNam.Value : null;
            var trangThai = (_cboFilterTrangThai.SelectedItem as StatusFilterOption)?.Status;

            var list = _billingService.SearchInvoices(thang, nam, trangThai, _txtKeyword.Text);
            _dgvHoaDon.DataSource = list.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvHoaDon, _lblEmptyMaster);

            var tongTien = list.Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy).Sum(h => h.TongTien);
            var tongNo = list.Where(h => h.TrangThai != TrangThaiHoaDon.DaHuy).Sum(h => h.ConNo);
            _lblSummary.Text = $"Tổng số hóa đơn: {list.Count} | Tổng phát sinh: {tongTien:#,##0} VNĐ | Tổng còn nợ: {tongNo:#,##0} VNĐ";
            BindSelectedInvoice();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void BindSelectedInvoice()
    {
        _errorProvider.Clear();
        _selectedHoaDon = _dgvHoaDon.CurrentRow?.DataBoundItem as HoaDon;

        if (_selectedHoaDon is null)
        {
            _dgvChiTiet.DataSource = null;
            _dgvPhieuThu.DataSource = null;
            UiComponentFactory.ToggleEmptyState(_dgvChiTiet, _lblEmptyChiTiet);
            UiComponentFactory.ToggleEmptyState(_dgvPhieuThu, _lblEmptyPhieuThu);
            _lblSelectedInvoiceInfo.Text = "Chưa chọn hóa đơn nào.";
            _numSoTienThu.Value = 0;
            _btnThuTien.Enabled = false;
            _btnHuyHoaDon.Enabled = false;
            return;
        }

        _dgvChiTiet.DataSource = _selectedHoaDon.ChiTiets.ToList();
        _dgvPhieuThu.DataSource = _selectedHoaDon.PhieuThus.ToList();
        UiComponentFactory.ToggleEmptyState(_dgvChiTiet, _lblEmptyChiTiet);
        UiComponentFactory.ToggleEmptyState(_dgvPhieuThu, _lblEmptyPhieuThu);

        _lblSelectedInvoiceInfo.Text = $"HĐ: {_selectedHoaDon.MaHoaDon} | Tổng: {_selectedHoaDon.TongTien:#,##0} | Còn nợ: {_selectedHoaDon.ConNo:#,##0} VNĐ";
        _numSoTienThu.Value = Math.Clamp(_selectedHoaDon.ConNo, _numSoTienThu.Minimum, _numSoTienThu.Maximum);

        var canPay = _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaHuy
                  && _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaThanhToan
                  && _selectedHoaDon.ConNo > 0;
        _btnThuTien.Enabled = canPay;
        _btnHuyHoaDon.Enabled = _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaHuy && _selectedHoaDon.DaThanhToan == 0;
    }

    private void HandleCreateInvoice()
    {
        _errorProvider.Clear();
        if (_cboHopDong.SelectedItem is not ActiveContractLookupItem contract)
        {
            _errorProvider.SetError(_cboHopDong, "Vui lòng chọn hợp đồng hiệu lực để lập hóa đơn.");
            return;
        }

        try
        {
            var dto = new InvoiceCreateDto
            {
                HopDongId = contract.HopDongId,
                PhongId = contract.PhongId,
                SinhVienId = contract.SinhVienId,
                Thang = (int)_numThangLap.Value,
                Nam = (int)_numNamLap.Value,
                NguoiLapId = _authService.CurrentUser?.Id ?? 1,
                TienPhong = _numTienPhong.Value,
                TienCoc = _numTienCoc.Value,
                ApDungChinhSach = _chkChinhSach.Checked,
                BaoGomDichVuBatBuoc = _chkDichVuBatBuoc.Checked,
                GhiChu = _txtGhiChuHd.Text
            };

            var created = _billingService.CreateInvoice(dto);
            MessageBox.Show(
                $"Lập hóa đơn '{created.MaHoaDon}' thành công.\nTổng tiền: {created.TongTien:#,##0} VNĐ",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _txtGhiChuHd.Clear();
            LoadInvoices();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleRecordPayment()
    {
        if (_selectedHoaDon is null)
            return;

        _errorProvider.Clear();
        if (_numSoTienThu.Value <= 0)
        {
            _errorProvider.SetError(_numSoTienThu, "Số tiền thu phải lớn hơn 0.");
            return;
        }

        try
        {
            var phuongThuc = (_cboPhuongThuc.SelectedItem as PaymentMethodOption)?.Code ?? "TienMat";
            var pt = _billingService.RecordPayment(
                _selectedHoaDon.Id,
                _numSoTienThu.Value,
                phuongThuc,
                _authService.CurrentUser?.Id ?? 1,
                _txtGhiChuPt.Text);

            MessageBox.Show(
                $"Lập phiếu thu '{pt.MaPhieuThu}' thành công ({pt.SoTienThu:#,##0} VNĐ).",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _txtGhiChuPt.Clear();
            LoadInvoices();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleCancelInvoice()
    {
        if (_selectedHoaDon is null)
            return;

        var confirm = MessageBox.Show(
            $"Xác nhận hủy hóa đơn '{_selectedHoaDon.MaHoaDon}'?",
            "Xác nhận hủy",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _billingService.CancelInvoice(_selectedHoaDon.Id, _txtGhiChuPt.Text);
            MessageBox.Show("Đã hủy hóa đơn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadInvoices();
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

    private sealed record StatusFilterOption(TrangThaiHoaDon? Status, string DisplayText);
    private sealed record PaymentMethodOption(string Code, string DisplayText);
}
