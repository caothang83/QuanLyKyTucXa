using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form quản lý danh mục dịch vụ và biểu giá (TV2 - frm013).
/// </summary>
public class frm013_dm_dich_vu_bieu_gia : Form
{
    private readonly ServiceCatalogService _serviceCatalogService;
    private int? _selectedId;

    private TextBox _txtSearch = null!;
    private CheckBox _chkOnlyActive = null!;
    private Button _btnSearch = null!;
    private DataGridView _dgvDichVu = null!;

    private TextBox _txtMaDichVu = null!;
    private TextBox _txtTenDichVu = null!;
    private TextBox _txtDonViTinh = null!;
    private NumericUpDown _numDonGia = null!;
    private CheckBox _chkBatBuoc = null!;
    private CheckBox _chkDangApDung = null!;

    private Button _btnAdd = null!;
    private Button _btnUpdate = null!;
    private Button _btnDelete = null!;
    private Button _btnReset = null!;

    public frm013_dm_dich_vu_bieu_gia(ServiceCatalogService serviceCatalogService)
    {
        _serviceCatalogService = serviceCatalogService ?? throw new ArgumentNullException(nameof(serviceCatalogService));
        InitializeLayout();
        Load += (_, _) => LoadData();
    }

    private void InitializeLayout()
    {
        Text = "Danh mục Dịch vụ & Biểu giá";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Padding = new Padding(12);

        // 1. Thanh tìm kiếm (Top)
        var filterPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 10)
        };

        var lblSearch = new Label { Text = "Tìm kiếm:", AutoSize = true, Location = new Point(12, 16) };
        _txtSearch = new TextBox { Location = new Point(84, 12), Width = 260, PlaceholderText = "Nhập mã, tên dịch vụ hoặc đơn vị tính..." };
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadData();
            }
        };

        _chkOnlyActive = new CheckBox { Text = "Chỉ hiện đang áp dụng", AutoSize = true, Location = new Point(360, 15) };
        _chkOnlyActive.CheckedChanged += (_, _) => LoadData();

        _btnSearch = new Button
        {
            Text = "Tìm kiếm",
            Location = new Point(540, 10),
            Size = new Size(96, 30),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnSearch.FlatAppearance.BorderSize = 0;
        _btnSearch.Click += (_, _) => LoadData();

        filterPanel.Controls.AddRange(new Control[] { lblSearch, _txtSearch, _chkOnlyActive, _btnSearch });

        // 2. Khu vực nhập liệu (Bottom)
        var editorGroup = new GroupBox
        {
            Text = "Thông tin dịch vụ & đơn giá",
            Dock = DockStyle.Bottom,
            Height = 190,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var lblMa = new Label { Text = "Mã dịch vụ (*):", AutoSize = true, Location = new Point(18, 34) };
        _txtMaDichVu = new TextBox { Location = new Point(130, 30), Width = 180, CharacterCasing = CharacterCasing.Upper, MaxLength = 20 };

        var lblTen = new Label { Text = "Tên dịch vụ (*):", AutoSize = true, Location = new Point(340, 34) };
        _txtTenDichVu = new TextBox { Location = new Point(452, 30), Width = 280, MaxLength = 120 };

        var lblDvt = new Label { Text = "Đơn vị tính (*):", AutoSize = true, Location = new Point(18, 74) };
        _txtDonViTinh = new TextBox { Location = new Point(130, 70), Width = 180, MaxLength = 30, PlaceholderText = "kWh, m3, tháng..." };

        var lblDonGia = new Label { Text = "Đơn giá (VNĐ):", AutoSize = true, Location = new Point(340, 74) };
        _numDonGia = new NumericUpDown
        {
            Location = new Point(452, 70),
            Width = 180,
            Minimum = 0,
            Maximum = 100_000_000,
            Increment = 500,
            ThousandsSeparator = true,
            DecimalPlaces = 0
        };

        _chkBatBuoc = new CheckBox { Text = "Dịch vụ bắt buộc", AutoSize = true, Location = new Point(130, 112) };
        _chkDangApDung = new CheckBox { Text = "Đang áp dụng", AutoSize = true, Checked = true, Location = new Point(300, 112) };

        _btnAdd = CreateActionButton("Thêm mới", new Point(130, 144), Color.FromArgb(22, 163, 74));
        _btnAdd.Click += (_, _) => HandleAdd();

        _btnUpdate = CreateActionButton("Cập nhật", new Point(242, 144), Color.FromArgb(37, 99, 235));
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => HandleUpdate();

        _btnDelete = CreateActionButton("Xóa", new Point(354, 144), Color.FromArgb(220, 38, 38));
        _btnDelete.Enabled = false;
        _btnDelete.Click += (_, _) => HandleDelete();

        _btnReset = CreateActionButton("Làm mới", new Point(466, 144), Color.FromArgb(100, 116, 139));
        _btnReset.Click += (_, _) => ResetForm();

        editorGroup.Controls.AddRange(new Control[]
        {
            lblMa, _txtMaDichVu, lblTen, _txtTenDichVu,
            lblDvt, _txtDonViTinh, lblDonGia, _numDonGia,
            _chkBatBuoc, _chkDangApDung,
            _btnAdd, _btnUpdate, _btnDelete, _btnReset
        });

        // 3. DataGridView danh sách dịch vụ (Fill)
        _dgvDichVu = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            ScrollBars = ScrollBars.Both,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        _dgvDichVu.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        _dgvDichVu.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", FillWeight = 8, MinimumWidth = 50 },
            new DataGridViewTextBoxColumn { Name = "MaDichVu", HeaderText = "Mã dịch vụ", DataPropertyName = "MaDichVu", FillWeight = 16, MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "TenDichVu", HeaderText = "Tên dịch vụ", DataPropertyName = "TenDichVu", FillWeight = 32, MinimumWidth = 140 },
            new DataGridViewTextBoxColumn { Name = "DonViTinh", HeaderText = "Đơn vị tính", DataPropertyName = "DonViTinh", FillWeight = 14, MinimumWidth = 90 },
            new DataGridViewTextBoxColumn
            {
                Name = "DonGia",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = "DonGia",
                FillWeight = 16,
                MinimumWidth = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewCheckBoxColumn { Name = "LaDichVuBatBuoc", HeaderText = "Bắt buộc", DataPropertyName = "LaDichVuBatBuoc", FillWeight = 10, MinimumWidth = 80 },
            new DataGridViewCheckBoxColumn { Name = "DangApDung", HeaderText = "Đang áp dụng", DataPropertyName = "DangApDung", FillWeight = 12, MinimumWidth = 95 }
        );
        _dgvDichVu.SelectionChanged += (_, _) => BindSelectedRow();

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 10) };
        gridContainer.Controls.Add(_dgvDichVu);

        Controls.Add(gridContainer);
        Controls.Add(editorGroup);
        Controls.Add(filterPanel);
    }

    private void LoadData()
    {
        try
        {
            var data = _serviceCatalogService.Search(_txtSearch.Text, _chkOnlyActive.Checked);
            _dgvDichVu.DataSource = data.ToList();
            ResetForm();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void BindSelectedRow()
    {
        if (_dgvDichVu.CurrentRow?.DataBoundItem is not DichVu item)
            return;

        _selectedId = item.Id;
        _txtMaDichVu.Text = item.MaDichVu;
        _txtMaDichVu.ReadOnly = true;
        _txtTenDichVu.Text = item.TenDichVu;
        _txtDonViTinh.Text = item.DonViTinh;
        _numDonGia.Value = Math.Clamp(item.DonGia, _numDonGia.Minimum, _numDonGia.Maximum);
        _chkBatBuoc.Checked = item.LaDichVuBatBuoc;
        _chkDangApDung.Checked = item.DangApDung;

        _btnUpdate.Enabled = true;
        _btnDelete.Enabled = true;
    }

    private void HandleAdd()
    {
        if (!ValidateUiInput(requireCode: true))
            return;

        try
        {
            _serviceCatalogService.Create(
                _txtMaDichVu.Text,
                _txtTenDichVu.Text,
                _txtDonViTinh.Text,
                _numDonGia.Value,
                _chkBatBuoc.Checked,
                _chkDangApDung.Checked);

            MessageBox.Show("Thêm dịch vụ mới thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleUpdate()
    {
        if (_selectedId is null || !ValidateUiInput(requireCode: false))
            return;

        try
        {
            _serviceCatalogService.Update(
                _selectedId.Value,
                _txtTenDichVu.Text,
                _txtDonViTinh.Text,
                _numDonGia.Value,
                _chkBatBuoc.Checked,
                _chkDangApDung.Checked);

            MessageBox.Show("Cập nhật dịch vụ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleDelete()
    {
        if (_selectedId is null)
            return;

        var confirm = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa dịch vụ '{_txtMaDichVu.Text}' không?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _serviceCatalogService.Delete(_selectedId.Value);
            MessageBox.Show("Xóa dịch vụ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private bool ValidateUiInput(bool requireCode)
    {
        if (requireCode && string.IsNullOrWhiteSpace(_txtMaDichVu.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã dịch vụ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtMaDichVu.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtTenDichVu.Text))
        {
            MessageBox.Show("Vui lòng nhập Tên dịch vụ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTenDichVu.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(_txtDonViTinh.Text))
        {
            MessageBox.Show("Vui lòng nhập Đơn vị tính.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtDonViTinh.Focus();
            return false;
        }

        return true;
    }

    private void ResetForm()
    {
        _selectedId = null;
        _txtMaDichVu.ReadOnly = false;
        _txtMaDichVu.Clear();
        _txtTenDichVu.Clear();
        _txtDonViTinh.Clear();
        _numDonGia.Value = 0;
        _chkBatBuoc.Checked = false;
        _chkDangApDung.Checked = true;
        _btnUpdate.Enabled = false;
        _btnDelete.Enabled = false;
        _dgvDichVu.ClearSelection();
    }

    private static Button CreateActionButton(string text, Point location, Color backColor)
    {
        var btn = new Button
        {
            Text = text,
            Location = location,
            Size = new Size(102, 32),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }
}
