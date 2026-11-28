using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form Danh mục quản lý hồ sơ Sinh viên với bộ lọc đa tiêu chí và Validation 2 lớp.
/// </summary>
public class frm012_dm_sinh_vien : Form
{
    private readonly StudentService _studentService;
    private int? _selectedStudentId;

    // Filter controls
    private TextBox _txtKeyword = null!;
    private TextBox _txtFilterKhoa = null!;
    private ComboBox _cboFilterGioiTinh = null!;
    private ComboBox _cboFilterChinhSach = null!;
    private DataGridView _dgvStudents = null!;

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

    public frm012_dm_sinh_vien(StudentService studentService)
    {
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        InitializeLayout();
        Load += (_, _) => TaiDanhSachSinhVien();
    }

    private void InitializeLayout()
    {
        Text = "Quản lý hồ sơ Sinh viên";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // 1. Filter Bar
        var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White, Padding = new Padding(10) };
        pnlFilter.Controls.Add(new Label { Text = "Từ khóa:", Location = new Point(10, 15), AutoSize = true });
        _txtKeyword = new TextBox { Location = new Point(72, 12), Width = 175 };

        pnlFilter.Controls.Add(new Label { Text = "Khoa:", Location = new Point(258, 15), AutoSize = true });
        _txtFilterKhoa = new TextBox { Location = new Point(302, 12), Width = 120 };

