using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Danh mục Master-Detail: Quản lý Tòa nhà (Master) → Danh sách Phòng/Giường (Detail).
/// </summary>
public class frm011_dm_toa_nha_phong : Form
{
    private readonly RoomManagementService _roomService;
    private IReadOnlyList<LoaiPhong> _roomTypes = Array.Empty<LoaiPhong>();
    private int? _selectedBuildingId;
    private int? _selectedRoomId;

    // Master (Tòa nhà)
    private DataGridView _dgvBuildings = null!;
    private TextBox _txtMaToa = null!;
    private TextBox _txtTenToa = null!;
    private NumericUpDown _numSoTang = null!;
    private ComboBox _cboGioiTinhToa = null!;
    private TextBox _txtMoTaToa = null!;

    // Detail (Phòng)
    private TextBox _txtRoomKeyword = null!;
    private ComboBox _cboRoomStatusFilter = null!;
    private Label _lblRoomSummary = null!;
    private DataGridView _dgvRooms = null!;
    private TextBox _txtMaPhong = null!;
    private TextBox _txtSoPhong = null!;
    private ComboBox _cboLoaiPhong = null!;
    private NumericUpDown _numTangPhong = null!;

    public frm011_dm_toa_nha_phong(RoomManagementService roomService)
    {
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        Text = "Danh mục Tòa nhà & Phòng ở (Master-Detail)";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 420,
            BackColor = Color.FromArgb(229, 231, 235)
        };

        // ==================== MASTER: TÒA NHÀ ====================
        var pnlMaster = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
        var lblMaster = new Label
        {
            Text = "DANH SÁCH TÒA NHÀ (MASTER)",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };

        _dgvBuildings = CreateGrid();
        _dgvBuildings.SelectionChanged += (_, _) => ChonToaNha();

        var pnlMasterForm = new Panel { Dock = DockStyle.Bottom, Height = 235, Padding = new Padding(4, 8, 4, 4) };
        int y = 4;
        _txtMaToa = AddInput(pnlMasterForm, "Mã tòa (*):", 100, ref y);
        _txtTenToa = AddInput(pnlMasterForm, "Tên tòa (*):", 100, ref y);

        pnlMasterForm.Controls.Add(new Label { Text = "Số tầng:", Location = new Point(4, y + 3), AutoSize = true });
        _numSoTang = new NumericUpDown { Location = new Point(100, y), Width = 80, Minimum = 1, Maximum = 30, Value = 5 };
        pnlMasterForm.Controls.Add(_numSoTang);

