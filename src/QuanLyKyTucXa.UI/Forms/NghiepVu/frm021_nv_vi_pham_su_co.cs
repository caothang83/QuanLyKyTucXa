using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Nghiệp vụ Master-Detail: Hợp đồng/Sinh viên lưu trú -> Danh sách Vi phạm & Sự cố.
/// Ghi nhận vi phạm có mức phạt sẽ tự động phát ViolationRecordedEvent sang phân hệ TV2.
/// </summary>
public class frm021_nv_vi_pham_su_co : Form
{
    private readonly ViolationService _violationService;
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;
    private readonly RoomManagementService _roomService;

    private Dictionary<int, SinhVien> _studentMap = new();
    private Dictionary<int, Phong> _roomMap = new();
    private int? _selectedContractId;

    private ErrorProvider _errorProvider = null!;
    private TextBox _txtSearch = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvContracts = null!;
    private Label _lblEmptyContracts = null!;
    private DataGridView _dgvViolations = null!;
    private Label _lblEmptyViolations = null!;

    private ComboBox _cboLoaiViPham = null!;
    private DateTimePicker _dtpNgayViPham = null!;
    private NumericUpDown _numMucPhat = null!;
    private TextBox _txtMoTa = null!;
    private Button _btnRecord = null!;

    public frm021_nv_vi_pham_su_co(
        ViolationService violationService,
        ContractService contractService,
        StudentService studentService,
        RoomManagementService roomService)
    {
        _violationService = violationService ?? throw new ArgumentNullException(nameof(violationService));
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Quản lý Vi phạm kỷ luật & Sự cố");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Top Filter Bar (FlowLayoutPanel)
        var pnlFilter = UiComponentFactory.CreateFilterFlowBar();
        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Tìm hợp đồng / sinh viên:"));
        _txtSearch = new TextBox
        {
            Width = 250,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2),
            PlaceholderText = "Mã HĐ, mã SV, họ tên..."
        };
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachHopDong();
            }
        };
        pnlFilter.Controls.Add(_txtSearch);

        var btnFilter = UiComponentFactory.CreatePrimaryButton("Lọc", width: 76, height: DesignTokens.ButtonHeightSm);
        btnFilter.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnFilter.Click += (_, _) => TaiDanhSachHopDong();
        pnlFilter.Controls.Add(btnFilter);

        var btnClear = UiComponentFactory.CreateSecondaryButton("Xóa lọc", width: 84, height: DesignTokens.ButtonHeightSm);
        btnClear.Margin = new Padding(0, DesignTokens.Space2 - 2, 0, DesignTokens.Space2);
        btnClear.Click += (_, _) =>
        {
            _txtSearch.Clear();
            TaiDanhSachHopDong();
        };
        pnlFilter.Controls.Add(btnClear);

        // 2. Right Panel: Ghi nhận vi phạm mới
        var pnlRightWrapper = new Panel
        {
            Dock = DockStyle.Right,
            Width = 368,
            Padding = new Padding(DesignTokens.Space3, DesignTokens.Space3, 0, 0)
        };

        var pnlRight = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.AutoScroll = true;

        pnlRight.Controls.Add(new Label
        {
            Text = "Ghi nhận vi phạm / sự cố",
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(16, 14),
            AutoSize = true
        });

        int y = 48;
        pnlRight.Controls.Add(new Label { Text = "Loại vi phạm (*)", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _cboLoaiViPham = new ComboBox
        {
            Location = new Point(16, y + 22),
            Width = 310,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboLoaiViPham.Items.AddRange(new object[]
        {
            "Vi phạm giờ giấc nội quy",
            "Làm hư hỏng cơ sở vật chất",
            "Mất trật tự / An ninh KTX",
            "Vệ sinh phòng ở không đạt",
            "Sự cố / Vi phạm khác"
        });
        _cboLoaiViPham.SelectedIndex = 0;
        pnlRight.Controls.Add(_cboLoaiViPham);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Ngày vi phạm", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _dtpNgayViPham = new DateTimePicker
        {
            Location = new Point(16, y + 22),
            Width = 310,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today
        };
        pnlRight.Controls.Add(_dtpNgayViPham);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Mức phạt / Bồi thường (VNĐ)", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _numMucPhat = new NumericUpDown
        {
            Location = new Point(16, y + 22),
            Width = 310,
            Maximum = 50_000_000,
            Increment = 50_000,
            ThousandsSeparator = true,
            Value = 100_000
        };
        pnlRight.Controls.Add(_numMucPhat);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Mô tả chi tiết (*)", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _txtMoTa = new TextBox
        {
            Location = new Point(16, y + 22),
            Size = new Size(310, 110),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            PlaceholderText = "Ghi rõ thời gian, địa điểm, mức độ vi phạm..."
        };
        _txtMoTa.TextChanged += (_, _) => _errorProvider.SetError(_txtMoTa, string.Empty);
        pnlRight.Controls.Add(_txtMoTa);
        y += 146;

        _btnRecord = UiComponentFactory.CreatePrimaryButton("Ghi nhận vi phạm", width: 310, height: 36);
        _btnRecord.Location = new Point(16, y);
        _btnRecord.Click += (_, _) => GhiNhanViPham();
        pnlRight.Controls.Add(_btnRecord);

        pnlRightWrapper.Controls.Add(pnlRight);

        // 3. Left Master-Detail Split + Summary Banner
        var pnlLeftWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };

        var pnlSummary = UiComponentFactory.CreateSummaryBanner(
            out _lblSummary,
            DesignTokens.Warning,
            DesignTokens.WarningSoft,
            DesignTokens.WarningText);
        _lblSummary.Text = "Tổng lượt vi phạm của hợp đồng: 0   •   Tổng mức phạt: 0 đ";

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 290,
            SplitterWidth = 8,
            BackColor = DesignTokens.Canvas
        };

        var pnlMaster = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlMaster.Dock = DockStyle.Fill;
        var lblMaster = UiComponentFactory.CreateSectionHeader("Hợp đồng đang lưu trú");
        var pnlMasterGridHost = new Panel { Dock = DockStyle.Fill };
        _dgvContracts = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvContracts.SelectionChanged += (_, _) => ChonHopDong();
        pnlMasterGridHost.Controls.Add(_dgvContracts);
        _lblEmptyContracts = UiComponentFactory.CreateEmptyStateOverlay(pnlMasterGridHost, "Không có hợp đồng đang lưu trú nào phù hợp.");
        pnlMaster.Controls.Add(pnlMasterGridHost);
        pnlMaster.Controls.Add(lblMaster);
        split.Panel1.Controls.Add(pnlMaster);

        var pnlDetail = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlDetail.Dock = DockStyle.Fill;
        var lblDetail = UiComponentFactory.CreateSectionHeader("Lịch sử vi phạm & sự cố");
        var pnlDetailGridHost = new Panel { Dock = DockStyle.Fill };
        _dgvViolations = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        pnlDetailGridHost.Controls.Add(_dgvViolations);
        _lblEmptyViolations = UiComponentFactory.CreateEmptyStateOverlay(pnlDetailGridHost, "Hợp đồng đang chọn chưa có lịch sử vi phạm.");
        pnlDetail.Controls.Add(pnlDetailGridHost);
        pnlDetail.Controls.Add(lblDetail);
        split.Panel2.Controls.Add(pnlDetail);

        var spacer = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        pnlLeftWrapper.Controls.Add(split);
        pnlLeftWrapper.Controls.Add(spacer);
        pnlLeftWrapper.Controls.Add(pnlSummary);

        Controls.Add(pnlLeftWrapper);
        Controls.Add(pnlRightWrapper);
        Controls.Add(pnlFilter);
    }

    private void NapDuLieuBanDau()
    {
        _studentMap = _studentService.GetAllStudents().ToDictionary(s => s.Id);
        _roomMap = _roomService.SearchRooms(null, null, null).ToDictionary(r => r.Id);
        TaiDanhSachHopDong();
    }

    private void TaiDanhSachHopDong()
    {
        var contracts = _contractService.GetContractsByStatus(TrangThaiHopDong.HieuLuc);
        var kw = _txtSearch.Text.Trim();

        if (!string.IsNullOrWhiteSpace(kw))
        {
            contracts = contracts.Where(c =>
                c.MaHopDong.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (_studentMap.TryGetValue(c.SinhVienId, out var sv) &&
                 (sv.MaSinhVien.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                  sv.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase)))).ToList();
        }

        _dgvContracts.DataSource = contracts.Select(c => new
        {
            c.Id,
            c.MaHopDong,
            SinhVien = _studentMap.TryGetValue(c.SinhVienId, out var sv) ? $"{sv.MaSinhVien} - {sv.HoTen}" : $"SV#{c.SinhVienId}",
            Phong = _roomMap.TryGetValue(c.PhongId, out var p) ? p.MaPhong : $"P#{c.PhongId}",
            c.NgayKetThuc
        }).ToList();

        UiComponentFactory.ConfigureNumberColumn(_dgvContracts, "Id", "ID", "0");
        UiComponentFactory.ConfigureDateColumn(_dgvContracts, "NgayKetThuc", "Ngày hết hạn");
        UiComponentFactory.SetHeaderTexts(_dgvContracts, new Dictionary<string, string>
        {
            ["MaHopDong"] = "Mã hợp đồng",
            ["SinhVien"] = "Sinh viên",
            ["Phong"] = "Phòng"
        });

        UiComponentFactory.ToggleEmptyState(_dgvContracts, _lblEmptyContracts);

        if (_dgvContracts.Rows.Count == 0)
        {
            _selectedContractId = null;
            _btnRecord.Enabled = false;
            _dgvViolations.DataSource = null;
            _lblSummary.Text = "Tổng lượt vi phạm của hợp đồng: 0   •   Tổng mức phạt: 0 đ";
            UiComponentFactory.ToggleEmptyState(_dgvViolations, _lblEmptyViolations, "Chưa chọn hợp đồng nào.");
        }
    }

    private void ChonHopDong()
    {
        if (_dgvContracts.CurrentRow is null)
        {
            _btnRecord.Enabled = false;
            return;
        }

        _selectedContractId = Convert.ToInt32(_dgvContracts.CurrentRow.Cells["Id"].Value);
        _btnRecord.Enabled = true;
        TaiDanhSachViPham();
    }

    private void TaiDanhSachViPham()
    {
        if (!_selectedContractId.HasValue)
            return;

        var violations = _violationService.GetByContract(_selectedContractId.Value);
        _dgvViolations.DataSource = violations.Select(v => new
        {
            v.Id,
            v.LoaiViPham,
            v.NgayViPham,
            v.MucPhat,
            ChuyenHoaDon = v.DaChuyenHoaDon ? "Đã chuyển" : "Chưa chuyển",
            v.MoTa
        }).ToList();

        UiComponentFactory.ConfigureNumberColumn(_dgvViolations, "Id", "ID", "0");
        UiComponentFactory.ConfigureDateColumn(_dgvViolations, "NgayViPham", "Ngày vi phạm");
        UiComponentFactory.ConfigureMoneyColumn(_dgvViolations, "MucPhat", "Mức phạt (VNĐ)");
        UiComponentFactory.SetHeaderTexts(_dgvViolations, new Dictionary<string, string>
        {
            ["LoaiViPham"] = "Loại vi phạm",
            ["ChuyenHoaDon"] = "Chuyển hóa đơn",
            ["MoTa"] = "Mô tả"
        });

        var totalFine = violations.Sum(v => v.MucPhat);
        _lblSummary.Text = $"Tổng lượt vi phạm của hợp đồng: {violations.Count}   •   Tổng mức phạt: {totalFine:#,##0} đ";
        UiComponentFactory.ToggleEmptyState(_dgvViolations, _lblEmptyViolations, "Hợp đồng đang chọn chưa có lịch sử vi phạm.");
    }

    private void GhiNhanViPham()
    {
        if (!_selectedContractId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn hợp đồng sinh viên cần ghi nhận vi phạm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _errorProvider.Clear();
        if (string.IsNullOrWhiteSpace(_txtMoTa.Text))
        {
            _errorProvider.SetError(_txtMoTa, "Vui lòng nhập mô tả chi tiết vi phạm/sự cố.");
            _txtMoTa.Focus();
            return;
        }

        try
        {
            _violationService.RecordViolation(
                _selectedContractId.Value,
                _cboLoaiViPham.SelectedItem?.ToString() ?? "Vi phạm khác",
                _txtMoTa.Text,
                _dtpNgayViPham.Value.Date,
                _numMucPhat.Value);

            _txtMoTa.Clear();
            MessageBox.Show(
                _numMucPhat.Value > 0
                    ? "Ghi nhận vi phạm thành công và đã tự động chuyển khoản phạt sang hệ thống Hóa đơn."
                    : "Ghi nhận vi phạm thành công.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            TaiDanhSachViPham();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
