using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.UI.Forms;

/// <summary>
/// Màn hình chính (Main Shell) tích hợp điều hướng và phân quyền 3 vai trò cho toàn bộ phân hệ TV1 & TV2.
/// </summary>
public class frm001_main_shell : Form
{
    private readonly IServiceProvider _serviceProvider;
    private NguoiDung? _nguoiDungHienTai;
    private Form? _activeChildForm;

    private MenuStrip _menuStrip = null!;
    private Panel _headerPanel = null!;
    private Label _lblTitle = null!;
    private Panel _contentPanel = null!;
    private StatusStrip _statusStrip = null!;
    private ToolStripStatusLabel _lblUserStatus = null!;
    private ToolStripStatusLabel _lblRoleStatus = null!;
    private ToolStripStatusLabel _lblDateStatus = null!;

    // Menu items phục vụ phân quyền 3 vai trò
    private ToolStripMenuItem _mnuDangNhap = null!;
    private ToolStripMenuItem _mnuNguoiDung = null!;
    private ToolStripMenuItem _mnuToaNhaPhong = null!;
    private ToolStripMenuItem _mnuSinhVien = null!;
    private ToolStripMenuItem _mnuDichVu = null!;
    private ToolStripMenuItem _mnuHopDong = null!;
    private ToolStripMenuItem _mnuViPham = null!;
    private ToolStripMenuItem _mnuDienNuoc = null!;
    private ToolStripMenuItem _mnuHoaDon = null!;
    private ToolStripMenuItem _mnuBcLuuTru = null!;
    private ToolStripMenuItem _mnuBcDoanhThu = null!;
    private ToolStripMenuItem _mnuDashboard = null!;

    public frm001_main_shell(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        InitializeLayout();
        ApDungPhanQuyen(null);
        HienThiManHinhChao();
    }

    private void InitializeLayout()
    {
        Text = "Hệ Thống Quản Lý Ký Túc Xá";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1024, 680);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        BackColor = Color.FromArgb(245, 247, 250);

        // 1. MenuStrip
        _menuStrip = new MenuStrip
        {
            BackColor = Color.White,
            Padding = new Padding(8, 4, 8, 4),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        var mnuHeThong = new ToolStripMenuItem("Hệ thống");
        _mnuDangNhap = new ToolStripMenuItem("Đăng nhập / Đổi tài khoản", null, (_, _) => MoFormCon("frm000_dang_nhap", "Đăng nhập hệ thống"));
        _mnuNguoiDung = new ToolStripMenuItem("Quản lý người dùng (Admin)", null, (_, _) => MoFormCon("frm010_dm_nguoi_dung", "Quản lý người dùng"));
        var mnuThoat = new ToolStripMenuItem("Thoát", null, (_, _) => Close());
        mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { _mnuDangNhap, _mnuNguoiDung, new ToolStripSeparator(), mnuThoat });

