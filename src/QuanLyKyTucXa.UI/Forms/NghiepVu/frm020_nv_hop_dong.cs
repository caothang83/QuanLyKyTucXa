using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Nghiệp vụ Master-Detail: Quản lý Hợp đồng lưu trú -> Lịch sử chuyển phòng.
/// Hỗ trợ Lập hợp đồng, Gia hạn, Chuyển phòng, Thanh lý với Validation 2 lớp.
/// </summary>
public class frm020_nv_hop_dong : Form
{
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;
    private readonly RoomManagementService _roomService;

    private Dictionary<int, SinhVien> _studentMap = new();
    private Dictionary<int, Phong> _roomMap = new();
    private int? _selectedContractId;

    private ErrorProvider _errorProvider = null!;

    // Filter & Summary
    private TextBox _txtKeyword = null!;
    private ComboBox _cboStatusFilter = null!;
    private Label _lblSummary = null!;

    // Master-Detail Grids
    private DataGridView _dgvContracts = null!;
    private Label _lblEmptyContracts = null!;
    private DataGridView _dgvTransferHistory = null!;
    private Label _lblEmptyHistory = null!;

    // Action Panel Controls
    private TextBox _txtMaHopDong = null!;
    private ComboBox _cboSinhVien = null!;
    private ComboBox _cboPhong = null!;
    private DateTimePicker _dtpBatDau = null!;
    private DateTimePicker _dtpKetThuc = null!;
    private NumericUpDown _numTienCoc = null!;
    private TextBox _txtGhiChu = null!;
    private ComboBox _cboPhongChuyen = null!;
    private DateTimePicker _dtpGiaHan = null!;
    private TextBox _txtLyDo = null!;

    private Button _btnExtend = null!;
    private Button _btnTransfer = null!;
    private Button _btnTerminate = null!;

    private sealed record StatusFilterItem(TrangThaiHopDong? Value, string Label)
    {
        public override string ToString() => Label;
    }

