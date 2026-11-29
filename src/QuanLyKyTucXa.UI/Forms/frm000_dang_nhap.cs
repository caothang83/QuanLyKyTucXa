using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms;

/// <summary>
/// Form đăng nhập và chuyển đổi tài khoản, kích hoạt phân quyền 3 vai trò trên Main Shell.
/// </summary>
public class frm000_dang_nhap : Form
{
    private readonly AuthService _authService;

    private ErrorProvider _errorProvider = null!;
    private Panel _card = null!;
    private TextBox _txtUsername = null!;
    private TextBox _txtPassword = null!;
    private CheckBox _chkShowPassword = null!;
    private Button _btnLogin = null!;
    private Button _btnLogout = null!;
    private Panel _statusBanner = null!;
    private Label _lblStatus = null!;

    public NguoiDung? AuthenticatedUser { get; private set; }

    public frm000_dang_nhap(AuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        InitializeLayout();
        CapNhatTrangThaiHienTai();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Đăng nhập hệ thống");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        _card = UiComponentFactory.CreateCardPanel(new Padding(0));
        _card.Size = new Size(432, 396);

        var accentBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = DesignTokens.Primary
        };

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(DesignTokens.Space6)
        };

        var lblHeader = new Label
        {
            Text = "Đăng nhập hệ thống KTX",
            Font = DesignTokens.FontPageTitle,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(24, 18),
            Size = new Size(380, 30),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblSubtitle = new Label
        {
            Text = "Nhập tài khoản quản trị, quản lý phòng hoặc kế toán để tiếp tục.",
            Font = DesignTokens.FontCaption,
            ForeColor = DesignTokens.TextSecondary,
            Location = new Point(24, 48),
            Size = new Size(380, 20)
        };

        var lblUser = new Label
        {
            Text = "Tên đăng nhập (*)",
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(24, 84),
            AutoSize = true
        };
        _txtUsername = new TextBox
        {
            Location = new Point(24, 108),
            Size = new Size(364, DesignTokens.InputHeight),
            PlaceholderText = "Ví dụ: admin, qlphong, ketoan..."
        };
        _txtUsername.TextChanged += (_, _) => _errorProvider.SetError(_txtUsername, string.Empty);

        var lblPass = new Label
        {
            Text = "Mật khẩu (*)",
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(24, 150),
            AutoSize = true
        };
        _txtPassword = new TextBox
        {
            Location = new Point(24, 174),
            Size = new Size(364, DesignTokens.InputHeight),
            UseSystemPasswordChar = true,
            PlaceholderText = "Nhập mật khẩu tài khoản"
        };
        _txtPassword.TextChanged += (_, _) => _errorProvider.SetError(_txtPassword, string.Empty);
        _txtPassword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThucHienDangNhap();
            }
        };

        _chkShowPassword = new CheckBox
        {
            Text = "Hiển thị mật khẩu",
            ForeColor = DesignTokens.TextSecondary,
            Location = new Point(24, 210),
            AutoSize = true
        };
        _chkShowPassword.CheckedChanged += (_, _) =>
        {
            _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        };

        // 1 Primary Action duy nhất nổi bật
        _btnLogin = UiComponentFactory.CreatePrimaryButton("Đăng nhập", width: 364, height: 38);
        _btnLogin.Location = new Point(24, 246);
        _btnLogin.Click += (_, _) => ThucHienDangNhap();

        // Nút phụ đăng xuất chỉ hiển thị khi đã đăng nhập
        _btnLogout = UiComponentFactory.CreateDangerOutlineButton("Đăng xuất tài khoản hiện tại", width: 364, height: 34);
        _btnLogout.Location = new Point(24, 294);
        _btnLogout.Visible = false;
        _btnLogout.Click += (_, _) => ThucHienDangXuat();

        _statusBanner = new Panel
        {
            Location = new Point(24, 338),
            Size = new Size(364, 34),
            BackColor = DesignTokens.MutedSurface,
            Padding = new Padding(DesignTokens.Space2, 0, DesignTokens.Space2, 0)
        };
        _lblStatus = new Label
        {
            Dock = DockStyle.Fill,
            Font = DesignTokens.FontCaptionBold,
            ForeColor = DesignTokens.TextSecondary,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _statusBanner.Controls.Add(_lblStatus);

        body.Controls.AddRange(new Control[]
        {
            lblHeader, lblSubtitle, lblUser, _txtUsername, lblPass, _txtPassword,
            _chkShowPassword, _btnLogin, _btnLogout, _statusBanner
        });

        _card.Controls.Add(body);
        _card.Controls.Add(accentBar);
        Controls.Add(_card);

        Resize += (_, _) => CenterCard();
        Load += (_, _) => CenterCard();
        CenterCard();
        AcceptButton = _btnLogin;
    }

    private void CenterCard()
    {
        _card.Location = new Point(
            Math.Max(DesignTokens.Space4, (ClientSize.Width - _card.Width) / 2),
            Math.Max(DesignTokens.Space4, (ClientSize.Height - _card.Height) / 2));
    }

    private bool ValidateLoginInputs()
    {
        _errorProvider.Clear();
        var isValid = true;

        if (string.IsNullOrWhiteSpace(_txtUsername.Text))
        {
            _errorProvider.SetError(_txtUsername, "Vui lòng nhập tên đăng nhập.");
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtPassword.Text))
        {
            _errorProvider.SetError(_txtPassword, "Vui lòng nhập mật khẩu.");
            isValid = false;
        }

        if (!isValid)
        {
            if (string.IsNullOrWhiteSpace(_txtUsername.Text))
                _txtUsername.Focus();
            else
                _txtPassword.Focus();
        }

        return isValid;
    }

    private void ThucHienDangNhap()
    {
        if (!ValidateLoginInputs())
            return;

        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        try
        {
            var user = _authService.Login(username, password);
            AuthenticatedUser = user;
            _txtPassword.Clear();
            CapNhatTrangThaiHienTai();

            MessageBox.Show(
                $"Đăng nhập thành công!\nXin chào {user.HoTen} ({DisplayTextFormatter.FormatVaiTro(user.LoaiVaiTro)}).",
                "Đăng nhập thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CapNhatMainShell(user);
        }
        catch (DomainException ex)
        {
            _errorProvider.SetError(_txtPassword, ex.Message);
            MessageBox.Show(ex.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPassword.SelectAll();
            _txtPassword.Focus();
        }
    }

    private void ThucHienDangXuat()
    {
        _authService.Logout();
        AuthenticatedUser = null;
        CapNhatMainShell(null);
        CapNhatTrangThaiHienTai();
        MessageBox.Show("Đã đăng xuất khỏi hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CapNhatMainShell(NguoiDung? user)
    {
        var shell = Parent?.FindForm() as frm001_main_shell
            ?? Application.OpenForms.OfType<frm001_main_shell>().FirstOrDefault();

        shell?.ApDungPhanQuyen(user);
    }

    private void CapNhatTrangThaiHienTai()
    {
        var current = _authService.CurrentUser;
        if (current is not null)
        {
            _lblStatus.Text = $"Đang đăng nhập: {current.HoTen} — {DisplayTextFormatter.FormatVaiTro(current.LoaiVaiTro)}";
            _lblStatus.ForeColor = DesignTokens.SuccessText;
            _statusBanner.BackColor = DesignTokens.SuccessSoft;
            _btnLogout.Visible = true;
            _btnLogout.Enabled = true;
        }
        else
        {
            _lblStatus.Text = "Chưa có tài khoản đăng nhập.";
            _lblStatus.ForeColor = DesignTokens.TextSecondary;
            _statusBanner.BackColor = DesignTokens.MutedSurface;
            _btnLogout.Visible = false;
            _btnLogout.Enabled = false;
        }
    }
}
