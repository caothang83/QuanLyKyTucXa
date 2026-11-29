using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms;

/// <summary>
/// Màn hình chính (Main Shell) với Sidebar cố định 232px, Topbar badge vai trò,
/// phân quyền RBAC chặt chẽ 3 vai trò và tự động mở Đăng nhập khi chưa có phiên làm việc.
/// </summary>
public class frm001_main_shell : Form
{
    private static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);         // #0F172A
    private static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);      // #1E293B
    private static readonly Color SidebarActive = Color.FromArgb(30, 58, 138);    // #1E3A8A
    private static readonly Color SidebarAccent = Color.FromArgb(59, 130, 246);   // #3B82F6
    private static readonly Color SidebarGroupText = Color.FromArgb(148, 163, 184); // #94A3B8
    private static readonly Color SidebarText = Color.FromArgb(248, 250, 252);    // #F8FAFC
    private static readonly Color SidebarDisabled = Color.FromArgb(71, 85, 105);  // #475569

    private readonly IServiceProvider _serviceProvider;
    private readonly List<SidebarNavButton> _navButtons = new();
    private NguoiDung? _nguoiDungHienTai;
    private Form? _activeChildForm;
    private string? _activeFormName;

    private Panel _sidebarPanel = null!;
    private Panel _topbarPanel = null!;
    private Label _lblPageTitle = null!;
    private Label _lblUserBadge = null!;
    private Button _btnLogout = null!;
    private Panel _contentPanel = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblUserStatus = null!;
    private ToolStripStatusLabel _lblRoleStatus = null!;
    private ToolStripStatusLabel _lblDateStatus = null!;

    // Các nút điều hướng phục vụ phân quyền 3 vai trò
    private SidebarNavButton _btnDangNhap = null!;
    private SidebarNavButton _btnNguoiDung = null!;
    private SidebarNavButton _btnToaNhaPhong = null!;
    private SidebarNavButton _btnSinhVien = null!;
    private SidebarNavButton _btnDichVu = null!;
    private SidebarNavButton _btnHopDong = null!;
    private SidebarNavButton _btnViPham = null!;
    private SidebarNavButton _btnDienNuoc = null!;
    private SidebarNavButton _btnHoaDon = null!;
    private SidebarNavButton _btnBcLuuTru = null!;
    private SidebarNavButton _btnBcDoanhThu = null!;
    private SidebarNavButton _btnDashboard = null!;

    public frm001_main_shell(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        InitializeLayout();
        ApDungPhanQuyen(null);
        Load += (_, _) => MoFormCon("frm000_dang_nhap", "Đăng nhập hệ thống");
    }

    private void InitializeLayout()
    {
        Text = "Hệ Thống Quản Lý Ký Túc Xá";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1024, 680);
        Font = DesignTokens.FontBody;
        BackColor = DesignTokens.Canvas;
        ForeColor = DesignTokens.TextPrimary;

        // 1. Sidebar cố định 232px bên trái
        _sidebarPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 232,
            BackColor = SidebarBg,
            AutoScroll = true
        };

        var brandPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 12, 10)
        };
        var brandAccent = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = SidebarHover };
        var lblBrand = new Label
        {
            Text = "QUẢN LÝ KÝ TÚC XÁ",
            ForeColor = SidebarText,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        brandPanel.Controls.Add(lblBrand);
        brandPanel.Controls.Add(brandAccent);

        var navStack = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space4)
        };

        AddGroupHeader(navStack, "HỆ THỐNG");
        _btnDangNhap = AddNavButton(navStack, "Đăng nhập / Đổi tài khoản", "frm000_dang_nhap", "Đăng nhập hệ thống");
        _btnNguoiDung = AddNavButton(navStack, "Quản lý người dùng", "frm010_dm_nguoi_dung", "Quản lý người dùng");

        AddGroupHeader(navStack, "DANH MỤC");
        _btnToaNhaPhong = AddNavButton(navStack, "Tòa nhà & Phòng ở", "frm011_dm_toa_nha_phong", "Danh mục Tòa nhà & Phòng ở");
        _btnSinhVien = AddNavButton(navStack, "Hồ sơ Sinh viên", "frm012_dm_sinh_vien", "Danh mục Sinh viên");
        _btnDichVu = AddNavButton(navStack, "Dịch vụ & Biểu giá", "frm013_dm_dich_vu_bieu_gia", "Danh mục Dịch vụ & Biểu giá");

        AddGroupHeader(navStack, "NGHIỆP VỤ");
        _btnHopDong = AddNavButton(navStack, "Hợp đồng lưu trú", "frm020_nv_hop_dong", "Quản lý Hợp đồng lưu trú");
        _btnViPham = AddNavButton(navStack, "Vi phạm & Sự cố", "frm021_nv_vi_pham_su_co", "Quản lý Vi phạm & Sự cố");
        _btnDienNuoc = AddNavButton(navStack, "Chốt chỉ số điện nước", "frm022_nv_chot_dien_nuoc", "Chốt chỉ số điện nước theo kỳ");
        _btnHoaDon = AddNavButton(navStack, "Hóa đơn & Thu tiền", "frm023_nv_hoa_don_thu_tien", "Quản lý Hóa đơn & Thu tiền");

        AddGroupHeader(navStack, "BÁO CÁO & THỐNG KÊ");
        _btnDashboard = AddNavButton(navStack, "Dashboard tổng hợp", "frm032_bc_dashboard_tong_hop", "Dashboard Tổng hợp");
        _btnBcLuuTru = AddNavButton(navStack, "Lưu trú & Lấp đầy", "frm030_bc_luu_tru_lap_day", "Báo cáo Lưu trú & Tỷ lệ lấp đầy");
        _btnBcDoanhThu = AddNavButton(navStack, "Doanh thu & Công nợ", "frm031_bc_doanh_thu_cong_no", "Báo cáo Doanh thu & Công nợ");

        _sidebarPanel.Controls.Add(navStack);
        _sidebarPanel.Controls.Add(brandPanel);

        // 2. Topbar (Height = 52)
        _topbarPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = DesignTokens.Surface,
            Padding = new Padding(DesignTokens.Space4, 0, DesignTokens.Space4, 0)
        };
        var topbarDivider = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = DesignTokens.BorderSubtle };

        _lblPageTitle = new Label
        {
            Text = "ĐĂNG NHẬP HỆ THỐNG",
            Font = DesignTokens.FontPageTitle,
            ForeColor = DesignTokens.TextHeading,
            Dock = DockStyle.Left,
            Width = 420,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var rightControls = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 9, 0, 0)
        };

        _lblUserBadge = new Label
        {
            AutoSize = true,
            BackColor = DesignTokens.MutedSurface,
            ForeColor = DesignTokens.TextSecondary,
            Font = DesignTokens.FontCaptionBold,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 2, DesignTokens.Space2, 0),
            Text = "Chưa đăng nhập"
        };

        _btnLogout = UiComponentFactory.CreateSecondaryButton("Đăng xuất", 92, 30);
        _btnLogout.Visible = false;
        _btnLogout.Click += (_, _) => HandleLogout();

        rightControls.Controls.Add(_lblUserBadge);
        rightControls.Controls.Add(_btnLogout);

        _topbarPanel.Controls.Add(rightControls);
        _topbarPanel.Controls.Add(_lblPageTitle);
        _topbarPanel.Controls.Add(topbarDivider);

        // 3. Content Panel
        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = DesignTokens.Canvas,
            Padding = new Padding(DesignTokens.Space2)
        };

        // 4. StatusStrip
        _statusStrip = new StatusStrip
        {
            BackColor = DesignTokens.Surface,
            SizingGrip = false
        };
        _lblUserStatus = new ToolStripStatusLabel("Người dùng: Chưa đăng nhập");
        _lblRoleStatus = new ToolStripStatusLabel("Vai trò: Chưa xác định")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Left
        };
        _lblDateStatus = new ToolStripStatusLabel($"Ngày: {DateTime.Today:dd/MM/yyyy}")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        };
        _statusStrip.Items.AddRange(new ToolStripItem[] { _lblUserStatus, _lblRoleStatus, _lblDateStatus });

        // 5. Right container (Topbar + Content)
        var mainContainer = new Panel { Dock = DockStyle.Fill, BackColor = DesignTokens.Canvas };
        mainContainer.Controls.Add(_contentPanel);
        mainContainer.Controls.Add(_topbarPanel);

        Controls.Add(mainContainer);
        Controls.Add(_sidebarPanel);
        Controls.Add(_statusStrip);
    }

    private static void AddGroupHeader(FlowLayoutPanel stack, string title)
    {
        var lbl = new Label
        {
            Text = title,
            Width = 212,
            Height = 26,
            ForeColor = SidebarGroupText,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Padding = new Padding(16, 8, 8, 2),
            Margin = new Padding(0, 6, 0, 2)
        };
        stack.Controls.Add(lbl);
    }

    private SidebarNavButton AddNavButton(FlowLayoutPanel stack, string text, string formClassName, string pageTitle)
    {
        var btn = new SidebarNavButton(text, formClassName, pageTitle);
        btn.Click += (_, _) => MoFormCon(formClassName, pageTitle);
        _navButtons.Add(btn);
        stack.Controls.Add(btn);
        return btn;
    }

    /// <summary>
    /// Áp dụng phân quyền hiển thị Sidebar theo 3 vai trò sau khi đăng nhập (RBAC A 1.1).
    /// Khi chưa đăng nhập, khóa toàn bộ chức năng nghiệp vụ.
    /// </summary>
    public void ApDungPhanQuyen(NguoiDung? nguoiDung)
    {
        _nguoiDungHienTai = nguoiDung;

        if (nguoiDung is null)
        {
            _lblUserBadge.Text = "Chưa đăng nhập";
            _lblUserBadge.BackColor = DesignTokens.MutedSurface;
            _lblUserBadge.ForeColor = DesignTokens.TextSecondary;
            _btnLogout.Visible = false;

            _lblUserStatus.Text = "Người dùng: Chưa đăng nhập";
            _lblRoleStatus.Text = "Vai trò: Chưa xác định";

            DatTrangThaiMenu(admin: false, quanLyPhong: false, keToan: false);
            return;
        }

        var roleText = DisplayTextFormatter.FormatVaiTro(nguoiDung.LoaiVaiTro);
        _lblUserBadge.Text = $"{nguoiDung.HoTen} • {roleText}";
        _lblUserBadge.BackColor = DesignTokens.PrimarySoft;
        _lblUserBadge.ForeColor = DesignTokens.TextHeading;
        _btnLogout.Visible = true;

        _lblUserStatus.Text = $"Người dùng: {nguoiDung.HoTen} ({nguoiDung.TenDangNhap})";
        _lblRoleStatus.Text = $"Vai trò: {roleText}";

        switch (nguoiDung.LoaiVaiTro)
        {
            case VaiTroType.Admin:
                DatTrangThaiMenu(admin: true, quanLyPhong: true, keToan: true);
                break;
            case VaiTroType.QuanLyPhong:
                DatTrangThaiMenu(admin: false, quanLyPhong: true, keToan: false);
                break;
            case VaiTroType.KeToanDichVu:
                DatTrangThaiMenu(admin: false, quanLyPhong: false, keToan: true);
                break;
            default:
                DatTrangThaiMenu(admin: false, quanLyPhong: false, keToan: false);
                break;
        }

        // Sau khi đăng nhập thành công từ màn hình đăng nhập, tự động chuyển vào Dashboard tổng hợp
        if (string.Equals(_activeFormName, "frm000_dang_nhap", StringComparison.OrdinalIgnoreCase))
        {
            MoFormCon("frm032_bc_dashboard_tong_hop", "Dashboard Tổng hợp");
        }
    }

    private void DatTrangThaiMenu(bool admin, bool quanLyPhong, bool keToan)
    {
        _btnDangNhap.Enabled = true;
        _btnNguoiDung.Enabled = admin;

        _btnToaNhaPhong.Enabled = admin || quanLyPhong;
        _btnSinhVien.Enabled = admin || quanLyPhong;
        _btnHopDong.Enabled = admin || quanLyPhong;
        _btnViPham.Enabled = admin || quanLyPhong;
        _btnBcLuuTru.Enabled = admin || quanLyPhong;

        _btnDichVu.Enabled = admin || keToan;
        _btnDienNuoc.Enabled = admin || keToan;
        _btnHoaDon.Enabled = admin || keToan;
        _btnBcDoanhThu.Enabled = admin || keToan;
        _btnDashboard.Enabled = admin || quanLyPhong || keToan;
    }

    private void HandleLogout()
    {
        var authService = _serviceProvider.GetService<AuthService>();
        authService?.Logout();
        ApDungPhanQuyen(null);
        MoFormCon("frm000_dang_nhap", "Đăng nhập hệ thống");
    }

    public void MoFormCon(string formClassName, string tieuDe)
    {
        var formType = typeof(frm001_main_shell).Assembly
            .GetTypes()
            .FirstOrDefault(t => typeof(Form).IsAssignableFrom(t)
                              && !t.IsAbstract
                              && t.Name.Equals(formClassName, StringComparison.OrdinalIgnoreCase));

        if (formType is null)
        {
            MessageBox.Show(
                $"Chức năng '{tieuDe}' ({formClassName}) chưa sẵn sàng.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var formInstance = (_serviceProvider.GetService(formType) as Form)
            ?? (ActivatorUtilities.CreateInstance(_serviceProvider, formType) as Form);

        if (formInstance is null)
            return;

        if (_activeChildForm is not null)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
        }

        _activeChildForm = formInstance;
        _activeFormName = formClassName;
        _lblPageTitle.Text = tieuDe;
        CapNhatActiveSidebar(formClassName);

        _contentPanel.Controls.Clear();
        formInstance.TopLevel = false;
        formInstance.FormBorderStyle = FormBorderStyle.None;
        formInstance.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(formInstance);
        formInstance.Show();
    }

    private void CapNhatActiveSidebar(string formClassName)
    {
        foreach (var btn in _navButtons)
        {
            btn.SetActive(btn.FormClassName.Equals(formClassName, StringComparison.OrdinalIgnoreCase));
        }
    }

    private sealed class SidebarNavButton : Button
    {
        private bool _isActive;
        public string FormClassName { get; }

        public SidebarNavButton(string text, string formClassName, string pageTitle)
        {
            FormClassName = formClassName;
            Text = text;
            Tag = pageTitle;
            Width = 228;
            Height = 36;
            FlatStyle = FlatStyle.Flat;
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(16, 0, 8, 0);
            Margin = new Padding(0, 1, 0, 1);
            Font = DesignTokens.FontBody;
            BackColor = SidebarBg;
            ForeColor = SidebarText;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = SidebarHover;
            FlatAppearance.MouseDownBackColor = SidebarActive;

            EnabledChanged += (_, _) => RefreshVisual();
        }

        public void SetActive(bool active)
        {
            _isActive = active;
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            if (!Enabled)
            {
                BackColor = SidebarBg;
                ForeColor = SidebarDisabled;
                Cursor = Cursors.Default;
                Font = DesignTokens.FontBody;
            }
            else if (_isActive)
            {
                BackColor = SidebarActive;
                ForeColor = SidebarText;
                Cursor = Cursors.Hand;
                Font = DesignTokens.FontBodyBold;
            }
            else
            {
                BackColor = SidebarBg;
                ForeColor = SidebarText;
                Cursor = Cursors.Hand;
                Font = DesignTokens.FontBody;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            if (_isActive && Enabled)
            {
                using var accent = new SolidBrush(SidebarAccent);
                pevent.Graphics.FillRectangle(accent, 0, 0, 4, Height);
            }
        }
    }
}
