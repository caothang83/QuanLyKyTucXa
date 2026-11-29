using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Danh mục Master-Detail: Quản lý Tòa nhà -> Danh sách Phòng/Giường.
/// </summary>
public class frm011_dm_toa_nha_phong : Form
{
    private readonly RoomManagementService _roomService;
    private IReadOnlyList<LoaiPhong> _roomTypes = Array.Empty<LoaiPhong>();
    private int? _selectedBuildingId;
    private int? _selectedRoomId;

    private ErrorProvider _errorProvider = null!;

    // Master (Tòa nhà)
    private DataGridView _dgvBuildings = null!;
    private Label _lblEmptyBuildings = null!;
    private TextBox _txtMaToa = null!;
    private TextBox _txtTenToa = null!;
    private NumericUpDown _numSoTang = null!;
    private ComboBox _cboGioiTinhToa = null!;
    private TextBox _txtMoTaToa = null!;
    private Button _btnUpdateBuilding = null!;
    private Button _btnDeleteBuilding = null!;

    // Detail (Phòng)
    private TextBox _txtRoomKeyword = null!;
    private ComboBox _cboRoomStatusFilter = null!;
    private Label _lblRoomSummary = null!;
    private DataGridView _dgvRooms = null!;
    private Label _lblEmptyRooms = null!;
    private TextBox _txtMaPhong = null!;
    private TextBox _txtSoPhong = null!;
    private ComboBox _cboLoaiPhong = null!;
    private NumericUpDown _numTangPhong = null!;
    private Button _btnMaintenance = null!;
    private Button _btnEndMaintenance = null!;
    private Button _btnDeleteRoom = null!;

    private sealed record StatusFilterItem(TrangThaiPhong? Value, string Label)
    {
        public override string ToString() => Label;
    }

    public frm011_dm_toa_nha_phong(RoomManagementService roomService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Danh mục Tòa nhà & Phòng ở");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 420,
            SplitterWidth = 8,
            BackColor = DesignTokens.Canvas
        };

        // ==================== MASTER: TÒA NHÀ ====================
        var pnlMaster = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlMaster.Dock = DockStyle.Fill;

        var lblMaster = UiComponentFactory.CreateSectionHeader("Danh sách tòa nhà");

        var pnlBuildingGridHost = new Panel { Dock = DockStyle.Fill };
        _dgvBuildings = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvBuildings.SelectionChanged += (_, _) => ChonToaNha();
        pnlBuildingGridHost.Controls.Add(_dgvBuildings);
        _lblEmptyBuildings = UiComponentFactory.CreateEmptyStateOverlay(pnlBuildingGridHost, "Chưa có dữ liệu tòa nhà.");

