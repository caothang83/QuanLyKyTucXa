using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Danh mục quản lý hồ sơ Sinh viên với bộ lọc đa tiêu chí và Validation 2 lớp.
/// </summary>
public class frm012_dm_sinh_vien : Form
{
    private readonly StudentService _studentService;
    private int? _selectedStudentId;

    private ErrorProvider _errorProvider = null!;

    // Filter controls
    private TextBox _txtKeyword = null!;
    private TextBox _txtFilterKhoa = null!;
    private ComboBox _cboFilterGioiTinh = null!;
    private ComboBox _cboFilterChinhSach = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvStudents = null!;
    private Label _lblEmpty = null!;

    // Detail controls
    private TextBox _txtMaSv = null!;
    private TextBox _txtHoTen = null!;
    private DateTimePicker _dtpNgaySinh = null!;
    private ComboBox _cboGioiTinh = null!;
    private TextBox _txtCccd = null!;
    private TextBox _txtSdt = null!;
    private TextBox _txtEmail = null!;
    private TextBox _txtKhoa = null!;
    private TextBox _txtLop = null!;
    private TextBox _txtQueQuan = null!;
    private CheckBox _chkChinhSach = null!;

    private Button _btnUpdate = null!;
    private Button _btnDelete = null!;

    public frm012_dm_sinh_vien(StudentService studentService)
    {
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        InitializeLayout();
        Load += (_, _) => TaiDanhSachSinhVien();
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Quản lý hồ sơ Sinh viên");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Filter Bar (FlowLayoutPanel — không tràn ngang ở 1024x680)
        var pnlFilter = UiComponentFactory.CreateFilterFlowBar();

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Từ khóa:"));
        _txtKeyword = new TextBox
        {
            Width = 180,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2),
            PlaceholderText = "Mã SV, họ tên, CCCD..."
        };
        _txtKeyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachSinhVien();
            }
        };
        pnlFilter.Controls.Add(_txtKeyword);

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Khoa:"));
        _txtFilterKhoa = new TextBox
        {
            Width = 120,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2),
            PlaceholderText = "CNTT, KT..."
        };
        pnlFilter.Controls.Add(_txtFilterKhoa);

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Giới tính:"));
        _cboFilterGioiTinh = new ComboBox
        {
            Width = 100,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };
        _cboFilterGioiTinh.Items.AddRange(new object[] { "Tất cả", "Nam", "Nữ" });
        _cboFilterGioiTinh.SelectedIndex = 0;
        pnlFilter.Controls.Add(_cboFilterGioiTinh);

        pnlFilter.Controls.Add(UiComponentFactory.CreateFilterLabel("Chính sách:"));
        _cboFilterChinhSach = new ComboBox
        {
            Width = 105,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, DesignTokens.Space2, DesignTokens.Space3, DesignTokens.Space2)
        };
        _cboFilterChinhSach.Items.AddRange(new object[] { "Tất cả", "Có", "Không" });
        _cboFilterChinhSach.SelectedIndex = 0;
        pnlFilter.Controls.Add(_cboFilterChinhSach);

        var btnFilter = UiComponentFactory.CreatePrimaryButton("Lọc", width: 76, height: DesignTokens.ButtonHeightSm);
        btnFilter.Margin = new Padding(0, DesignTokens.Space2 - 2, DesignTokens.Space2, DesignTokens.Space2);
        btnFilter.Click += (_, _) => TaiDanhSachSinhVien();
        pnlFilter.Controls.Add(btnFilter);

        var btnClear = UiComponentFactory.CreateSecondaryButton("Xóa lọc", width: 84, height: DesignTokens.ButtonHeightSm);
        btnClear.Margin = new Padding(0, DesignTokens.Space2 - 2, 0, DesignTokens.Space2);
        btnClear.Click += (_, _) =>
        {
            _txtKeyword.Clear();
            _txtFilterKhoa.Clear();
            _cboFilterGioiTinh.SelectedIndex = 0;
            _cboFilterChinhSach.SelectedIndex = 0;
            TaiDanhSachSinhVien();
        };
        pnlFilter.Controls.Add(btnClear);

        // 2. Detail Panel (Right Card)
        var pnlDetailWrapper = new Panel
        {
            Dock = DockStyle.Right,
            Width = 368,
            Padding = new Padding(DesignTokens.Space3, DesignTokens.Space3, 0, 0)
        };

        var pnlDetail = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        pnlDetail.Dock = DockStyle.Fill;
        pnlDetail.AutoScroll = true;

        pnlDetail.Controls.Add(new Label
        {
            Text = "Thông tin sinh viên",
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading,
            Location = new Point(16, 12),
            AutoSize = true
        });

        int y = 44;
        _txtMaSv = AddField(pnlDetail, "Mã sinh viên (*)", ref y, "Ví dụ: SV2024001");
        _txtHoTen = AddField(pnlDetail, "Họ và tên (*)", ref y, "Nhập họ tên đầy đủ");

        pnlDetail.Controls.Add(new Label
        {
            Text = "Ngày sinh (*)",
            Font = DesignTokens.FontBodyBold,
            Location = new Point(16, y),
            AutoSize = true
        });
        _dtpNgaySinh = new DateTimePicker
        {
            Location = new Point(16, y + 20),
            Width = 152,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = new DateTime(2004, 1, 1)
        };
        pnlDetail.Controls.Add(_dtpNgaySinh);

        pnlDetail.Controls.Add(new Label
        {
            Text = "Giới tính (*)",
            Font = DesignTokens.FontBodyBold,
            Location = new Point(180, y),
            AutoSize = true
        });
        _cboGioiTinh = new ComboBox
        {
            Location = new Point(180, y + 20),
            Width = 140,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
        _cboGioiTinh.SelectedIndex = 0;
        pnlDetail.Controls.Add(_cboGioiTinh);
        y += 52;

        _txtCccd = AddField(pnlDetail, "Số CCCD (*)", ref y, "12 chữ số");
        _txtSdt = AddField(pnlDetail, "Số điện thoại", ref y, "10 chữ số");
        _txtEmail = AddField(pnlDetail, "Email", ref y, "sinhvien@edu.vn");
        _txtKhoa = AddField(pnlDetail, "Khoa / Viện", ref y, "Ví dụ: Công nghệ thông tin");
        _txtLop = AddField(pnlDetail, "Lớp", ref y, "Ví dụ: D22CNTT01");
        _txtQueQuan = AddField(pnlDetail, "Quê quán", ref y, "Tỉnh / Thành phố");

        _chkChinhSach = new CheckBox
        {
            Text = "Sinh viên diện chính sách (miễn giảm)",
            ForeColor = DesignTokens.TextPrimary,
            Location = new Point(16, y),
            AutoSize = true
        };
        pnlDetail.Controls.Add(_chkChinhSach);
        y += 34;

        // Action Hierarchy: 1 Primary (Thêm mới), Secondary (Cập nhật / Làm mới), DangerOutline (Xóa)
        var btnAdd = UiComponentFactory.CreatePrimaryButton("Thêm mới", width: 148);
        btnAdd.Location = new Point(16, y);
        btnAdd.Click += (_, _) => ThemSinhVien();

        var btnNew = UiComponentFactory.CreateSecondaryButton("Làm mới", width: 148);
        btnNew.Location = new Point(172, y);
        btnNew.Click += (_, _) => XoaFormChiTiet();
        y += 42;

        _btnUpdate = UiComponentFactory.CreateSecondaryButton("Cập nhật", width: 148);
        _btnUpdate.Location = new Point(16, y);
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => CapNhatSinhVien();

        _btnDelete = UiComponentFactory.CreateDangerOutlineButton("Xóa hồ sơ", width: 148);
        _btnDelete.Location = new Point(172, y);
        _btnDelete.Enabled = false;
        _btnDelete.Click += (_, _) => XoaSinhVien();

        pnlDetail.Controls.AddRange(new Control[] { btnAdd, btnNew, _btnUpdate, _btnDelete });
        pnlDetailWrapper.Controls.Add(pnlDetail);

        // 3. Left Grid + Summary + Empty State
        var pnlLeftWrapper = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, DesignTokens.Space3, 0, 0)
        };

        var pnlSummary = UiComponentFactory.CreateSummaryBanner(out _lblSummary);
        _lblSummary.Text = "Tổng hồ sơ sinh viên: 0";

        var pnlGridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        pnlGridCard.Dock = DockStyle.Fill;

        _dgvStudents = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvStudents.SelectionChanged += (_, _) => HienThiDongDangChon();
        pnlGridCard.Controls.Add(_dgvStudents);
        _lblEmpty = UiComponentFactory.CreateEmptyStateOverlay(pnlGridCard, "Không tìm thấy hồ sơ sinh viên nào phù hợp.");

        var spacer = new Panel { Dock = DockStyle.Top, Height = DesignTokens.Space2, BackColor = Color.Transparent };
        pnlLeftWrapper.Controls.Add(pnlGridCard);
        pnlLeftWrapper.Controls.Add(spacer);
        pnlLeftWrapper.Controls.Add(pnlSummary);

        Controls.Add(pnlLeftWrapper);
        Controls.Add(pnlDetailWrapper);
        Controls.Add(pnlFilter);
    }

    private void TaiDanhSachSinhVien()
    {
        string? gioiTinh = _cboFilterGioiTinh.SelectedIndex > 0 ? _cboFilterGioiTinh.SelectedItem?.ToString() : null;
        bool? chinhSach = _cboFilterChinhSach.SelectedIndex switch
        {
            1 => true,
            2 => false,
            _ => null
        };

        var students = _studentService.SearchStudents(_txtKeyword.Text, _txtFilterKhoa.Text, gioiTinh, chinhSach);
        _dgvStudents.DataSource = students.Select(s => new
        {
            s.Id,
            s.MaSinhVien,
            s.HoTen,
            s.NgaySinh,
            GioiTinh = DisplayTextFormatter.FormatGioiTinhQuyDinh(s.GioiTinh),
            s.Cccd,
            s.SoDienThoai,
            s.Email,
            s.Khoa,
            s.Lop,
            s.QueQuan,
            ChinhSach = s.DienChinhSach ? "Có" : "Không",
            s.DienChinhSach
        }).ToList();

        if (_dgvStudents.Columns["DienChinhSach"] is not null)
            _dgvStudents.Columns["DienChinhSach"].Visible = false;

        UiComponentFactory.ConfigureNumberColumn(_dgvStudents, "Id", "ID", "0");
        UiComponentFactory.ConfigureDateColumn(_dgvStudents, "NgaySinh", "Ngày sinh");
        UiComponentFactory.SetHeaderTexts(_dgvStudents, new Dictionary<string, string>
        {
            ["MaSinhVien"] = "Mã SV",
            ["HoTen"] = "Họ và tên",
            ["GioiTinh"] = "Giới tính",
            ["Cccd"] = "CCCD",
            ["SoDienThoai"] = "Điện thoại",
            ["Email"] = "Email",
            ["Khoa"] = "Khoa / Viện",
            ["Lop"] = "Lớp",
            ["QueQuan"] = "Quê quán",
            ["ChinhSach"] = "Chính sách"
        });

        var policyCount = students.Count(s => s.DienChinhSach);
        _lblSummary.Text = $"Tổng hồ sơ sinh viên: {students.Count}   •   Diện chính sách: {policyCount}";
        UiComponentFactory.ToggleEmptyState(_dgvStudents, _lblEmpty);

        if (_dgvStudents.Rows.Count == 0)
        {
            _btnUpdate.Enabled = false;
            _btnDelete.Enabled = false;
        }
    }

    private void HienThiDongDangChon()
    {
        if (_dgvStudents.CurrentRow is null)
        {
            _btnUpdate.Enabled = false;
            _btnDelete.Enabled = false;
            return;
        }

        _errorProvider.Clear();
        _selectedStudentId = Convert.ToInt32(_dgvStudents.CurrentRow.Cells["Id"].Value);
        _txtMaSv.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["MaSinhVien"].Value) ?? string.Empty;
        _txtMaSv.ReadOnly = true;
        _txtHoTen.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["HoTen"].Value) ?? string.Empty;
        _dtpNgaySinh.Value = Convert.ToDateTime(_dgvStudents.CurrentRow.Cells["NgaySinh"].Value);
        var gt = Convert.ToString(_dgvStudents.CurrentRow.Cells["GioiTinh"].Value) ?? "Nam";
        _cboGioiTinh.SelectedItem = gt.Equals("Nu", StringComparison.OrdinalIgnoreCase) ? "Nữ" : gt;
        _txtCccd.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Cccd"].Value) ?? string.Empty;
        _txtSdt.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["SoDienThoai"].Value) ?? string.Empty;
        _txtEmail.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Email"].Value) ?? string.Empty;
        _txtKhoa.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Khoa"].Value) ?? string.Empty;
        _txtLop.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Lop"].Value) ?? string.Empty;
        _txtQueQuan.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["QueQuan"].Value) ?? string.Empty;
        _chkChinhSach.Checked = Convert.ToBoolean(_dgvStudents.CurrentRow.Cells["DienChinhSach"].Value);

        _btnUpdate.Enabled = true;
        _btnDelete.Enabled = true;
    }

    private void XoaFormChiTiet()
    {
        _errorProvider.Clear();
        _selectedStudentId = null;
        _txtMaSv.ReadOnly = false;
        _txtMaSv.Clear();
        _txtHoTen.Clear();
        _dtpNgaySinh.Value = new DateTime(2004, 1, 1);
        _cboGioiTinh.SelectedIndex = 0;
        _txtCccd.Clear();
        _txtSdt.Clear();
        _txtEmail.Clear();
        _txtKhoa.Clear();
        _txtLop.Clear();
        _txtQueQuan.Clear();
        _chkChinhSach.Checked = false;
        _btnUpdate.Enabled = false;
        _btnDelete.Enabled = false;
        _dgvStudents.ClearSelection();
        _txtMaSv.Focus();
    }

    private bool ValidateStudentForm(bool isCreate)
    {
        _errorProvider.Clear();
        var valid = true;

        if (isCreate && string.IsNullOrWhiteSpace(_txtMaSv.Text))
        {
            _errorProvider.SetError(_txtMaSv, "Vui lòng nhập mã sinh viên.");
            valid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtHoTen.Text))
        {
            _errorProvider.SetError(_txtHoTen, "Vui lòng nhập họ và tên sinh viên.");
            valid = false;
        }

        var cccd = _txtCccd.Text.Trim();
        if (string.IsNullOrWhiteSpace(cccd) || cccd.Length < 9 || !cccd.All(char.IsDigit))
        {
            _errorProvider.SetError(_txtCccd, "Số CCCD/CMND phải là chuỗi số hợp lệ (9–12 chữ số).");
            valid = false;
        }

        if (!string.IsNullOrWhiteSpace(_txtEmail.Text) && !_txtEmail.Text.Contains('@'))
        {
            _errorProvider.SetError(_txtEmail, "Định dạng email không hợp lệ.");
            valid = false;
        }

        return valid;
    }

    private void ThemSinhVien()
    {
        if (!ValidateStudentForm(isCreate: true))
            return;

        try
        {
            _studentService.CreateStudent(
                _txtMaSv.Text, _txtHoTen.Text, _dtpNgaySinh.Value.Date,
                _cboGioiTinh.SelectedItem?.ToString() ?? "Nam", _txtCccd.Text,
                _txtSdt.Text, _txtEmail.Text, _txtKhoa.Text, _txtLop.Text, _txtQueQuan.Text, _chkChinhSach.Checked);

            MessageBox.Show("Thêm hồ sơ sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaFormChiTiet();
            TaiDanhSachSinhVien();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CapNhatSinhVien()
    {
        if (!_selectedStudentId.HasValue || !ValidateStudentForm(isCreate: false))
            return;

        try
        {
            _studentService.UpdateStudent(
                _selectedStudentId.Value, _txtHoTen.Text, _dtpNgaySinh.Value.Date,
                _cboGioiTinh.SelectedItem?.ToString() ?? "Nam", _txtCccd.Text,
                _txtSdt.Text, _txtEmail.Text, _txtKhoa.Text, _txtLop.Text, _txtQueQuan.Text, _chkChinhSach.Checked);

            MessageBox.Show("Cập nhật hồ sơ sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachSinhVien();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void XoaSinhVien()
    {
        if (!_selectedStudentId.HasValue)
            return;

        if (MessageBox.Show("Bạn có chắc muốn xóa hồ sơ sinh viên đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _studentService.DeleteStudent(_selectedStudentId.Value);
            MessageBox.Show("Xóa hồ sơ sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            XoaFormChiTiet();
            TaiDanhSachSinhVien();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private TextBox AddField(Panel parent, string labelText, ref int y, string placeholder = "")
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
            Width = 304,
            PlaceholderText = placeholder
        };
        tb.TextChanged += (_, _) => _errorProvider.SetError(tb, string.Empty);
        parent.Controls.Add(tb);
        y += 50;
        return tb;
    }
}
