using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Quản lý tài khoản & phân quyền 3 vai trò (chỉ dành cho Admin).
/// </summary>
public class frm010_dm_nguoi_dung : Form
{
    private readonly AuthService _authService;
    private IReadOnlyList<VaiTro> _roles = Array.Empty<VaiTro>();
    private int? _selectedUserId;

    private TextBox _txtSearch = null!;
    private ComboBox _cboFilterRole = null!;
    private DataGridView _dgvUsers = null!;

    private TextBox _txtUsername = null!;
    private TextBox _txtPassword = null!;
    private TextBox _txtHoTen = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtSoDienThoai = null!;
    private ComboBox _cboRole = null!;
    private CheckBox _chkActive = null!;

    public frm010_dm_nguoi_dung(AuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        Text = "Quản lý tài khoản người dùng";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // 1. Filter Bar
        var pnlFilter = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 10)
        };

        var lblSearch = new Label { Text = "Từ khóa:", Location = new Point(12, 15), AutoSize = true };
        _txtSearch = new TextBox { Location = new Point(76, 12), Size = new Size(220, 26) };

        var lblFilterRole = new Label { Text = "Vai trò:", Location = new Point(312, 15), AutoSize = true };
        _cboFilterRole = new ComboBox
        {
            Location = new Point(368, 12),
            Size = new Size(170, 26),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        var btnSearch = new Button
        {
            Text = "Lọc",
            Location = new Point(552, 11),
            Size = new Size(76, 28),
            BackColor = Color.FromArgb(30, 58, 138),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Click += (_, _) => TaiDanhSachNguoiDung();

        var btnClearFilter = new Button
        {
            Text = "Xóa lọc",
            Location = new Point(636, 11),
            Size = new Size(84, 28)
        };
        btnClearFilter.Click += (_, _) =>
        {
            _txtSearch.Clear();
            if (_cboFilterRole.Items.Count > 0) _cboFilterRole.SelectedIndex = 0;
            TaiDanhSachNguoiDung();
        };

        pnlFilter.Controls.AddRange(new Control[] { lblSearch, _txtSearch, lblFilterRole, _cboFilterRole, btnSearch, btnClearFilter });

        // 2. Detail Panel (Right)
        var pnlDetail = new Panel
        {
            Dock = DockStyle.Right,
            Width = 340,
            BackColor = Color.White,
            Padding = new Padding(16)
        };

        var lblDetailTitle = new Label
        {
            Text = "THÔNG TIN TÀI KHOẢN",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(16, 14),
            AutoSize = true
        };

        int y = 48;
        _txtUsername = AddField(pnlDetail, "Tên đăng nhập (*):", ref y);
        _txtPassword = AddField(pnlDetail, "Mật khẩu (tạo mới / đặt lại):", ref y, isPassword: true);
        _txtHoTen = AddField(pnlDetail, "Họ và tên (*):", ref y);
        _txtEmail = AddField(pnlDetail, "Email:", ref y);
        _txtSoDienThoai = AddField(pnlDetail, "Số điện thoại:", ref y);

        var lblRole = new Label { Text = "Vai trò (*):", Location = new Point(16, y), AutoSize = true };
        _cboRole = new ComboBox
        {
            Location = new Point(16, y + 22),
            Size = new Size(304, 26),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlDetail.Controls.AddRange(new Control[] { lblRole, _cboRole });
        y += 58;

        _chkActive = new CheckBox
        {
            Text = "Tài khoản đang hoạt động",
            Location = new Point(16, y),
            AutoSize = true,
            Checked = true
        };
        pnlDetail.Controls.Add(_chkActive);
        y += 36;

        var btnNew = CreateActionButton("Làm mới", new Point(16, y), Color.FromArgb(107, 114, 128));
        btnNew.Click += (_, _) => XoaFormChiTiet();

        var btnAdd = CreateActionButton("Thêm mới", new Point(172, y), Color.FromArgb(22, 163, 74));
        btnAdd.Click += (_, _) => ThemNguoiDung();
        y += 42;

        var btnUpdate = CreateActionButton("Cập nhật", new Point(16, y), Color.FromArgb(30, 58, 138));
        btnUpdate.Click += (_, _) => CapNhatNguoiDung();

        var btnResetPass = CreateActionButton("Đặt lại MK", new Point(172, y), Color.FromArgb(217, 119, 6));
        btnResetPass.Click += (_, _) => DatLaiMatKhau();
        y += 42;

        var btnToggleStatus = CreateActionButton("Khóa / Mở khóa", new Point(16, y), Color.FromArgb(220, 38, 38), width: 304);
        btnToggleStatus.Click += (_, _) => DoiTrangThaiHoatDong();

        pnlDetail.Controls.AddRange(new Control[] { lblDetailTitle, btnNew, btnAdd, btnUpdate, btnResetPass, btnToggleStatus });

        // 3. DataGridView (Left / Fill)
        _dgvUsers = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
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
        _dgvUsers.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        _dgvUsers.SelectionChanged += (_, _) => HienThiDongDangChon();

        Controls.Add(_dgvUsers);
        Controls.Add(pnlDetail);
        Controls.Add(pnlFilter);
    }

    private void NapDuLieuBanDau()
    {
        try
        {
            _roles = _authService.GetAllRoles();

            _cboRole.DataSource = _roles.ToList();
            _cboRole.DisplayMember = nameof(VaiTro.TenVaiTro);
            _cboRole.ValueMember = nameof(VaiTro.Id);

            _cboFilterRole.Items.Clear();
            _cboFilterRole.Items.Add("-- Tất cả vai trò --");
            foreach (var role in _roles)
            {
                _cboFilterRole.Items.Add(role.LoaiVaiTro);
            }
            _cboFilterRole.SelectedIndex = 0;

            TaiDanhSachNguoiDung();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Không có quyền truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Enabled = false;
        }
    }

    private void TaiDanhSachNguoiDung()
    {
        try
        {
            VaiTroType? roleFilter = _cboFilterRole.SelectedItem is VaiTroType vt ? vt : null;
            var users = _authService.GetAllUsers(_txtSearch.Text, roleFilter);

            _dgvUsers.DataSource = users.Select(u => new
            {
                u.Id,
                u.TenDangNhap,
                u.HoTen,
                VaiTro = u.LoaiVaiTro.ToString(),
                u.Email,
                u.SoDienThoai,
                TrangThai = u.DangHoatDong ? "Hoạt động" : "Đã khóa",
                u.VaiTroId,
                u.DangHoatDong
            }).ToList();

            if (_dgvUsers.Columns["VaiTroId"] is not null) _dgvUsers.Columns["VaiTroId"].Visible = false;
            if (_dgvUsers.Columns["DangHoatDong"] is not null) _dgvUsers.Columns["DangHoatDong"].Visible = false;
            if (_dgvUsers.Columns["Id"] is not null) _dgvUsers.Columns["Id"].HeaderText = "ID";
            if (_dgvUsers.Columns["TenDangNhap"] is not null) _dgvUsers.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (_dgvUsers.Columns["HoTen"] is not null) _dgvUsers.Columns["HoTen"].HeaderText = "Họ và tên";
            if (_dgvUsers.Columns["VaiTro"] is not null) _dgvUsers.Columns["VaiTro"].HeaderText = "Vai trò";
            if (_dgvUsers.Columns["Email"] is not null) _dgvUsers.Columns["Email"].HeaderText = "Email";
            if (_dgvUsers.Columns["SoDienThoai"] is not null) _dgvUsers.Columns["SoDienThoai"].HeaderText = "Điện thoại";
            if (_dgvUsers.Columns["TrangThai"] is not null) _dgvUsers.Columns["TrangThai"].HeaderText = "Trạng thái";
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HienThiDongDangChon()
    {
        if (_dgvUsers.CurrentRow is null)
            return;

        _selectedUserId = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["Id"].Value);
        _txtUsername.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["TenDangNhap"].Value) ?? string.Empty;
        _txtUsername.ReadOnly = true;
        _txtPassword.Clear();
        _txtHoTen.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["HoTen"].Value) ?? string.Empty;
        _txtEmail.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["Email"].Value) ?? string.Empty;
        _txtSoDienThoai.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["SoDienThoai"].Value) ?? string.Empty;
        _cboRole.SelectedValue = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["VaiTroId"].Value);
        _chkActive.Checked = Convert.ToBoolean(_dgvUsers.CurrentRow.Cells["DangHoatDong"].Value);
    }

    private void XoaFormChiTiet()
    {
        _selectedUserId = null;
        _txtUsername.ReadOnly = false;
        _txtUsername.Clear();
        _txtPassword.Clear();
        _txtHoTen.Clear();
        _txtEmail.Clear();
        _txtSoDienThoai.Clear();
        if (_cboRole.Items.Count > 0) _cboRole.SelectedIndex = 0;
        _chkActive.Checked = true;
        _txtUsername.Focus();
    }

    private void ThemNguoiDung()
    {
        if (string.IsNullOrWhiteSpace(_txtUsername.Text) || string.IsNullOrWhiteSpace(_txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Họ tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cboRole.SelectedValue is not int vaiTroId)
        {
            MessageBox.Show("Vui lòng chọn vai trò.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _authService.CreateUser(
                _txtUsername.Text,
                _txtPassword.Text,
                _txtHoTen.Text,
                vaiTroId,
                _txtEmail.Text,
                _txtSoDienThoai.Text);

            MessageBox.Show("Thêm tài khoản mới thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaFormChiTiet();
            TaiDanhSachNguoiDung();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CapNhatNguoiDung()
    {
        if (!_selectedUserId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cboRole.SelectedValue is not int vaiTroId)
            return;

        try
        {
            _authService.UpdateUser(_selectedUserId.Value, _txtHoTen.Text, vaiTroId, _txtEmail.Text, _txtSoDienThoai.Text);
            MessageBox.Show("Cập nhật thông tin tài khoản thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachNguoiDung();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DatLaiMatKhau()
    {
        if (!_selectedUserId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _authService.ResetPassword(_selectedUserId.Value, _txtPassword.Text);
            _txtPassword.Clear();
            MessageBox.Show("Đặt lại mật khẩu thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DoiTrangThaiHoatDong()
    {
        if (!_selectedUserId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn tài khoản cần khóa/mở khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nextStatus = !_chkActive.Checked;
        try
        {
            _authService.SetUserActiveStatus(_selectedUserId.Value, nextStatus);
            MessageBox.Show(
                nextStatus ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            TaiDanhSachNguoiDung();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static TextBox AddField(Panel parent, string labelText, ref int y, bool isPassword = false)
    {
        var label = new Label { Text = labelText, Location = new Point(16, y), AutoSize = true };
        var textBox = new TextBox
        {
            Location = new Point(16, y + 22),
            Size = new Size(304, 26),
            UseSystemPasswordChar = isPassword
        };
        parent.Controls.AddRange(new Control[] { label, textBox });
        y += 56;
        return textBox;
    }

    private static Button CreateActionButton(string text, Point location, Color backColor, int width = 148)
    {
        var btn = new Button
        {
            Text = text,
            Location = location,
            Size = new Size(width, 34),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