        var pnlMasterForm = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 232,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };

        var sepMaster = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = DesignTokens.BorderSubtle };
        pnlMasterForm.Controls.Add(sepMaster);

        int y = 12;
        _txtMaToa = AddInput(pnlMasterForm, "Mã tòa (*)", 96, ref y, 286, "Ví dụ: A1, B2...");
        _txtTenToa = AddInput(pnlMasterForm, "Tên tòa (*)", 96, ref y, 286, "Ví dụ: Tòa nhà A1");

        pnlMasterForm.Controls.Add(new Label
        {
            Text = "Số tầng",
            Font = DesignTokens.FontBodyBold,
            Location = new Point(2, y + 3),
            AutoSize = true
        });
        _numSoTang = new NumericUpDown
        {
            Location = new Point(96, y),
            Width = 76,
            Minimum = 1,
            Maximum = 30,
            Value = 5
        };
        pnlMasterForm.Controls.Add(_numSoTang);

        pnlMasterForm.Controls.Add(new Label
        {
            Text = "Giới tính",
            Font = DesignTokens.FontBodyBold,
            Location = new Point(186, y + 3),
            AutoSize = true
        });
        _cboGioiTinhToa = new ComboBox
        {
            Location = new Point(254, y),
            Width = 128,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboGioiTinhToa.Items.AddRange(new object[] { "Hỗn hợp", "Nam", "Nữ" });
        _cboGioiTinhToa.SelectedIndex = 0;
        pnlMasterForm.Controls.Add(_cboGioiTinhToa);
        y += 34;

        _txtMoTaToa = AddInput(pnlMasterForm, "Mô tả", 96, ref y, 286, "Ghi chú thêm về tòa nhà");

        var flowBuildingBtns = new FlowLayoutPanel
        {
            Location = new Point(0, y + 6),
            Size = new Size(390, 40),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        var btnAddBuilding = UiComponentFactory.CreatePrimaryButton("Thêm tòa", width: 96, height: DesignTokens.ButtonHeightSm);
        btnAddBuilding.Click += (_, _) => ThemToaNha();

        _btnUpdateBuilding = UiComponentFactory.CreateSecondaryButton("Cập nhật", width: 88, height: DesignTokens.ButtonHeightSm);
        _btnUpdateBuilding.Enabled = false;
        _btnUpdateBuilding.Click += (_, _) => CapNhatToaNha();

        var btnNewBuilding = UiComponentFactory.CreateSecondaryButton("Mới", width: 64, height: DesignTokens.ButtonHeightSm);
        btnNewBuilding.Click += (_, _) => XoaFormToaNha();

        _btnDeleteBuilding = UiComponentFactory.CreateDangerOutlineButton("Xóa", width: 68, height: DesignTokens.ButtonHeightSm);
        _btnDeleteBuilding.Enabled = false;
        _btnDeleteBuilding.Click += (_, _) => XoaToaNha();

        flowBuildingBtns.Controls.AddRange(new Control[] { btnAddBuilding, _btnUpdateBuilding, btnNewBuilding, _btnDeleteBuilding });
        pnlMasterForm.Controls.Add(flowBuildingBtns);

        pnlMaster.Controls.Add(pnlBuildingGridHost);
        pnlMaster.Controls.Add(pnlMasterForm);
        pnlMaster.Controls.Add(lblMaster);
        split.Panel1.Controls.Add(pnlMaster);

        // ==================== DETAIL: PHÒNG / GIƯỜNG ====================
        var pnlDetail = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space3));
        pnlDetail.Dock = DockStyle.Fill;

        var lblDetail = UiComponentFactory.CreateSectionHeader("Danh sách phòng thuộc tòa nhà");

        // Filter Flow Bar
        var pnlRoomFilter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(0, DesignTokens.Space1, 0, DesignTokens.Space2)
        };

        pnlRoomFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Từ khóa:"));
        _txtRoomKeyword = new TextBox
        {
            Width = 150,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2),
            PlaceholderText = "Mã phòng, số phòng..."
        };
        _txtRoomKeyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachPhong();
            }
        };
        pnlRoomFilter.Controls.Add(_txtRoomKeyword);

        pnlRoomFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Trạng thái:"));
        _cboRoomStatusFilter = new ComboBox
        {
            Width = 140,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };
        _cboRoomStatusFilter.Items.AddRange(new object[]
        {
            new StatusFilterItem(null, "Tất cả trạng thái"),
            new StatusFilterItem(TrangThaiPhong.ConTrong, DisplayTextFormatter.FormatTrangThaiPhong(TrangThaiPhong.ConTrong)),
            new StatusFilterItem(TrangThaiPhong.DaDay, DisplayTextFormatter.FormatTrangThaiPhong(TrangThaiPhong.DaDay)),
            new StatusFilterItem(TrangThaiPhong.BaoTri, DisplayTextFormatter.FormatTrangThaiPhong(TrangThaiPhong.BaoTri))
        });
        _cboRoomStatusFilter.SelectedIndex = 0;
        pnlRoomFilter.Controls.Add(_cboRoomStatusFilter);

        var btnFilterRoom = UiComponentFactory.CreatePrimaryButton("Lọc", width: 72, height: DesignTokens.ButtonHeightSm);
        btnFilterRoom.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space1, DesignTokens.Space2);
        btnFilterRoom.Click += (_, _) => TaiDanhSachPhong();
        pnlRoomFilter.Controls.Add(btnFilterRoom);

        var btnClearRoomFilter = UiComponentFactory.CreateSecondaryButton("Xóa lọc", width: 80, height: DesignTokens.ButtonHeightSm);
        btnClearRoomFilter.Margin = new Padding(0, DesignTokens.Space2 - 2, 0, DesignTokens.Space2);
        btnClearRoomFilter.Click += (_, _) =>
        {
            _txtRoomKeyword.Clear();
            _cboRoomStatusFilter.SelectedIndex = 0;
            TaiDanhSachPhong();
        };
        pnlRoomFilter.Controls.Add(btnClearRoomFilter);

        var pnlRoomSummary = UiComponentFactory.CreateSummaryBanner(
            out _lblRoomSummary,
            DesignTokens.Success,
            DesignTokens.SuccessSoft,
            DesignTokens.SuccessText);
        _lblRoomSummary.Text = "Tổng phòng: 0   •   Tổng sức chứa: 0   •   Đang ở: 0   •   Còn trống: 0";

        var pnlRoomGridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, 0) };
        _dgvRooms = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvRooms.SelectionChanged += (_, _) => ChonPhong();
        pnlRoomGridHost.Controls.Add(_dgvRooms);
        _lblEmptyRooms = UiComponentFactory.CreateEmptyStateOverlay(pnlRoomGridHost, "Chọn một tòa nhà bên trái hoặc thêm phòng mới.");

        var pnlRoomForm = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 144,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };
        pnlRoomForm.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = DesignTokens.BorderSubtle });

        pnlRoomForm.Controls.Add(new Label { Text = "Mã phòng (*)", Font = DesignTokens.FontBodyBold, Location = new Point(2, 16), AutoSize = true });
        _txtMaPhong = new TextBox { Location = new Point(98, 13), Width = 115, PlaceholderText = "A1-101" };
        _txtMaPhong.TextChanged += (_, _) => _errorProvider.SetError(_txtMaPhong, string.Empty);
        pnlRoomForm.Controls.Add(_txtMaPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Số phòng (*)", Font = DesignTokens.FontBodyBold, Location = new Point(226, 16), AutoSize = true });
        _txtSoPhong = new TextBox { Location = new Point(320, 13), Width = 100, PlaceholderText = "101" };
        _txtSoPhong.TextChanged += (_, _) => _errorProvider.SetError(_txtSoPhong, string.Empty);
        pnlRoomForm.Controls.Add(_txtSoPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Tầng", Font = DesignTokens.FontBodyBold, Location = new Point(432, 16), AutoSize = true });
        _numTangPhong = new NumericUpDown { Location = new Point(476, 13), Width = 64, Minimum = 1, Maximum = 30, Value = 1 };
        pnlRoomForm.Controls.Add(_numTangPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Loại phòng", Font = DesignTokens.FontBodyBold, Location = new Point(2, 52), AutoSize = true });
        _cboLoaiPhong = new ComboBox
        {
            Location = new Point(98, 49),
            Width = 442,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlRoomForm.Controls.Add(_cboLoaiPhong);

        var flowRoomBtns = new FlowLayoutPanel
        {
            Location = new Point(0, 92),
            Size = new Size(560, 40),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true
        };

        var btnAddRoom = UiComponentFactory.CreatePrimaryButton("Thêm phòng", width: 112, height: DesignTokens.ButtonHeightSm);
        btnAddRoom.Click += (_, _) => ThemPhong();

        _btnMaintenance = UiComponentFactory.CreateSecondaryButton("Chuyển bảo trì", width: 120, height: DesignTokens.ButtonHeightSm);
        _btnMaintenance.Enabled = false;
        _btnMaintenance.Click += (_, _) => ChuyenBaoTri(true);

        _btnEndMaintenance = UiComponentFactory.CreateSecondaryButton("Kết thúc bảo trì", width: 128, height: DesignTokens.ButtonHeightSm);
        _btnEndMaintenance.Enabled = false;
        _btnEndMaintenance.Click += (_, _) => ChuyenBaoTri(false);

        _btnDeleteRoom = UiComponentFactory.CreateDangerOutlineButton("Xóa phòng", width: 98, height: DesignTokens.ButtonHeightSm);
        _btnDeleteRoom.Enabled = false;
        _btnDeleteRoom.Click += (_, _) => XoaPhong();

        flowRoomBtns.Controls.AddRange(new Control[] { btnAddRoom, _btnMaintenance, _btnEndMaintenance, _btnDeleteRoom });
        pnlRoomForm.Controls.Add(flowRoomBtns);

        pnlDetail.Controls.Add(pnlRoomGridHost);
        pnlDetail.Controls.Add(pnlRoomForm);
        pnlDetail.Controls.Add(pnlRoomSummary);
        pnlDetail.Controls.Add(pnlRoomFilter);
        pnlDetail.Controls.Add(lblDetail);
        split.Panel2.Controls.Add(pnlDetail);

        Controls.Add(split);
    }

    private void NapDuLieuBanDau()
    {
        try
        {
            _roomTypes = _roomService.GetAllRoomTypes();
            _cboLoaiPhong.DataSource = _roomTypes.Select(rt => new
            {
                rt.Id,
                Display = $"{rt.TenLoaiPhong} ({rt.SucChuaToiDa} giường — {rt.GiaThueThang:#,##0} đ/tháng)"
            }).ToList();
            _cboLoaiPhong.DisplayMember = "Display";
            _cboLoaiPhong.ValueMember = "Id";

            TaiDanhSachToaNha();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void TaiDanhSachToaNha()
    {
        var buildings = _roomService.GetAllBuildings();
        _dgvBuildings.DataSource = buildings.Select(b => new
        {
            b.Id,
            b.MaToaNha,
            b.TenToaNha,
            b.SoTang,
            GioiTinh = DisplayTextFormatter.FormatGioiTinhQuyDinh(b.GioiTinhQuyDinh),
            b.MoTa,
            GioiTinhRaw = b.GioiTinhQuyDinh
        }).ToList();

        if (_dgvBuildings.Columns["GioiTinhRaw"] is not null)
            _dgvBuildings.Columns["GioiTinhRaw"].Visible = false;

        UiComponentFactory.ConfigureNumberColumn(_dgvBuildings, "Id", "ID", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvBuildings, "SoTang", "Số tầng", "0");
        UiComponentFactory.SetHeaderTexts(_dgvBuildings, new Dictionary<string, string>
        {
            ["MaToaNha"] = "Mã tòa",
            ["TenToaNha"] = "Tên tòa nhà",
            ["GioiTinh"] = "Giới tính",
            ["MoTa"] = "Mô tả"
        });

        UiComponentFactory.ToggleEmptyState(_dgvBuildings, _lblEmptyBuildings);

        if (_dgvBuildings.Rows.Count == 0)
        {
            _selectedBuildingId = null;
            _btnUpdateBuilding.Enabled = false;
            _btnDeleteBuilding.Enabled = false;
            _dgvRooms.DataSource = null;
            CapNhatTongDong(Array.Empty<Phong>());
            UiComponentFactory.ToggleEmptyState(_dgvRooms, _lblEmptyRooms);
        }
    }

    private void ChonToaNha()
    {
        if (_dgvBuildings.CurrentRow is null)
        {
            _btnUpdateBuilding.Enabled = false;
            _btnDeleteBuilding.Enabled = false;
            return;
        }

        _errorProvider.Clear();
        _selectedBuildingId = Convert.ToInt32(_dgvBuildings.CurrentRow.Cells["Id"].Value);
        _txtMaToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["MaToaNha"].Value) ?? string.Empty;
        _txtMaToa.ReadOnly = true;
        _txtTenToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["TenToaNha"].Value) ?? string.Empty;
        _numSoTang.Value = Math.Clamp(Convert.ToInt32(_dgvBuildings.CurrentRow.Cells["SoTang"].Value), 1, 30);

        var rawGender = Convert.ToString(_dgvBuildings.CurrentRow.Cells["GioiTinhRaw"].Value);
        _cboGioiTinhToa.SelectedItem = DisplayTextFormatter.FormatGioiTinhQuyDinh(rawGender);
        _txtMoTaToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["MoTa"].Value) ?? string.Empty;

        _btnUpdateBuilding.Enabled = true;
        _btnDeleteBuilding.Enabled = true;

        TaiDanhSachPhong();
    }

    private void TaiDanhSachPhong()
    {
        if (!_selectedBuildingId.HasValue)
            return;

        TrangThaiPhong? statusFilter = _cboRoomStatusFilter.SelectedItem is StatusFilterItem item ? item.Value : null;
        var rooms = _roomService.SearchRooms(_selectedBuildingId.Value, statusFilter, _txtRoomKeyword.Text);

        _dgvRooms.DataSource = rooms.Select(r => new
        {
            r.Id,
            r.MaPhong,
            r.SoPhong,
            r.Tang,
            r.SucChua,
            r.SoNguoiDangO,
            r.SoChoTrong,
            r.GiaThueThang,
            TrangThai = DisplayTextFormatter.FormatTrangThaiPhong(r.TrangThai)
        }).ToList();

        UiComponentFactory.ConfigureNumberColumn(_dgvRooms, "Id", "ID", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvRooms, "Tang", "Tầng", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvRooms, "SucChua", "Sức chứa", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvRooms, "SoNguoiDangO", "Đang ở", "0");
        UiComponentFactory.ConfigureNumberColumn(_dgvRooms, "SoChoTrong", "Còn trống", "0");
        UiComponentFactory.ConfigureMoneyColumn(_dgvRooms, "GiaThueThang", "Giá thuê (VNĐ)");
        UiComponentFactory.SetHeaderTexts(_dgvRooms, new Dictionary<string, string>
        {
            ["MaPhong"] = "Mã phòng",
            ["SoPhong"] = "Số phòng",
            ["TrangThai"] = "Trạng thái"
        });

        CapNhatTongDong(rooms);
        UiComponentFactory.ToggleEmptyState(_dgvRooms, _lblEmptyRooms, "Tòa nhà này chưa có phòng nào khớp điều kiện lọc.");
        if (_dgvRooms.Rows.Count == 0)
            CapNhatNutPhong(false);
    }

    private void CapNhatTongDong(IReadOnlyList<Phong> rooms)
    {
        var totalBeds = rooms.Sum(r => r.SucChua);
        var occupied = rooms.Sum(r => r.SoNguoiDangO);
        var available = rooms.Sum(r => r.SoChoTrong);
        _lblRoomSummary.Text = $"Tổng phòng: {rooms.Count}   •   Tổng sức chứa: {totalBeds}   •   Đang ở: {occupied}   •   Còn trống: {available}";
    }

    private void ChonPhong()
    {
        _selectedRoomId = _dgvRooms.CurrentRow is null ? null : Convert.ToInt32(_dgvRooms.CurrentRow.Cells["Id"].Value);
        CapNhatNutPhong(_selectedRoomId.HasValue);
    }

    private void CapNhatNutPhong(bool hasSelection)
    {
        _btnMaintenance.Enabled = hasSelection;
        _btnEndMaintenance.Enabled = hasSelection;
        _btnDeleteRoom.Enabled = hasSelection;
    }

    private void XoaFormToaNha()
    {
        _errorProvider.Clear();
        _selectedBuildingId = null;
        _txtMaToa.ReadOnly = false;
        _txtMaToa.Clear();
        _txtTenToa.Clear();
        _numSoTang.Value = 5;
        _cboGioiTinhToa.SelectedIndex = 0;
        _txtMoTaToa.Clear();
        _btnUpdateBuilding.Enabled = false;
        _btnDeleteBuilding.Enabled = false;
        _dgvBuildings.ClearSelection();
        _txtMaToa.Focus();
    }

    private void ThemToaNha()
    {
        _errorProvider.Clear();
        var valid = true;
        if (string.IsNullOrWhiteSpace(_txtMaToa.Text))
        {
            _errorProvider.SetError(_txtMaToa, "Vui lòng nhập mã tòa nhà.");
            valid = false;
        }
        if (string.IsNullOrWhiteSpace(_txtTenToa.Text))
        {
            _errorProvider.SetError(_txtTenToa, "Vui lòng nhập tên tòa nhà.");
            valid = false;
        }
        if (!valid)
            return;

        try
        {
            _roomService.CreateBuilding(
                _txtMaToa.Text,
                _txtTenToa.Text,
                (int)_numSoTang.Value,
                DisplayTextFormatter.NormalizeGioiTinhToCode(_cboGioiTinhToa.SelectedItem?.ToString()),
                _txtMoTaToa.Text);
            MessageBox.Show("Thêm tòa nhà thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaFormToaNha();
            TaiDanhSachToaNha();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CapNhatToaNha()
    {
        if (!_selectedBuildingId.HasValue)
            return;

        _errorProvider.Clear();
        if (string.IsNullOrWhiteSpace(_txtTenToa.Text))
        {
            _errorProvider.SetError(_txtTenToa, "Vui lòng nhập tên tòa nhà.");
            return;
        }

        try
        {
            _roomService.UpdateBuilding(
                _selectedBuildingId.Value,
                _txtTenToa.Text,
                (int)_numSoTang.Value,
                DisplayTextFormatter.NormalizeGioiTinhToCode(_cboGioiTinhToa.SelectedItem?.ToString()),
                _txtMoTaToa.Text);
            MessageBox.Show("Cập nhật tòa nhà thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachToaNha();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void XoaToaNha()
    {
        if (!_selectedBuildingId.HasValue)
            return;

        if (MessageBox.Show("Bạn có chắc muốn xóa tòa nhà đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _roomService.DeleteBuilding(_selectedBuildingId.Value);
            MessageBox.Show("Xóa tòa nhà thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaFormToaNha();
            TaiDanhSachToaNha();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ThemPhong()
    {
        if (!_selectedBuildingId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn tòa nhà ở danh sách bên trái trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _errorProvider.Clear();
        var valid = true;
        if (string.IsNullOrWhiteSpace(_txtMaPhong.Text))
        {
            _errorProvider.SetError(_txtMaPhong, "Vui lòng nhập mã phòng.");
            valid = false;
        }
        if (string.IsNullOrWhiteSpace(_txtSoPhong.Text))
        {
            _errorProvider.SetError(_txtSoPhong, "Vui lòng nhập số phòng.");
            valid = false;
        }
        if (!valid || _cboLoaiPhong.SelectedValue is not int loaiPhongId)
            return;

        try
        {
            _roomService.CreateRoom(
                _txtMaPhong.Text,
                _txtSoPhong.Text,
                _selectedBuildingId.Value,
                loaiPhongId,
                (int)_numTangPhong.Value);

            _txtMaPhong.Clear();
            _txtSoPhong.Clear();
            MessageBox.Show("Thêm phòng mới thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachPhong();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ChuyenBaoTri(bool isMaintenance)
    {
        if (!_selectedRoomId.HasValue)
            return;

        try
        {
            _roomService.SetMaintenance(_selectedRoomId.Value, isMaintenance);
            TaiDanhSachPhong();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void XoaPhong()
    {
        if (!_selectedRoomId.HasValue)
            return;

        if (MessageBox.Show("Bạn có chắc muốn xóa phòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _roomService.DeleteRoom(_selectedRoomId.Value);
            TaiDanhSachPhong();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private TextBox AddInput(Panel parent, string labelText, int inputLeft, ref int y, int width, string placeholder = "")
    {
        parent.Controls.Add(new Label
        {
            Text = labelText,
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(2, y + 3),
            AutoSize = true
        });
        var tb = new TextBox
        {
            Location = new Point(inputLeft, y),
            Width = width,
            PlaceholderText = placeholder
        };
        tb.TextChanged += (_, _) => _errorProvider.SetError(tb, string.Empty);
        parent.Controls.Add(tb);
        y += 32;
        return tb;
    }
}