        var mnuDanhMuc = new ToolStripMenuItem("Danh mục");
        _mnuToaNhaPhong = new ToolStripMenuItem("Tòa nhà & Phòng ở", null, (_, _) => MoFormCon("frm011_dm_toa_nha_phong", "Danh mục Tòa nhà & Phòng ở"));
        _mnuSinhVien = new ToolStripMenuItem("Hồ sơ Sinh viên", null, (_, _) => MoFormCon("frm012_dm_sinh_vien", "Danh mục Sinh viên"));
        _mnuDichVu = new ToolStripMenuItem("Dịch vụ & Biểu giá", null, (_, _) => MoFormCon("frm013_dm_dich_vu_bieu_gia", "Danh mục Dịch vụ & Biểu giá"));
        mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { _mnuToaNhaPhong, _mnuSinhVien, _mnuDichVu });

        var mnuNghiepVu = new ToolStripMenuItem("Nghiệp vụ");
        _mnuHopDong = new ToolStripMenuItem("Hợp đồng lưu trú", null, (_, _) => MoFormCon("frm020_nv_hop_dong", "Quản lý Hợp đồng lưu trú"));
        _mnuViPham = new ToolStripMenuItem("Vi phạm kỷ luật & Sự cố", null, (_, _) => MoFormCon("frm021_nv_vi_pham_su_co", "Quản lý Vi phạm & Sự cố"));
        _mnuDienNuoc = new ToolStripMenuItem("Chốt chỉ số điện nước", null, (_, _) => MoFormCon("frm022_nv_chot_dien_nuoc", "Chốt chỉ số điện nước theo kỳ"));
        _mnuHoaDon = new ToolStripMenuItem("Hóa đơn & Thu tiền", null, (_, _) => MoFormCon("frm023_nv_hoa_don_thu_tien", "Quản lý Hóa đơn & Thu tiền"));
        mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { _mnuHopDong, _mnuViPham, new ToolStripSeparator(), _mnuDienNuoc, _mnuHoaDon });

        var mnuBaoCao = new ToolStripMenuItem("Báo cáo & Thống kê");
        _mnuBcLuuTru = new ToolStripMenuItem("Báo cáo lưu trú & Tỷ lệ lấp đầy", null, (_, _) => MoFormCon("frm030_bc_luu_tru_lap_day", "Báo cáo Lưu trú & Tỷ lệ lấp đầy"));
        _mnuBcDoanhThu = new ToolStripMenuItem("Báo cáo doanh thu & Công nợ", null, (_, _) => MoFormCon("frm031_bc_doanh_thu_cong_no", "Báo cáo Doanh thu & Công nợ"));
        _mnuDashboard = new ToolStripMenuItem("Dashboard tổng hợp", null, (_, _) => MoFormCon("frm032_bc_dashboard_tong_hop", "Dashboard Tổng hợp"));
        mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { _mnuBcLuuTru, _mnuBcDoanhThu, new ToolStripSeparator(), _mnuDashboard });

        _menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuBaoCao });
        MainMenuStrip = _menuStrip;

        // 2. Header Panel
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.FromArgb(30, 58, 138),
            Padding = new Padding(16, 0, 16, 0)
        };
        _lblTitle = new Label
        {
            Text = "HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _headerPanel.Controls.Add(_lblTitle);

        // 3. Content Panel
        _contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 247, 250),
            Padding = new Padding(12)
        };

        // 4. StatusStrip
        _statusStrip = new StatusStrip { BackColor = Color.White };
        _lblUserStatus = new ToolStripStatusLabel("Người dùng: Chưa đăng nhập");
        _lblRoleStatus = new ToolStripStatusLabel("Vai trò: Chưa xác định") { BorderSides = ToolStripStatusLabelBorderSides.Left };
        _lblDateStatus = new ToolStripStatusLabel($"Ngày: {DateTime.Today:dd/MM/yyyy}")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        };
        _statusStrip.Items.AddRange(new ToolStripItem[] { _lblUserStatus, _lblRoleStatus, _lblDateStatus });

        Controls.Add(_contentPanel);
        Controls.Add(_headerPanel);
        Controls.Add(_menuStrip);
        Controls.Add(_statusStrip);
    }

    /// <summary>
    /// Áp dụng phân quyền hiển thị menu theo vai trò người dùng sau khi đăng nhập.
    /// </summary>
    public void ApDungPhanQuyen(NguoiDung? nguoiDung)
    {
        _nguoiDungHienTai = nguoiDung;

        if (nguoiDung is null)
        {
            _lblUserStatus.Text = "Người dùng: Chưa đăng nhập (Chế độ khung)";
            _lblRoleStatus.Text = "Vai trò: Khách";
            DatTrangThaiMenu(admin: true, quanLyPhong: true, keToan: true);
            return;
        }

        _lblUserStatus.Text = $"Người dùng: {nguoiDung.HoTen} ({nguoiDung.TenDangNhap})";
        _lblRoleStatus.Text = $"Vai trò: {nguoiDung.LoaiVaiTro}";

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
    }

    private void DatTrangThaiMenu(bool admin, bool quanLyPhong, bool keToan)
    {
        _mnuNguoiDung.Enabled = admin;

        _mnuToaNhaPhong.Enabled = admin || quanLyPhong;
        _mnuSinhVien.Enabled = admin || quanLyPhong;
        _mnuHopDong.Enabled = admin || quanLyPhong;
        _mnuViPham.Enabled = admin || quanLyPhong;
        _mnuBcLuuTru.Enabled = admin || quanLyPhong;

        _mnuDichVu.Enabled = admin || keToan;
        _mnuDienNuoc.Enabled = admin || keToan;
        _mnuHoaDon.Enabled = admin || keToan;
        _mnuBcDoanhThu.Enabled = admin || keToan;
        _mnuDashboard.Enabled = admin || quanLyPhong || keToan;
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
                $"Chức năng '{tieuDe}' ({formClassName}) đang được phát triển ở giai đoạn tiếp theo.",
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
        _lblTitle.Text = tieuDe.ToUpperInvariant();

        _contentPanel.Controls.Clear();
        formInstance.TopLevel = false;
        formInstance.FormBorderStyle = FormBorderStyle.None;
        formInstance.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(formInstance);
        formInstance.Show();
    }

    private void HienThiManHinhChao()
    {
        _contentPanel.Controls.Clear();

        var lblWelcome = new Label
        {
            Text = "CHÀO MỪNG ĐẾN VỚI HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ\n\nChọn chức năng trên thanh menu để bắt đầu làm việc.",
            Font = new Font("Segoe UI", 13F, FontStyle.Regular),
            ForeColor = Color.FromArgb(55, 65, 81),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        _contentPanel.Controls.Add(lblWelcome);
    }
}