        pnlMasterForm.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(195, y + 3), AutoSize = true });
        _cboGioiTinhToa = new ComboBox
        {
            Location = new Point(260, y),
            Width = 125,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboGioiTinhToa.Items.AddRange(new object[] { "HonHop", "Nam", "Nu" });
        _cboGioiTinhToa.SelectedIndex = 0;
        pnlMasterForm.Controls.Add(_cboGioiTinhToa);
        y += 34;

        _txtMoTaToa = AddInput(pnlMasterForm, "Mô tả:", 100, ref y);

        var btnNewBuilding = CreateButton("Mới", new Point(4, y + 4), 70, Color.FromArgb(107, 114, 128));
        btnNewBuilding.Click += (_, _) => XoaFormToaNha();
        var btnAddBuilding = CreateButton("Thêm tòa", new Point(80, y + 4), 95, Color.FromArgb(22, 163, 74));
        btnAddBuilding.Click += (_, _) => ThemToaNha();
        var btnUpdateBuilding = CreateButton("Cập nhật", new Point(181, y + 4), 95, Color.FromArgb(30, 58, 138));
        btnUpdateBuilding.Click += (_, _) => CapNhatToaNha();
        var btnDeleteBuilding = CreateButton("Xóa tòa", new Point(282, y + 4), 95, Color.FromArgb(220, 38, 38));
        btnDeleteBuilding.Click += (_, _) => XoaToaNha();

        pnlMasterForm.Controls.AddRange(new Control[] { btnNewBuilding, btnAddBuilding, btnUpdateBuilding, btnDeleteBuilding });
        pnlMaster.Controls.Add(_dgvBuildings);
        pnlMaster.Controls.Add(pnlMasterForm);
        pnlMaster.Controls.Add(lblMaster);
        split.Panel1.Controls.Add(pnlMaster);

        // ==================== DETAIL: PHÒNG / GIƯỜNG ====================
        var pnlDetail = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
        var lblDetail = new Label
        {
            Text = "DANH SÁCH PHÒNG THUỘC TÒA NHÀ (DETAIL)",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };

        var pnlRoomFilter = new Panel { Dock = DockStyle.Top, Height = 64 };
        pnlRoomFilter.Controls.Add(new Label { Text = "Từ khóa:", Location = new Point(4, 8), AutoSize = true });
        _txtRoomKeyword = new TextBox { Location = new Point(66, 5), Width = 140 };
        pnlRoomFilter.Controls.Add(_txtRoomKeyword);

        pnlRoomFilter.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(216, 8), AutoSize = true });
        _cboRoomStatusFilter = new ComboBox
        {
            Location = new Point(288, 5),
            Width = 125,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboRoomStatusFilter.Items.AddRange(new object[] { "-- Tất cả --", TrangThaiPhong.ConTrong, TrangThaiPhong.DaDay, TrangThaiPhong.BaoTri });
        _cboRoomStatusFilter.SelectedIndex = 0;
        pnlRoomFilter.Controls.Add(_cboRoomStatusFilter);

        var btnFilterRoom = CreateButton("Lọc", new Point(422, 4), 60, Color.FromArgb(30, 58, 138));
        btnFilterRoom.Click += (_, _) => TaiDanhSachPhong();
        var btnClearRoomFilter = CreateButton("Xóa lọc", new Point(488, 4), 72, Color.FromArgb(107, 114, 128));
        btnClearRoomFilter.Click += (_, _) =>
        {
            _txtRoomKeyword.Clear();
            _cboRoomStatusFilter.SelectedIndex = 0;
            TaiDanhSachPhong();
        };

        _lblRoomSummary = new Label
        {
            Location = new Point(4, 38),
            Size = new Size(580, 22),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(22, 101, 52),
            Text = "Tổng phòng: 0 | Tổng sức chứa: 0 | Đang ở: 0 | Còn trống: 0"
        };

        pnlRoomFilter.Controls.AddRange(new Control[] { btnFilterRoom, btnClearRoomFilter, _lblRoomSummary });

        _dgvRooms = CreateGrid();
        _dgvRooms.SelectionChanged += (_, _) => ChonPhong();

        var pnlRoomForm = new Panel { Dock = DockStyle.Bottom, Height = 135, Padding = new Padding(4, 8, 4, 4) };
        pnlRoomForm.Controls.Add(new Label { Text = "Mã phòng (*):", Location = new Point(4, 10), AutoSize = true });
        _txtMaPhong = new TextBox { Location = new Point(95, 7), Width = 120 };
        pnlRoomForm.Controls.Add(_txtMaPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Số phòng (*):", Location = new Point(225, 10), AutoSize = true });
        _txtSoPhong = new TextBox { Location = new Point(315, 7), Width = 110 };
        pnlRoomForm.Controls.Add(_txtSoPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Tầng:", Location = new Point(435, 10), AutoSize = true });
        _numTangPhong = new NumericUpDown { Location = new Point(478, 7), Width = 65, Minimum = 1, Maximum = 30, Value = 1 };
        pnlRoomForm.Controls.Add(_numTangPhong);

        pnlRoomForm.Controls.Add(new Label { Text = "Loại phòng:", Location = new Point(4, 45), AutoSize = true });
        _cboLoaiPhong = new ComboBox
        {
            Location = new Point(95, 42),
            Width = 330,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlRoomForm.Controls.Add(_cboLoaiPhong);

        var btnAddRoom = CreateButton("Thêm phòng", new Point(4, 82), 110, Color.FromArgb(22, 163, 74));
        btnAddRoom.Click += (_, _) => ThemPhong();
        var btnMaintenance = CreateButton("Chuyển bảo trì", new Point(122, 82), 125, Color.FromArgb(217, 119, 6));
        btnMaintenance.Click += (_, _) => ChuyenBaoTri(true);
        var btnEndMaintenance = CreateButton("Kết thúc bảo trì", new Point(255, 82), 130, Color.FromArgb(30, 58, 138));
        btnEndMaintenance.Click += (_, _) => ChuyenBaoTri(false);
        var btnDeleteRoom = CreateButton("Xóa phòng", new Point(393, 82), 100, Color.FromArgb(220, 38, 38));
        btnDeleteRoom.Click += (_, _) => XoaPhong();

        pnlRoomForm.Controls.AddRange(new Control[] { btnAddRoom, btnMaintenance, btnEndMaintenance, btnDeleteRoom });

        pnlDetail.Controls.Add(_dgvRooms);
        pnlDetail.Controls.Add(pnlRoomForm);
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
                Display = $"{rt.TenLoaiPhong} ({rt.SucChuaToiDa} giường - {rt.GiaThueThang:#,##0} đ)"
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
            b.GioiTinhQuyDinh,
            b.MoTa
        }).ToList();

        DatTieuDeCot(_dgvBuildings, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["MaToaNha"] = "Mã tòa",
            ["TenToaNha"] = "Tên tòa nhà",
            ["SoTang"] = "Số tầng",
            ["GioiTinhQuyDinh"] = "Giới tính quy định",
            ["MoTa"] = "Mô tả"
        });

        if (_dgvBuildings.Rows.Count == 0)
        {
            _selectedBuildingId = null;
            _dgvRooms.DataSource = null;
            CapNhatTongDong(Array.Empty<Phong>());
        }
    }

    private void ChonToaNha()
    {
        if (_dgvBuildings.CurrentRow is null)
            return;

        _selectedBuildingId = Convert.ToInt32(_dgvBuildings.CurrentRow.Cells["Id"].Value);
        _txtMaToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["MaToaNha"].Value) ?? string.Empty;
        _txtMaToa.ReadOnly = true;
        _txtTenToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["TenToaNha"].Value) ?? string.Empty;
        _numSoTang.Value = Math.Clamp(Convert.ToInt32(_dgvBuildings.CurrentRow.Cells["SoTang"].Value), 1, 30);
        _cboGioiTinhToa.SelectedItem = Convert.ToString(_dgvBuildings.CurrentRow.Cells["GioiTinhQuyDinh"].Value) ?? "HonHop";
        _txtMoTaToa.Text = Convert.ToString(_dgvBuildings.CurrentRow.Cells["MoTa"].Value) ?? string.Empty;

        TaiDanhSachPhong();
    }

    private void TaiDanhSachPhong()
    {
        if (!_selectedBuildingId.HasValue)
            return;

        TrangThaiPhong? statusFilter = _cboRoomStatusFilter.SelectedItem is TrangThaiPhong st ? st : null;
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
            GiaThue = r.GiaThueThang.ToString("#,##0"),
            TrangThai = r.TrangThai.ToString()
        }).ToList();

        DatTieuDeCot(_dgvRooms, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["MaPhong"] = "Mã phòng",
            ["SoPhong"] = "Số phòng",
            ["Tang"] = "Tầng",
            ["SucChua"] = "Sức chứa",
            ["SoNguoiDangO"] = "Đang ở",
            ["SoChoTrong"] = "Còn trống",
            ["GiaThue"] = "Giá thuê (VNĐ)",
            ["TrangThai"] = "Trạng thái"
        });

        CapNhatTongDong(rooms);
    }

    private void CapNhatTongDong(IReadOnlyList<Phong> rooms)
    {
        var totalBeds = rooms.Sum(r => r.SucChua);
        var occupied = rooms.Sum(r => r.SoNguoiDangO);
        var available = rooms.Sum(r => r.SoChoTrong);
        _lblRoomSummary.Text = $"Tổng phòng: {rooms.Count} | Tổng sức chứa: {totalBeds} | Đang ở: {occupied} | Còn trống: {available}";
    }

    private void ChonPhong()
    {
        _selectedRoomId = _dgvRooms.CurrentRow is null ? null : Convert.ToInt32(_dgvRooms.CurrentRow.Cells["Id"].Value);
    }

    private void XoaFormToaNha()
    {
        _selectedBuildingId = null;
        _txtMaToa.ReadOnly = false;
        _txtMaToa.Clear();
        _txtTenToa.Clear();
        _numSoTang.Value = 5;
        _cboGioiTinhToa.SelectedIndex = 0;
        _txtMoTaToa.Clear();
        _txtMaToa.Focus();
    }

    private void ThemToaNha()
    {
        if (string.IsNullOrWhiteSpace(_txtMaToa.Text) || string.IsNullOrWhiteSpace(_txtTenToa.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã tòa nhà và Tên tòa nhà.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _roomService.CreateBuilding(
                _txtMaToa.Text,
                _txtTenToa.Text,
                (int)_numSoTang.Value,
                _cboGioiTinhToa.SelectedItem?.ToString() ?? "HonHop",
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
        {
            MessageBox.Show("Vui lòng chọn tòa nhà cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _roomService.UpdateBuilding(
                _selectedBuildingId.Value,
                _txtTenToa.Text,
                (int)_numSoTang.Value,
                _cboGioiTinhToa.SelectedItem?.ToString() ?? "HonHop",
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

        if (string.IsNullOrWhiteSpace(_txtMaPhong.Text) || string.IsNullOrWhiteSpace(_txtSoPhong.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã phòng và Số phòng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cboLoaiPhong.SelectedValue is not int loaiPhongId)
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
        {
            MessageBox.Show("Vui lòng chọn phòng cần thao tác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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

    private static TextBox AddInput(Panel parent, string labelText, int inputLeft, ref int y)
    {
        parent.Controls.Add(new Label { Text = labelText, Location = new Point(4, y + 3), AutoSize = true });
        var tb = new TextBox { Location = new Point(inputLeft, y), Width = 285 };
        parent.Controls.Add(tb);
        y += 32;
        return tb;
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
