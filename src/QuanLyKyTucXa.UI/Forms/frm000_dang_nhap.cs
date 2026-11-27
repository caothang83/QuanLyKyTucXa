using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms;

/// <summary>
/// Form đăng nhập và chuyển đổi tài khoản, kích hoạt phân quyền 3 vai trò trên Main Shell.
/// </summary>
public class frm000_dang_nhap : Form
{
    private readonly AuthService _authService;

    private TextBox _txtUsername = null!;
    private TextBox _txtPassword = null!;
    private CheckBox _chkShowPassword = null!;
    private Button _btnLogin = null!;
    private Button _btnLogout = null!;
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
        Text = "Đăng nhập hệ thống";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        var card = new Panel
        {
            Size = new Size(420, 320),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(28)
        };

        var lblHeader = new Label
        {
            Text = "ĐĂNG NHẬP HỆ THỐNG KTX",
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            AutoSize = false,
            Size = new Size(360, 32),
            Location = new Point(28, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblUser = new Label
        {
            Text = "Tên đăng nhập:",
            Location = new Point(28, 70),
            AutoSize = true
        };
        _txtUsername = new TextBox
        {
            Location = new Point(28, 94),
            Size = new Size(360, 28)
        };

        var lblPass = new Label
        {
            Text = "Mật khẩu:",
            Location = new Point(28, 134),
            AutoSize = true
        };
        _txtPassword = new TextBox
        {
            Location = new Point(28, 158),
            Size = new Size(360, 28),
            UseSystemPasswordChar = true
        };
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
            Text = "Hiện mật khẩu",
            Location = new Point(28, 194),
            AutoSize = true
        };
        _chkShowPassword.CheckedChanged += (_, _) =>
        {
            _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
        };

        _btnLogin = new Button
        {
            Text = "Đăng nhập",
            Location = new Point(28, 228),
            Size = new Size(172, 36),
            BackColor = Color.FromArgb(30, 58, 138),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Click += (_, _) => ThucHienDangNhap();

        _btnLogout = new Button
        {
            Text = "Đăng xuất",
            Location = new Point(216, 228),
            Size = new Size(172, 36),
            BackColor = Color.FromArgb(220, 38, 38),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        _btnLogout.FlatAppearance.BorderSize = 0;
        _btnLogout.Click += (_, _) => ThucHienDangXuat();

        _lblStatus = new Label
        {
            Location = new Point(28, 276),
            Size = new Size(360, 28),
            ForeColor = Color.FromArgb(75, 85, 99),
            TextAlign = ContentAlignment.MiddleCenter
        };

        card.Controls.AddRange(new Control[]
        {
            lblHeader, lblUser, _txtUsername, lblPass, _txtPassword,
            _chkShowPassword, _btnLogin, _btnLogout, _lblStatus
        });

        Controls.Add(card);

        Resize += (_, _) =>
        {
            card.Location = new Point(
                Math.Max(16, (ClientSize.Width - card.Width) / 2),
                Math.Max(16, (ClientSize.Height - card.Height) / 2));
        };
        card.Location = new Point(200, 100);
        AcceptButton = _btnLogin;
    }

    private void ThucHienDangNhap()
    {
        var username = _txtUsername.Text.Trim();
        var password = _txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtUsername.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Vui lòng nhập mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtPassword.Focus();
            return;
        }

        try
        {
            var user = _authService.Login(username, password);
            AuthenticatedUser = user;
            _txtPassword.Clear();
            CapNhatMainShell(user);
            CapNhatTrangThaiHienTai();

            MessageBox.Show(
                $"Đăng nhập thành công!\nXin chào {user.HoTen} ({user.LoaiVaiTro}).",
                "Đăng nhập thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (DomainException ex)
        {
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
        if (FindForm() is frm001_main_shell shell)
        {
            shell.ApDungPhanQuyen(user);
        }
    }

    private void CapNhatTrangThaiHienTai()
    {
        var current = _authService.CurrentUser;
        if (current is not null)
        {
            _lblStatus.Text = $"Đang đăng nhập: {current.HoTen} ({current.LoaiVaiTro})";
            _lblStatus.ForeColor = Color.FromArgb(22, 101, 52);
            _btnLogout.Enabled = true;
        }
        else
        {
            _lblStatus.Text = "Chưa có tài khoản đăng nhập.";
            _lblStatus.ForeColor = Color.FromArgb(107, 114, 128);
            _btnLogout.Enabled = false;
        }
    }
}
