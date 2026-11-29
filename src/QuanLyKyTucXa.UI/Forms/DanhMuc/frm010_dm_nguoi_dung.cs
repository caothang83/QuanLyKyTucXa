using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Quản lý tài khoản & phân quyền 3 vai trò (chỉ dành cho Admin).
/// </summary>
public class frm010_dm_nguoi_dung : Form
{
    private readonly AuthService _authService;
    private IReadOnlyList<VaiTro> _roles = Array.Empty<VaiTro>();
    private int? _selectedUserId;

    private ErrorProvider _errorProvider = null!;
    private TextBox _txtSearch = null!;
    private ComboBox _cboFilterRole = null!;
    private DataGridView _dgvUsers = null!;
    private Label _lblEmpty = null!;
    private Label _lblSummary = null!;

    private TextBox _txtUsername = null!;
    private TextBox _txtPassword = null!;
    private TextBox _txtHoTen = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtSoDienThoai = null!;
    private ComboBox _cboRole = null!;
    private CheckBox _chkActive = null!;

    private Button _btnUpdate = null!;
    private Button _btnResetPass = null!;
    private Button _btnToggleStatus = null!;

    private sealed record RoleFilterItem(VaiTroType? Value, string Label)
    {
        public override string ToString() => Label;
    }

    public frm010_dm_nguoi_dung(AuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Quản lý tài khoản người dùng");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Filter Bar (FlowLayoutPanel responsive)
        var pnlFilter = UiComponentFactory.CreateFilterFlowBar();

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Từ khóa:"));
        _txtSearch = new TextBox
        {
            Width = 220,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2),
            PlaceholderText = "Tên đăng nhập, họ tên, email..."
        };
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachNguoiDung();
            }
        };
        pnlFilter.Controls.Add(_txtSearch);

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Vai trò:"));
        _cboFilterRole = new ComboBox
        {
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2)
        };
        pnlFilter.Controls.Add(_cboFilterRole);

        var btnSearch = UiComponentFactory.CreatePrimaryButton("Lọc", width: 84, height: DesignTokens.ButtonHeightSm);
        btnSearch.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnSearch.Click += (_, _) => TaiDanhSachNguoiDung();
        pnlFilter.Controls.Add(btnSearch);

        var btnClearFilter = UiComponentFactory.CreateSecondaryButton("Xóa lọc", width: 88, height: DesignTokens.ButtonHeightSm);
        btnClearFilter.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnClearFilter.Click += (_, _) =>
        {
            _txtSearch.Clear();
            if (_cboFilterRole.Items.Count > 0) _cboFilterRole.SelectedIndex = 0;
            TaiDanhSachNguoiDung();
        };
        pnlFilter.Controls.Add(btnClearFilter);

        // 2. Detail Card (Right)
        var pnlDetailWrapper = new Panel
        {
            Dock = DockStyle.Right,
            Width = 368,
            Padding = new Padding(DesignTokens.Space3, DesignTokens.Space3, 0, 0)
        };

        var pnlDetail = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        pnlDetail.Dock = DockStyle.Fill;
        pnlDetail.AutoScroll = true;

        var lblDetailTitle = new Label
        {
            Text = "Thông tin tài khoản",
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(16, 14),
            AutoSize = true
        };

        int y = 48;
        _txtUsername = AddField(pnlDetail, "Tên đăng nhập (*)", ref y, placeholder: "Viết liền không dấu");
        _txtPassword = AddField(pnlDetail, "Mật khẩu (tạo mới / đặt lại)", ref y, isPassword: true, placeholder: "Tối thiểu 6 ký tự");
        _txtHoTen = AddField(pnlDetail, "Họ và tên (*)", ref y, placeholder: "Nhập họ tên đầy đủ");
        _txtEmail = AddField(pnlDetail, "Email", ref y, placeholder: "email@ktx.edu.vn");
        _txtSoDienThoai = AddField(pnlDetail, "Số điện thoại", ref y, placeholder: "10 chữ số");

        var lblRole = new Label
        {
            Text = "Vai trò (*)",
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true
        };
        _cboRole = new ComboBox
        {
            Location = new Point(16, y + 22),
            Size = new Size(304, DesignTokens.InputHeight),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        pnlDetail.Controls.AddRange(new Control[] { lblRole, _cboRole });
        y += 58;

        _chkActive = new CheckBox
        {
            Text = "Tài khoản đang hoạt động",
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true,
            Checked = true
        };
        pnlDetail.Controls.Add(_chkActive);
        y += 36;

        // Phân cấp hành động rõ ràng: 1 Primary (Thêm mới), Secondary (Cập nhật / Làm mới / Đặt lại MK), DangerOutline (Khóa / Mở khóa)
        var btnAdd = UiComponentFactory.CreatePrimaryButton("Thêm mới", width: 148);
        btnAdd.Location = new Point(16, y);
        btnAdd.Click += (_, _) => ThemNguoiDung();

        var btnNew = UiComponentFactory.CreateSecondaryButton("Làm mới", width: 148);
        btnNew.Location = new Point(172, y);
        btnNew.Click += (_, _) => XoaFormChiTiet();
        y += 42;

        _btnUpdate = UiComponentFactory.CreateSecondaryButton("Cập nhật", width: 148);
        _btnUpdate.Location = new Point(16, y);
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => CapNhatNguoiDung();

        _btnResetPass = UiComponentFactory.CreateSecondaryButton("Đặt lại mật khẩu", width: 148);
        _btnResetPass.Location = new Point(172, y);
        _btnResetPass.Enabled = false;
        _btnResetPass.Click += (_, _) => DatLaiMatKhau();
        y += 42;

        _btnToggleStatus = UiComponentFactory.CreateDangerOutlineButton("Khóa / Mở khóa tài khoản", width: 304);
        _btnToggleStatus.Location = new Point(16, y);
        _btnToggleStatus.Enabled = false;
        _btnToggleStatus.Click += (_, _) => DoiTrangThaiHoatDong();

        pnlDetail.Controls.AddRange(new Control[]
        {
            lblDetailTitle, btnAdd, btnNew, _btnUpdate, _btnResetPass, _btnToggleStatus
        });
        pnlDetailWrapper.Controls.Add(pnlDetail);

        // 3. Left Grid Container + Summary Banner + Empty State
        var pnlLeftWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };

        var pnlSummary = UiComponentFactory.CreateSummaryBanner(out _lblSummary);
        _lblSummary.Text = "Tổng tài khoản: 0";

        var pnlGridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        pnlGridCard.Dock = DockStyle.Fill;

        _dgvUsers = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvUsers.SelectionChanged += (_, _) => HienThiDongDangChon();
        _dgvUsers.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex < 0 || _dgvUsers.Columns["DangHoatDong"] is null)
                return;

            var isActive = Convert.ToBoolean(_dgvUsers.Rows[e.RowIndex].Cells["DangHoatDong"].Value);
            if (!isActive)
            {
                _dgvUsers.Rows[e.RowIndex].DefaultCellStyle.BackColor = DesignTokens.DangerSoft;
                _dgvUsers.Rows[e.RowIndex].DefaultCellStyle.ForeColor = DesignTokens.DangerText;
            }
        };

        pnlGridCard.Controls.Add(_dgvUsers);
        _lblEmpty = UiComponentFactory.CreateEmptyStateOverlay(pnlGridCard, "Không tìm thấy tài khoản nào phù hợp bộ lọc.");

        var spacer = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        pnlLeftWrapper.Controls.Add(pnlGridCard);
        pnlLeftWrapper.Controls.Add(spacer);
        pnlLeftWrapper.Controls.Add(pnlSummary);

        Controls.Add(pnlLeftWrapper);
        Controls.Add(pnlDetailWrapper);
        Controls.Add(pnlFilter);
    }

    private void NapDuLieuBanDau()
    {
        try
        {
            _roles = _authService.GetAllRoles();

            _cboRole.DataSource = _roles.Select(r => new
            {
                r.Id,
                Display = DisplayTextFormatter.FormatVaiTro(r.LoaiVaiTro)
            }).ToList();
            _cboRole.DisplayMember = "Display";
            _cboRole.ValueMember = "Id";

            _cboFilterRole.Items.Clear();
            _cboFilterRole.Items.Add(new RoleFilterItem(null, "Tất cả vai trò"));
            foreach (var role in _roles)
            {
                _cboFilterRole.Items.Add(new RoleFilterItem(role.LoaiVaiTro, DisplayTextFormatter.FormatVaiTro(role.LoaiVaiTro)));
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
            VaiTroType? roleFilter = _cboFilterRole.SelectedItem is RoleFilterItem item ? item.Value : null;
            var users = _authService.GetAllUsers(_txtSearch.Text, roleFilter);

            _dgvUsers.DataSource = users.Select(u => new
            {
                u.Id,
                u.TenDangNhap,
                u.HoTen,
                VaiTro = DisplayTextFormatter.FormatVaiTro(u.LoaiVaiTro),
                u.Email,
                u.SoDienThoai,
                TrangThai = u.DangHoatDong ? "Hoạt động" : "Đã khóa",
                u.VaiTroId,
                u.DangHoatDong
            }).ToList();

            if (_dgvUsers.Columns["VaiTroId"] is not null) _dgvUsers.Columns["VaiTroId"].Visible = false;
            if (_dgvUsers.Columns["DangHoatDong"] is not null) _dgvUsers.Columns["DangHoatDong"].Visible = false;

            UiComponentFactory.ConfigureNumberColumn(_dgvUsers, "Id", "ID", "0");
            UiComponentFactory.SetHeaderTexts(_dgvUsers, new Dictionary<string, string>
            {
                ["TenDangNhap"] = "Tên đăng nhập",
                ["HoTen"] = "Họ và tên",
                ["VaiTro"] = "Vai trò",
                ["Email"] = "Email",
                ["SoDienThoai"] = "Điện thoại",
                ["TrangThai"] = "Trạng thái"
            });

            var activeCount = users.Count(u => u.DangHoatDong);
            _lblSummary.Text = $"Tổng tài khoản: {users.Count}   •   Đang hoạt động: {activeCount}   •   Đã khóa: {users.Count - activeCount}";
            UiComponentFactory.ToggleEmptyState(_dgvUsers, _lblEmpty);

            if (_dgvUsers.Rows.Count == 0)
                CapNhatTrangThaiNut(false);
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HienThiDongDangChon()
    {
        if (_dgvUsers.CurrentRow is null)
        {
            CapNhatTrangThaiNut(false);
            return;
        }

        _errorProvider.Clear();
        _selectedUserId = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["Id"].Value);
        _txtUsername.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["TenDangNhap"].Value) ?? string.Empty;
        _txtUsername.ReadOnly = true;
        _txtPassword.Clear();
        _txtHoTen.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["HoTen"].Value) ?? string.Empty;
        _txtEmail.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["Email"].Value) ?? string.Empty;
        _txtSoDienThoai.Text = Convert.ToString(_dgvUsers.CurrentRow.Cells["SoDienThoai"].Value) ?? string.Empty;
        _cboRole.SelectedValue = Convert.ToInt32(_dgvUsers.CurrentRow.Cells["VaiTroId"].Value);
        _chkActive.Checked = Convert.ToBoolean(_dgvUsers.CurrentRow.Cells["DangHoatDong"].Value);

        _btnToggleStatus.Text = _chkActive.Checked ? "Khóa tài khoản" : "Mở khóa tài khoản";
        CapNhatTrangThaiNut(true);
    }

    private void CapNhatTrangThaiNut(bool hasSelection)
    {
        _btnUpdate.Enabled = hasSelection;
        _btnResetPass.Enabled = hasSelection;
        _btnToggleStatus.Enabled = hasSelection;
    }

    private void XoaFormChiTiet()
    {
        _errorProvider.Clear();
        _selectedUserId = null;
        _txtUsername.ReadOnly = false;
        _txtUsername.Clear();
        _txtPassword.Clear();
        _txtHoTen.Clear();
        _txtEmail.Clear();
        _txtSoDienThoai.Clear();
        if (_cboRole.Items.Count > 0) _cboRole.SelectedIndex = 0;
        _chkActive.Checked = true;
        _btnToggleStatus.Text = "Khóa / Mở khóa tài khoản";
        CapNhatTrangThaiNut(false);
        _dgvUsers.ClearSelection();
        _txtUsername.Focus();
    }

    private bool ValidateForm(bool isCreate)
    {
        _errorProvider.Clear();
        var valid = true;

        if (isCreate && string.IsNullOrWhiteSpace(_txtUsername.Text))
        {
            _errorProvider.SetError(_txtUsername, "Vui lòng nhập tên đăng nhập.");
            valid = false;
        }

        if (isCreate && string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            _errorProvider.SetError(_txtPassword, "Vui lòng nhập mật khẩu cho tài khoản mới.");
            valid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtHoTen.Text))
        {
            _errorProvider.SetError(_txtHoTen, "Vui lòng nhập họ và tên.");
            valid = false;
        }

        if (!string.IsNullOrWhiteSpace(_txtEmail.Text) && !_txtEmail.Text.Contains('@'))
        {
            _errorProvider.SetError(_txtEmail, "Định dạng email không hợp lệ.");
            valid = false;
        }

        if (_cboRole.SelectedValue is not int)
        {
            _errorProvider.SetError(_cboRole, "Vui lòng chọn vai trò.");
            valid = false;
        }

        return valid;
    }

    private void ThemNguoiDung()
    {
        if (!ValidateForm(isCreate: true))
            return;

        try
        {
            _authService.CreateUser(
                _txtUsername.Text,
                _txtPassword.Text,
                _txtHoTen.Text,
                (int)_cboRole.SelectedValue!,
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
        if (!_selectedUserId.HasValue || !ValidateForm(isCreate: false))
            return;

        try
        {
            _authService.UpdateUser(_selectedUserId.Value, _txtHoTen.Text, (int)_cboRole.SelectedValue!, _txtEmail.Text, _txtSoDienThoai.Text);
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
            return;

        _errorProvider.Clear();
        if (string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            _errorProvider.SetError(_txtPassword, "Vui lòng nhập mật khẩu mới để đặt lại.");
            _txtPassword.Focus();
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
            return;

        var nextStatus = !_chkActive.Checked;
        var actionText = nextStatus ? "mở khóa" : "khóa";
        if (MessageBox.Show($"Bạn có chắc muốn {actionText} tài khoản '{_txtUsername.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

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

    private TextBox AddField(Panel parent, string labelText, ref int y, bool isPassword = false, string placeholder = "")
    {
        var label = new Label
        {
            Text = labelText,
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true
        };
        var textBox = new TextBox
        {
            Location = new Point(16, y + 22),
            Size = new Size(304, DesignTokens.InputHeight),
            UseSystemPasswordChar = isPassword,
            PlaceholderText = placeholder
        };
        textBox.TextChanged += (_, _) => _errorProvider.SetError(textBox, string.Empty);
        parent.Controls.AddRange(new Control[] { label, textBox });
        y += 56;
        return textBox;
    }
}