    public frm020_nv_hop_dong(
        ContractService contractService,
        StudentService studentService,
        RoomManagementService roomService)
    {
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Quản lý Hợp đồng lưu trú");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Top Filter Bar (FlowLayoutPanel)
        var pnlFilter = UiComponentFactory.CreateFilterFlowBar();

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Từ khóa:"));
        _txtKeyword = new TextBox
        {
            Width = 210,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2),
            PlaceholderText = "Mã HĐ, mã SV, họ tên..."
        };
        _txtKeyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachHopDong();
            }
        };
        pnlFilter.Controls.Add(_txtKeyword);

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Trạng thái:"));
        _cboStatusFilter = new ComboBox
        {
            Width = 165,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2)
        };
        _cboStatusFilter.Items.AddRange(new object[]
        {
            new StatusFilterItem(null, "Tất cả trạng thái"),
            new StatusFilterItem(TrangThaiHopDong.HieuLuc, DisplayTextFormatter.FormatTrangThaiHopDong(TrangThaiHopDong.HieuLuc)),
            new StatusFilterItem(TrangThaiHopDong.HetHan, DisplayTextFormatter.FormatTrangThaiHopDong(TrangThaiHopDong.HetHan)),
            new StatusFilterItem(TrangThaiHopDong.DaThanhLy, DisplayTextFormatter.FormatTrangThaiHopDong(TrangThaiHopDong.DaThanhLy)),
            new StatusFilterItem(TrangThaiHopDong.DaHuy, DisplayTextFormatter.FormatTrangThaiHopDong(TrangThaiHopDong.DaHuy))
        });
        _cboStatusFilter.SelectedIndex = 0;
        pnlFilter.Controls.Add(_cboStatusFilter);

        var btnFilter = UiComponentFactory.CreatePrimaryButton("Lọc", width: 76, height: DesignTokens.ButtonHeightSm);
        btnFilter.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnFilter.Click += (_, _) => TaiDanhSachHopDong();
        pnlFilter.Controls.Add(btnFilter);

        var btnClear = UiComponentFactory.CreateSecondaryButton("Xóa lọc", width: 84, height: DesignTokens.ButtonHeightSm);
        btnClear.Margin = new Padding(0, DesignTokens.Space2 - 2, 0, DesignTokens.Space2);
        btnClear.Click += (_, _) =>
        {
            _txtKeyword.Clear();
            _cboStatusFilter.SelectedIndex = 0;
            TaiDanhSachHopDong();
        };
        pnlFilter.Controls.Add(btnClear);

        // 2. Right Action Panel (Card)
        var pnlRightWrapper = new Panel
        {
            Dock = DockStyle.Right,
            Width = 376,
            Padding = new Padding(DesignTokens.Space3, DesignTokens.Space3, 0, 0)
        };

        var pnlRight = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.AutoScroll = true;

        pnlRight.Controls.Add(new Label
        {
            Text = "Lập hợp đồng mới",
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(16, 12),
            AutoSize = true
        });

        int y = 42;
        _txtMaHopDong = AddTextBox(pnlRight, "Mã hợp đồng (*)", ref y, "Ví dụ: HD2026-001");
        _cboSinhVien = AddComboBox(pnlRight, "Sinh viên (*)", ref y);
        _cboPhong = AddComboBox(pnlRight, "Phòng còn trống (*)", ref y);

        pnlRight.Controls.Add(new Label { Text = "Ngày bắt đầu", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _dtpBatDau = new DateTimePicker
        {
            Location = new Point(16, y + 20),
            Width = 152,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today
        };
        pnlRight.Controls.Add(_dtpBatDau);

        pnlRight.Controls.Add(new Label { Text = "Ngày kết thúc", Font = DesignTokens.FontBodyBold, Location = new Point(178, y), AutoSize = true });
        _dtpKetThuc = new DateTimePicker
        {
            Location = new Point(178, y + 20),
            Width = 152,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today.AddMonths(6)
        };
        _dtpKetThuc.ValueChanged += (_, _) => _errorProvider.SetError(_dtpKetThuc, string.Empty);
        pnlRight.Controls.Add(_dtpKetThuc);
        y += 52;

        pnlRight.Controls.Add(new Label { Text = "Tiền cọc (VNĐ)", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _numTienCoc = new NumericUpDown
        {
            Location = new Point(16, y + 20),
            Width = 314,
            Maximum = 50_000_000,
            Increment = 100_000,
            ThousandsSeparator = true,
            Value = 500_000
        };
        pnlRight.Controls.Add(_numTienCoc);
        y += 52;

        _txtGhiChu = AddTextBox(pnlRight, "Ghi chú", ref y, "Ghi chú hợp đồng (nếu có)");

        // 1 Primary Action duy nhất cho panel lập hợp đồng
        var btnCreate = UiComponentFactory.CreatePrimaryButton("Lập hợp đồng mới", width: 314);
        btnCreate.Location = new Point(16, y);
        btnCreate.Click += (_, _) => LapHopDong();
        pnlRight.Controls.Add(btnCreate);
        y += 50;

        pnlRight.Controls.Add(new Panel
        {
            Location = new Point(16, y),
            Size = new Size(314, 1),
            BackColor = DesignTokens.BorderSubtle
        });
        y += 14;

        // Section: Thao tác trên HĐ đang chọn
        pnlRight.Controls.Add(new Label
        {
            Text = "Xử lý hợp đồng đang chọn",
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(16, y),
            AutoSize = true
        });
        y += 30;

        pnlRight.Controls.Add(new Label { Text = "Ngày kết thúc gia hạn", Font = DesignTokens.FontBodyBold, Location = new Point(16, y), AutoSize = true });
        _dtpGiaHan = new DateTimePicker
        {
            Location = new Point(16, y + 22),
            Width = 188,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today.AddMonths(12)
        };
        _btnExtend = UiComponentFactory.CreateSecondaryButton("Gia hạn", width: 118, height: DesignTokens.ButtonHeightSm);
        _btnExtend.Location = new Point(212, y + 19);
        _btnExtend.Enabled = false;
        _btnExtend.Click += (_, _) => GiaHanHopDong();
        pnlRight.Controls.AddRange(new Control[] { _dtpGiaHan, _btnExtend });
        y += 58;

        _cboPhongChuyen = AddComboBox(pnlRight, "Phòng mới (khi chuyển phòng)", ref y);
        _txtLyDo = AddTextBox(pnlRight, "Lý do chuyển phòng / thanh lý", ref y, "Nhập lý do cụ thể");

        _btnTransfer = UiComponentFactory.CreateSecondaryButton("Chuyển phòng", width: 152);
        _btnTransfer.Location = new Point(16, y);
        _btnTransfer.Enabled = false;
        _btnTransfer.Click += (_, _) => ChuyenPhong();

        _btnTerminate = UiComponentFactory.CreateDangerOutlineButton("Thanh lý HĐ", width: 152);
        _btnTerminate.Location = new Point(178, y);
        _btnTerminate.Enabled = false;
        _btnTerminate.Click += (_, _) => ThanhLyHopDong();
        pnlRight.Controls.AddRange(new Control[] { _btnTransfer, _btnTerminate });

        pnlRightWrapper.Controls.Add(pnlRight);

        // 3. Left Master-Detail Area + Summary Banner
        var pnlLeftWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };

        var pnlSummary = UiComponentFactory.CreateSummaryBanner(
            out _lblSummary,
            DesignTokens.Success,
            DesignTokens.SuccessSoft,
            DesignTokens.SuccessText);
        _lblSummary.Text = "Tổng hợp đồng: 0   •   Đang hiệu lực: 0   •   Tổng tiền cọc: 0 đ";

        var splitLeft = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 330,
            SplitterWidth = 8,
            BackColor = DesignTokens.Canvas
        };

        var pnlMaster = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlMaster.Dock = DockStyle.Fill;
        var lblMaster = UiComponentFactory.CreateSectionHeader("Danh sách hợp đồng lưu trú");
        var pnlMasterGridHost = new Panel { Dock = DockStyle.Fill };
        _dgvContracts = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvContracts.SelectionChanged += (_, _) => ChonHopDong();
        pnlMasterGridHost.Controls.Add(_dgvContracts);
        _lblEmptyContracts = UiComponentFactory.CreateEmptyStateOverlay(pnlMasterGridHost, "Không có hợp đồng nào phù hợp điều kiện lọc.");
        pnlMaster.Controls.Add(pnlMasterGridHost);
        pnlMaster.Controls.Add(lblMaster);
        splitLeft.Panel1.Controls.Add(pnlMaster);

        var pnlDetail = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlDetail.Dock = DockStyle.Fill;
        var lblDetail = UiComponentFactory.CreateSectionHeader("Lịch sử chuyển phòng");
        var pnlDetailGridHost = new Panel { Dock = DockStyle.Fill };
        _dgvTransferHistory = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        pnlDetailGridHost.Controls.Add(_dgvTransferHistory);
        _lblEmptyHistory = UiComponentFactory.CreateEmptyStateOverlay(pnlDetailGridHost, "Hợp đồng đang chọn chưa có lịch sử chuyển phòng.");
        pnlDetail.Controls.Add(pnlDetailGridHost);
        pnlDetail.Controls.Add(lblDetail);
        splitLeft.Panel2.Controls.Add(pnlDetail);

        var spacer = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        pnlLeftWrapper.Controls.Add(splitLeft);
        pnlLeftWrapper.Controls.Add(spacer);
        pnlLeftWrapper.Controls.Add(pnlSummary);

        Controls.Add(pnlLeftWrapper);
        Controls.Add(pnlRightWrapper);
        Controls.Add(pnlFilter);
    }

    private void NapDuLieuBanDau()
    {
        NapDanhMucPhuTro();
        TaiDanhSachHopDong();
    }

    private void NapDanhMucPhuTro()
    {
        var students = _studentService.GetAllStudents();
        _studentMap = students.ToDictionary(s => s.Id);
        _cboSinhVien.DataSource = students.Select(s => new
        {
            s.Id,
            Display = $"{s.MaSinhVien} — {s.HoTen} ({DisplayTextFormatter.FormatGioiTinhQuyDinh(s.GioiTinh)})"
        }).ToList();
        _cboSinhVien.DisplayMember = "Display";
        _cboSinhVien.ValueMember = "Id";

        var rooms = _roomService.SearchRooms(null, null, null);
        _roomMap = rooms.ToDictionary(r => r.Id);
        var availableRooms = rooms.Where(r => r.ConChoTrong)
            .Select(r => new
            {
                r.Id,
                Display = $"{r.MaPhong} (Trống {r.SoChoTrong}/{r.SucChua} — {r.GiaThueThang:#,##0} đ)"
            })
            .ToList();

        _cboPhong.DataSource = availableRooms.ToList();
        _cboPhong.DisplayMember = "Display";
        _cboPhong.ValueMember = "Id";

        _cboPhongChuyen.DataSource = availableRooms.ToList();
        _cboPhongChuyen.DisplayMember = "Display";
        _cboPhongChuyen.ValueMember = "Id";
    }

    private void TaiDanhSachHopDong()
    {
        var selectedStatus = _cboStatusFilter.SelectedItem is StatusFilterItem item ? item.Value : null;
        var contracts = selectedStatus.HasValue
            ? _contractService.GetContractsByStatus(selectedStatus.Value)
            : _contractService.GetAllContracts();

        var kw = _txtKeyword.Text.Trim();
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
            c.NgayBatDau,
            c.NgayKetThuc,
            c.TienCoc,
            c.GiaThueThang,
            TrangThai = DisplayTextFormatter.FormatTrangThaiHopDong(c.TrangThai),
            c.GhiChu
        }).ToList();

        UiComponentFactory.ConfigureNumberColumn(_dgvContracts, "Id", "ID", "0");
        UiComponentFactory.ConfigureDateColumn(_dgvContracts, "NgayBatDau", "Ngày bắt đầu");
        UiComponentFactory.ConfigureDateColumn(_dgvContracts, "NgayKetThuc", "Ngày kết thúc");
        UiComponentFactory.ConfigureMoneyColumn(_dgvContracts, "TienCoc", "Tiền cọc (VNĐ)");
        UiComponentFactory.ConfigureMoneyColumn(_dgvContracts, "GiaThueThang", "Giá thuê (VNĐ)");
        UiComponentFactory.SetHeaderTexts(_dgvContracts, new Dictionary<string, string>
        {
            ["MaHopDong"] = "Mã hợp đồng",
            ["SinhVien"] = "Sinh viên",
            ["Phong"] = "Phòng",
            ["TrangThai"] = "Trạng thái",
            ["GhiChu"] = "Ghi chú"
        });

        var activeCount = contracts.Count(c => c.TrangThai == TrangThaiHopDong.HieuLuc);
        var totalDeposit = contracts.Sum(c => c.TienCoc);
        _lblSummary.Text = $"Tổng hợp đồng: {contracts.Count}   •   Đang hiệu lực: {activeCount}   •   Tổng tiền cọc: {totalDeposit:#,##0} đ";

        UiComponentFactory.ToggleEmptyState(_dgvContracts, _lblEmptyContracts);

        if (_dgvContracts.Rows.Count == 0)
        {
            _selectedContractId = null;
            CapNhatTrangThaiNutXuLy(false);
            _dgvTransferHistory.DataSource = null;
            UiComponentFactory.ToggleEmptyState(_dgvTransferHistory, _lblEmptyHistory, "Chưa chọn hợp đồng nào.");
        }
    }

    private void ChonHopDong()
    {
        if (_dgvContracts.CurrentRow is null)
        {
            CapNhatTrangThaiNutXuLy(false);
            return;
        }

        _selectedContractId = Convert.ToInt32(_dgvContracts.CurrentRow.Cells["Id"].Value);
        CapNhatTrangThaiNutXuLy(true);

        var history = _contractService.GetTransferHistory(_selectedContractId.Value);
        _dgvTransferHistory.DataSource = history.Select(h => new
        {
            h.Id,
            PhongCu = _roomMap.TryGetValue(h.PhongCuId, out var pc) ? pc.MaPhong : $"P#{h.PhongCuId}",
            PhongMoi = _roomMap.TryGetValue(h.PhongMoiId, out var pm) ? pm.MaPhong : $"P#{h.PhongMoiId}",
            NgayChuyen = h.NgayChuyen.ToString("dd/MM/yyyy HH:mm"),
            h.LyDo
        }).ToList();

        UiComponentFactory.ConfigureNumberColumn(_dgvTransferHistory, "Id", "ID", "0");
        UiComponentFactory.SetHeaderTexts(_dgvTransferHistory, new Dictionary<string, string>
        {
            ["PhongCu"] = "Phòng cũ",
            ["PhongMoi"] = "Phòng mới",
            ["NgayChuyen"] = "Ngày chuyển",
            ["LyDo"] = "Lý do"
        });

        UiComponentFactory.ToggleEmptyState(_dgvTransferHistory, _lblEmptyHistory, "Hợp đồng đang chọn chưa có lịch sử chuyển phòng.");
    }

    private void CapNhatTrangThaiNutXuLy(bool hasSelection)
    {
        _btnExtend.Enabled = hasSelection;
        _btnTransfer.Enabled = hasSelection;
        _btnTerminate.Enabled = hasSelection;
    }

    private void LapHopDong()
    {
        _errorProvider.Clear();
        var valid = true;

        if (string.IsNullOrWhiteSpace(_txtMaHopDong.Text))
        {
            _errorProvider.SetError(_txtMaHopDong, "Vui lòng nhập mã hợp đồng.");
            valid = false;
        }

        if (_cboSinhVien.SelectedValue is not int svId)
        {
            _errorProvider.SetError(_cboSinhVien, "Vui lòng chọn sinh viên.");
            valid = false;
            svId = 0;
        }

        if (_cboPhong.SelectedValue is not int phongId)
        {
            _errorProvider.SetError(_cboPhong, "Không có phòng còn trống để lập hợp đồng.");
            valid = false;
            phongId = 0;
        }

        if (_dtpKetThuc.Value.Date <= _dtpBatDau.Value.Date)
        {
            _errorProvider.SetError(_dtpKetThuc, "Ngày kết thúc phải sau ngày bắt đầu.");
            valid = false;
        }

        if (!valid)
            return;

        try
        {
            _contractService.CreateContract(
                _txtMaHopDong.Text, svId, phongId,
                _dtpBatDau.Value.Date, _dtpKetThuc.Value.Date,
                _numTienCoc.Value, _txtGhiChu.Text);

            _txtMaHopDong.Clear();
            _txtGhiChu.Clear();
            MessageBox.Show("Lập hợp đồng thành công (đã cập nhật sĩ số phòng).", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GiaHanHopDong()
    {
        if (!_selectedContractId.HasValue)
            return;

        try
        {
            _contractService.ExtendContract(_selectedContractId.Value, _dtpGiaHan.Value.Date);
            MessageBox.Show("Gia hạn hợp đồng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachHopDong();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ChuyenPhong()
    {
        if (!_selectedContractId.HasValue)
            return;

        if (_cboPhongChuyen.SelectedValue is not int phongMoiId)
        {
            _errorProvider.SetError(_cboPhongChuyen, "Không có phòng còn trống để chuyển.");
            return;
        }

        try
        {
            _contractService.TransferRoom(_selectedContractId.Value, phongMoiId, _txtLyDo.Text);
            _txtLyDo.Clear();
            MessageBox.Show("Chuyển phòng thành công (đã lưu lịch sử chuyển phòng).", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ThanhLyHopDong()
    {
        if (!_selectedContractId.HasValue)
            return;

        if (MessageBox.Show("Xác nhận thanh lý hợp đồng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _contractService.TerminateContract(_selectedContractId.Value, _txtLyDo.Text);
            _txtLyDo.Clear();
            MessageBox.Show("Thanh lý hợp đồng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Không thể thanh lý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private TextBox AddTextBox(Panel parent, string labelText, ref int y, string placeholder = "")
    {
        parent.Controls.Add(new Label
        {
            Text = labelText,
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true
        });
        var tb = new TextBox
        {
            Location = new Point(16, y + 20),
            Width = 314,
            PlaceholderText = placeholder
        };
        tb.TextChanged += (_, _) => _errorProvider.SetError(tb, string.Empty);
        parent.Controls.Add(tb);
        y += 50;
        return tb;
    }

    private ComboBox AddComboBox(Panel parent, string labelText, ref int y)
    {
        parent.Controls.Add(new Label
        {
            Text = labelText,
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true
        });
        var cb = new ComboBox
        {
            Location = new Point(16, y + 20),
            Width = 314,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        parent.Controls.Add(cb);
        y += 50;
        return cb;
    }
}
