using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.DanhMuc;

/// <summary>
/// Form quản lý danh mục dịch vụ và biểu giá (TV2 - frm013), chuẩn hóa theo Design System.
/// </summary>
public class frm013_dm_dich_vu_bieu_gia : Form
{
    private readonly ServiceCatalogService _serviceCatalogService;
    private int? _selectedId;

    private ErrorProvider _errorProvider = null!;
    private TextBox _txtSearch = null!;
    private CheckBox _chkOnlyActive = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvDichVu = null!;
    private Label _lblEmpty = null!;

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
        UiComponentFactory.ApplyFormDefaults(this, "Danh mục Dịch vụ & Biểu giá");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Thanh lọc FlowLayoutPanel (Top)
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        var lblSearch = UiComponentFactory.CreateFilterLabel("Tìm kiếm:");
        _txtSearch = new TextBox
        {
            Width = 250,
            PlaceholderText = "Mã, tên dịch vụ hoặc đơn vị tính...",
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadData();
            }
        };

        _chkOnlyActive = new CheckBox
        {
            Text = "Chỉ hiện đang áp dụng",
            AutoSize = true,
            Margin = new Padding(DesignTokens.Space2, DesignTokens.Space2 + 3, DesignTokens.Space2, DesignTokens.Space2)
        };
        _chkOnlyActive.CheckedChanged += (_, _) => LoadData();

        var btnSearch = UiComponentFactory.CreateSecondaryButton("Lọc", 80, DesignTokens.ButtonHeightSm);
        btnSearch.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnSearch.Click += (_, _) => LoadData();

        var btnClearFilter = UiComponentFactory.CreateSecondaryButton("Xóa lọc", 86, DesignTokens.ButtonHeightSm);
        btnClearFilter.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnClearFilter.Click += (_, _) =>
        {
            _txtSearch.Clear();
            _chkOnlyActive.Checked = false;
            LoadData();
        };

        filterBar.Controls.AddRange(new Control[] { lblSearch, _txtSearch, _chkOnlyActive, btnSearch, btnClearFilter });

        // 2. Summary Banner
        var summaryBanner = UiComponentFactory.CreateSummaryBanner(out _lblSummary);

        // 3. Khu vực nhập liệu Card (Bottom)
        var editorCard = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        editorCard.Dock = DockStyle.Bottom;
        editorCard.Height = 204;

        var lblHeader = UiComponentFactory.CreateSectionHeader("Thông tin dịch vụ & đơn giá");
        var formBody = new Panel { Dock = DockStyle.Fill };

        var lblMa = new Label { Text = "Mã dịch vụ (*):", AutoSize = true, Location = new Point(4, 14), ForeColor = DesignTokens.TextSecondary };
        _txtMaDichVu = new TextBox { Location = new Point(116, 10), Width = 180, CharacterCasing = CharacterCasing.Upper, MaxLength = 20 };
        _txtMaDichVu.TextChanged += (_, _) => _errorProvider.SetError(_txtMaDichVu, string.Empty);

        var lblTen = new Label { Text = "Tên dịch vụ (*):", AutoSize = true, Location = new Point(328, 14), ForeColor = DesignTokens.TextSecondary };
        _txtTenDichVu = new TextBox { Location = new Point(440, 10), Width = 280, MaxLength = 120 };
        _txtTenDichVu.TextChanged += (_, _) => _errorProvider.SetError(_txtTenDichVu, string.Empty);

        var lblDvt = new Label { Text = "Đơn vị tính (*):", AutoSize = true, Location = new Point(4, 54), ForeColor = DesignTokens.TextSecondary };
        _txtDonViTinh = new TextBox { Location = new Point(116, 50), Width = 180, MaxLength = 30, PlaceholderText = "kWh, m3, Tháng..." };
        _txtDonViTinh.TextChanged += (_, _) => _errorProvider.SetError(_txtDonViTinh, string.Empty);

        var lblDonGia = new Label { Text = "Đơn giá (VNĐ):", AutoSize = true, Location = new Point(328, 54), ForeColor = DesignTokens.TextSecondary };
        _numDonGia = new NumericUpDown
        {
            Location = new Point(440, 50),
            Width = 180,
            Minimum = 0,
            Maximum = 100_000_000,
            Increment = 500,
            ThousandsSeparator = true,
            DecimalPlaces = 0
        };

        _chkBatBuoc = new CheckBox { Text = "Dịch vụ bắt buộc", AutoSize = true, Location = new Point(116, 88) };
        _chkDangApDung = new CheckBox { Text = "Đang áp dụng", AutoSize = true, Checked = true, Location = new Point(286, 88) };

        _btnAdd = UiComponentFactory.CreatePrimaryButton("Thêm mới", 110);
        _btnAdd.Location = new Point(116, 118);
        _btnAdd.Click += (_, _) => HandleAdd();

        _btnUpdate = UiComponentFactory.CreateSecondaryButton("Cập nhật", 104);
        _btnUpdate.Location = new Point(236, 118);
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => HandleUpdate();

        _btnDelete = UiComponentFactory.CreateDangerOutlineButton("Xóa", 92);
        _btnDelete.Location = new Point(350, 118);
        _btnDelete.Enabled = false;
        _btnDelete.Click += (_, _) => HandleDelete();

        _btnReset = UiComponentFactory.CreateSecondaryButton("Làm mới", 96);
        _btnReset.Location = new Point(452, 118);
        _btnReset.Click += (_, _) => ResetForm();

        formBody.Controls.AddRange(new Control[]
        {
            lblMa, _txtMaDichVu, lblTen, _txtTenDichVu,
            lblDvt, _txtDonViTinh, lblDonGia, _numDonGia,
            _chkBatBuoc, _chkDangApDung,
            _btnAdd, _btnUpdate, _btnDelete, _btnReset
        });
        editorCard.Controls.Add(formBody);
        editorCard.Controls.Add(lblHeader);

        // 4. DataGridView danh sách dịch vụ (Fill)
        _dgvDichVu = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.Fill);
        _dgvDichVu.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", FillWeight = 8, MinimumWidth = 50 },
            new DataGridViewTextBoxColumn { Name = "MaDichVu", HeaderText = "Mã dịch vụ", DataPropertyName = "MaDichVu", FillWeight = 16, MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { Name = "TenDichVu", HeaderText = "Tên dịch vụ", DataPropertyName = "TenDichVu", FillWeight = 32, MinimumWidth = 140 },
            new DataGridViewTextBoxColumn { Name = "DonViTinh", HeaderText = "Đơn vị tính", DataPropertyName = "DonViTinh", FillWeight = 14, MinimumWidth = 90 },
            new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn giá (VNĐ)", DataPropertyName = "DonGia", FillWeight = 16, MinimumWidth = 110 },
            new DataGridViewCheckBoxColumn { Name = "LaDichVuBatBuoc", HeaderText = "Bắt buộc", DataPropertyName = "LaDichVuBatBuoc", FillWeight = 10, MinimumWidth = 80 },
            new DataGridViewCheckBoxColumn { Name = "DangApDung", HeaderText = "Đang áp dụng", DataPropertyName = "DangApDung", FillWeight = 12, MinimumWidth = 95 }
        );
        UiComponentFactory.ConfigureMoneyColumn(_dgvDichVu, "DonGia", "Đơn giá (VNĐ)");
        _dgvDichVu.SelectionChanged += (_, _) => BindSelectedRow();

        var gridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Controls.Add(_dgvDichVu);
        _lblEmpty = UiComponentFactory.CreateEmptyStateOverlay(gridCard, "Chưa có dịch vụ nào phù hợp với bộ lọc.");

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2) };
        gridContainer.Controls.Add(gridCard);

        Controls.Add(gridContainer);
        Controls.Add(editorCard);
        Controls.Add(summaryBanner);
        Controls.Add(filterBar);
    }

    private void LoadData()
    {
        try
        {
            var data = _serviceCatalogService.Search(_txtSearch.Text, _chkOnlyActive.Checked);
            _dgvDichVu.DataSource = data.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvDichVu, _lblEmpty);
            _lblSummary.Text = $"Tổng số dịch vụ: {data.Count} (Đang áp dụng: {data.Count(d => d.DangApDung)} | Bắt buộc: {data.Count(d => d.LaDichVuBatBuoc)})";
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

        _errorProvider.Clear();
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
        _errorProvider.Clear();
        var valid = true;

        if (requireCode && string.IsNullOrWhiteSpace(_txtMaDichVu.Text))
        {
            _errorProvider.SetError(_txtMaDichVu, "Vui lòng nhập Mã dịch vụ.");
            valid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtTenDichVu.Text))
        {
            _errorProvider.SetError(_txtTenDichVu, "Vui lòng nhập Tên dịch vụ.");
            valid = false;
        }

        if (string.IsNullOrWhiteSpace(_txtDonViTinh.Text))
        {
            _errorProvider.SetError(_txtDonViTinh, "Vui lòng nhập Đơn vị tính.");
            valid = false;
        }

        return valid;
    }

    private void ResetForm()
    {
        _errorProvider.Clear();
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

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }
}