        pnlFilter.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(432, 15), AutoSize = true });
        _cboFilterGioiTinh = new ComboBox { Location = new Point(496, 12), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboFilterGioiTinh.Items.AddRange(new object[] { "-- Tất cả --", "Nam", "Nữ" });
        _cboFilterGioiTinh.SelectedIndex = 0;

        pnlFilter.Controls.Add(new Label { Text = "Chính sách:", Location = new Point(596, 15), AutoSize = true });
        _cboFilterChinhSach = new ComboBox { Location = new Point(674, 12), Width = 105, DropDownStyle = ComboBoxStyle.DropDownList };
        _cboFilterChinhSach.Items.AddRange(new object[] { "-- Tất cả --", "Có", "Không" });
        _cboFilterChinhSach.SelectedIndex = 0;

        var btnFilter = CreateButton("Lọc", new Point(788, 11), 65, Color.FromArgb(30, 58, 138));
        btnFilter.Click += (_, _) => TaiDanhSachSinhVien();
        var btnClear = CreateButton("Xóa lọc", new Point(860, 11), 75, Color.FromArgb(107, 114, 128));
        btnClear.Click += (_, _) =>
        {
            _txtKeyword.Clear();
            _txtFilterKhoa.Clear();
            _cboFilterGioiTinh.SelectedIndex = 0;
            _cboFilterChinhSach.SelectedIndex = 0;
            TaiDanhSachSinhVien();
        };

        pnlFilter.Controls.AddRange(new Control[]
        {
            _txtKeyword, _txtFilterKhoa, _cboFilterGioiTinh, _cboFilterChinhSach, btnFilter, btnClear
        });

        // 2. Detail Panel (Right)
        var pnlDetail = new Panel { Dock = DockStyle.Right, Width = 350, BackColor = Color.White, AutoScroll = true, Padding = new Padding(14) };
        pnlDetail.Controls.Add(new Label
        {
            Text = "THÔNG TIN SINH VIÊN",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(14, 12),
            AutoSize = true
        });

        int y = 42;
        _txtMaSv = AddField(pnlDetail, "Mã sinh viên (*):", ref y);
        _txtHoTen = AddField(pnlDetail, "Họ và tên (*):", ref y);

        pnlDetail.Controls.Add(new Label { Text = "Ngày sinh (*):", Location = new Point(14, y), AutoSize = true });
        _dtpNgaySinh = new DateTimePicker
        {
            Location = new Point(14, y + 20),
            Width = 155,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = new DateTime(2004, 1, 1)
        };
        pnlDetail.Controls.Add(_dtpNgaySinh);

        pnlDetail.Controls.Add(new Label { Text = "Giới tính (*):", Location = new Point(182, y), AutoSize = true });
        _cboGioiTinh = new ComboBox
        {
            Location = new Point(182, y + 20),
            Width = 138,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
        _cboGioiTinh.SelectedIndex = 0;
        pnlDetail.Controls.Add(_cboGioiTinh);
        y += 52;

        _txtCccd = AddField(pnlDetail, "Số CCCD (*):", ref y);
        _txtSdt = AddField(pnlDetail, "Số điện thoại:", ref y);
        _txtEmail = AddField(pnlDetail, "Email:", ref y);
        _txtKhoa = AddField(pnlDetail, "Khoa / Viện:", ref y);
        _txtLop = AddField(pnlDetail, "Lớp:", ref y);
        _txtQueQuan = AddField(pnlDetail, "Quê quán:", ref y);

        _chkChinhSach = new CheckBox
        {
            Text = "Sinh viên diện chính sách (miễn giảm)",
            Location = new Point(14, y),
            AutoSize = true
        };
        pnlDetail.Controls.Add(_chkChinhSach);
        y += 32;

        var btnNew = CreateButton("Làm mới", new Point(14, y), 74, Color.FromArgb(107, 114, 128));
        btnNew.Click += (_, _) => XoaFormChiTiet();
        var btnAdd = CreateButton("Thêm", new Point(94, y), 74, Color.FromArgb(22, 163, 74));
        btnAdd.Click += (_, _) => ThemSinhVien();
        var btnUpdate = CreateButton("Cập nhật", new Point(174, y), 78, Color.FromArgb(30, 58, 138));
        btnUpdate.Click += (_, _) => CapNhatSinhVien();
        var btnDelete = CreateButton("Xóa", new Point(258, y), 62, Color.FromArgb(220, 38, 38));
        btnDelete.Click += (_, _) => XoaSinhVien();

        pnlDetail.Controls.AddRange(new Control[] { btnNew, btnAdd, btnUpdate, btnDelete });

        // 3. DataGridView
        _dgvStudents = new DataGridView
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
        _dgvStudents.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        _dgvStudents.SelectionChanged += (_, _) => HienThiDongDangChon();

        Controls.Add(_dgvStudents);
        Controls.Add(pnlDetail);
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
            NgaySinh = s.NgaySinh.ToString("dd/MM/yyyy"),
            s.GioiTinh,
            s.Cccd,
            s.SoDienThoai,
            s.Email,
            s.Khoa,
            s.Lop,
            s.QueQuan,
            ChinhSach = s.DienChinhSach ? "Có" : "Không",
            s.DienChinhSach,
            NgaySinhRaw = s.NgaySinh
        }).ToList();

        if (_dgvStudents.Columns["DienChinhSach"] is not null) _dgvStudents.Columns["DienChinhSach"].Visible = false;
        if (_dgvStudents.Columns["NgaySinhRaw"] is not null) _dgvStudents.Columns["NgaySinhRaw"].Visible = false;

        DinhDangCotSinhVien();
    }

    private void DinhDangCotSinhVien()
    {
        var headers = new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["MaSinhVien"] = "Mã SV",
            ["HoTen"] = "Họ và tên",
            ["NgaySinh"] = "Ngày sinh",
            ["GioiTinh"] = "Giới tính",
            ["Cccd"] = "CCCD",
            ["SoDienThoai"] = "Điện thoại",
            ["Email"] = "Email",
            ["Khoa"] = "Khoa / Viện",
            ["Lop"] = "Lớp",
            ["QueQuan"] = "Quê quán",
            ["ChinhSach"] = "Chính sách"
        };

        foreach (var (colName, headerText) in headers)
        {
            if (_dgvStudents.Columns[colName] is DataGridViewColumn col)
                col.HeaderText = headerText;
        }
    }

    private void HienThiDongDangChon()
    {
        if (_dgvStudents.CurrentRow is null)
            return;

        _selectedStudentId = Convert.ToInt32(_dgvStudents.CurrentRow.Cells["Id"].Value);
        _txtMaSv.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["MaSinhVien"].Value) ?? string.Empty;
        _txtMaSv.ReadOnly = true;
        _txtHoTen.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["HoTen"].Value) ?? string.Empty;
        _dtpNgaySinh.Value = Convert.ToDateTime(_dgvStudents.CurrentRow.Cells["NgaySinhRaw"].Value);
        var gt = Convert.ToString(_dgvStudents.CurrentRow.Cells["GioiTinh"].Value) ?? "Nam";
        _cboGioiTinh.SelectedItem = gt.Equals("Nu", StringComparison.OrdinalIgnoreCase) ? "Nữ" : gt;
        _txtCccd.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Cccd"].Value) ?? string.Empty;
        _txtSdt.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["SoDienThoai"].Value) ?? string.Empty;
        _txtEmail.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Email"].Value) ?? string.Empty;
        _txtKhoa.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Khoa"].Value) ?? string.Empty;
        _txtLop.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["Lop"].Value) ?? string.Empty;
        _txtQueQuan.Text = Convert.ToString(_dgvStudents.CurrentRow.Cells["QueQuan"].Value) ?? string.Empty;
        _chkChinhSach.Checked = Convert.ToBoolean(_dgvStudents.CurrentRow.Cells["DienChinhSach"].Value);
    }

    private void XoaFormChiTiet()
    {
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
        _txtMaSv.Focus();
    }

    private void ThemSinhVien()
    {
        if (string.IsNullOrWhiteSpace(_txtMaSv.Text) || string.IsNullOrWhiteSpace(_txtHoTen.Text) || string.IsNullOrWhiteSpace(_txtCccd.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Mã sinh viên, Họ tên và CCCD.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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
        if (!_selectedStudentId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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

    private static TextBox AddField(Panel parent, string labelText, ref int y)
    {
        parent.Controls.Add(new Label { Text = labelText, Location = new Point(14, y), AutoSize = true });
        var tb = new TextBox { Location = new Point(14, y + 20), Width = 306 };
        parent.Controls.Add(tb);
        y += 50;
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
