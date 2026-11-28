using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Master-Detail chốt chỉ số điện nước theo kỳ (TV2 - frm022).
/// </summary>
public class frm022_nv_chot_dien_nuoc : Form
{
    private const decimal DefaultElectricityPrice = 3_500m;
    private const decimal DefaultWaterPrice = 15_000m;

    private readonly UtilityMeterService _utilityMeterService;
    private readonly ServiceCatalogService _serviceCatalogService;

    private int? _selectedId;
    private decimal _donGiaDien = DefaultElectricityPrice;
    private decimal _donGiaNuoc = DefaultWaterPrice;

    // Master filter controls
    private NumericUpDown _numThang = null!;
    private NumericUpDown _numNam = null!;
    private NumericUpDown _numToaNhaId = null!;
    private CheckBox _chkLocToaNha = null!;
    private Button _btnLoad = null!;
    private DataGridView _dgvChiSo = null!;

    // Detail editor controls
    private NumericUpDown _numPhongId = null!;
    private Button _btnLayKyTruoc = null!;
    private NumericUpDown _numDienCu = null!;
    private NumericUpDown _numDienMoi = null!;
    private NumericUpDown _numNuocCu = null!;
    private NumericUpDown _numNuocMoi = null!;
    private NumericUpDown _numNguoiChotId = null!;

    private Label _lblDienTieuThu = null!;
    private Label _lblNuocTieuThu = null!;
    private Label _lblUocTinhThanhTien = null!;

    private Button _btnRecord = null!;
    private Button _btnUpdate = null!;
    private Button _btnReset = null!;

    public frm022_nv_chot_dien_nuoc(
        UtilityMeterService utilityMeterService,
        ServiceCatalogService serviceCatalogService)
    {
        _utilityMeterService = utilityMeterService ?? throw new ArgumentNullException(nameof(utilityMeterService));
        _serviceCatalogService = serviceCatalogService ?? throw new ArgumentNullException(nameof(serviceCatalogService));

        InitializeLayout();
        Load += (_, _) =>
        {
            LoadUnitPrices();
            LoadPeriodData();
        };
    }

    private void InitializeLayout()
    {
        Text = "Chốt chỉ số điện nước theo kỳ";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Padding = new Padding(12);

        // 1. Thanh lọc Master (Top)
        var filterPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 10)
        };

        var lblThang = new Label { Text = "Tháng:", AutoSize = true, Location = new Point(12, 17) };
        _numThang = new NumericUpDown
        {
            Location = new Point(66, 13),
            Width = 60,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month
        };

        var lblNam = new Label { Text = "Năm:", AutoSize = true, Location = new Point(142, 17) };
        _numNam = new NumericUpDown
        {
            Location = new Point(186, 13),
            Width = 80,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year
        };

        _chkLocToaNha = new CheckBox { Text = "Lọc theo Tòa nhà ID:", AutoSize = true, Location = new Point(286, 16) };
        _numToaNhaId = new NumericUpDown
        {
            Location = new Point(440, 13),
            Width = 70,
            Minimum = 1,
            Maximum = 1000,
            Value = 1,
            Enabled = false
        };
        _chkLocToaNha.CheckedChanged += (_, _) => _numToaNhaId.Enabled = _chkLocToaNha.Checked;

        _btnLoad = CreateActionButton("Tải kỳ chốt", new Point(528, 11), Color.FromArgb(37, 99, 235), 110);
        _btnLoad.Click += (_, _) => LoadPeriodData();

        filterPanel.Controls.AddRange(new Control[]
        {
            lblThang, _numThang, lblNam, _numNam,
            _chkLocToaNha, _numToaNhaId, _btnLoad
        });

        // 2. Khu vực nhập Detail (Bottom)
        var detailGroup = new GroupBox
        {
            Text = "Chi tiết chốt chỉ số điện nước (Tự tính tiêu thụ & ước tính thành tiền)",
            Dock = DockStyle.Bottom,
            Height = 235,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        var lblPhongId = new Label { Text = "Phòng ID (*):", AutoSize = true, Location = new Point(18, 34) };
        _numPhongId = new NumericUpDown { Location = new Point(128, 30), Width = 110, Minimum = 1, Maximum = 100_000, Value = 1 };

        _btnLayKyTruoc = CreateActionButton("Lấy chỉ số kỳ trước", new Point(250, 28), Color.FromArgb(14, 116, 144), 155);
        _btnLayKyTruoc.Click += (_, _) => LoadPreviousReading();

        var lblNguoiChot = new Label { Text = "Người chốt ID:", AutoSize = true, Location = new Point(430, 34) };
        _numNguoiChotId = new NumericUpDown { Location = new Point(536, 30), Width = 90, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblDienCu = new Label { Text = "Điện cũ (kWh):", AutoSize = true, Location = new Point(18, 76) };
        _numDienCu = CreateMeterInput(new Point(128, 72));

        var lblDienMoi = new Label { Text = "Điện mới (kWh):", AutoSize = true, Location = new Point(270, 76) };
        _numDienMoi = CreateMeterInput(new Point(386, 72));

        var lblNuocCu = new Label { Text = "Nước cũ (m3):", AutoSize = true, Location = new Point(18, 116) };
        _numNuocCu = CreateMeterInput(new Point(128, 112));

        var lblNuocMoi = new Label { Text = "Nước mới (m3):", AutoSize = true, Location = new Point(270, 116) };
        _numNuocMoi = CreateMeterInput(new Point(386, 112));

        // Panel tóm tắt tính toán động bên phải
        var summaryPanel = new Panel
        {
            Location = new Point(536, 70),
            Size = new Size(340, 100),
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10)
        };
        _lblDienTieuThu = new Label { Text = "Điện tiêu thụ: 0 kWh", AutoSize = true, Location = new Point(10, 10) };
        _lblNuocTieuThu = new Label { Text = "Nước tiêu thụ: 0 m3", AutoSize = true, Location = new Point(10, 36) };
        _lblUocTinhThanhTien = new Label
        {
            Text = "Ước tính thành tiền: 0 VNĐ",
            AutoSize = true,
            Location = new Point(10, 64),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };
        summaryPanel.Controls.AddRange(new Control[] { _lblDienTieuThu, _lblNuocTieuThu, _lblUocTinhThanhTien });

        _btnRecord = CreateActionButton("Chốt chỉ số mới", new Point(128, 178), Color.FromArgb(22, 163, 74), 135);
        _btnRecord.Click += (_, _) => HandleRecord();

        _btnUpdate = CreateActionButton("Cập nhật chỉ số", new Point(275, 178), Color.FromArgb(37, 99, 235), 135);
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => HandleUpdate();

        _btnReset = CreateActionButton("Làm mới", new Point(422, 178), Color.FromArgb(100, 116, 139), 100);
        _btnReset.Click += (_, _) => ResetDetail();

        detailGroup.Controls.AddRange(new Control[]
        {
            lblPhongId, _numPhongId, _btnLayKyTruoc, lblNguoiChot, _numNguoiChotId,
            lblDienCu, _numDienCu, lblDienMoi, _numDienMoi,
            lblNuocCu, _numNuocCu, lblNuocMoi, _numNuocMoi,
            summaryPanel, _btnRecord, _btnUpdate, _btnReset
        });

        // 3. Bảng Master danh sách bản ghi chốt trong kỳ (10 cột -> DisplayedCells + MinimumWidth + cuộn ngang)
        _dgvChiSo = new DataGridView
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
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        };
        _dgvChiSo.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

        _dgvChiSo.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", MinimumWidth = 45 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng ID", DataPropertyName = "PhongId", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "ChiSoDienCu", HeaderText = "Điện cũ", DataPropertyName = "ChiSoDienCu", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "ChiSoDienMoi", HeaderText = "Điện mới", DataPropertyName = "ChiSoDienMoi", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "SoDienTieuThu", HeaderText = "Điện TT (kWh)", DataPropertyName = "SoDienTieuThu", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "ChiSoNuocCu", HeaderText = "Nước cũ", DataPropertyName = "ChiSoNuocCu", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "ChiSoNuocMoi", HeaderText = "Nước mới", DataPropertyName = "ChiSoNuocMoi", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "SoNuocTieuThu", HeaderText = "Nước TT (m3)", DataPropertyName = "SoNuocTieuThu", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn
            {
                Name = "NgayChot",
                HeaderText = "Ngày chốt",
                DataPropertyName = "NgayChot",
                MinimumWidth = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            },
            new DataGridViewCheckBoxColumn { Name = "DaLapHoaDon", HeaderText = "Đã lập HĐ", DataPropertyName = "DaLapHoaDon", MinimumWidth = 85 }
        );
        _dgvChiSo.SelectionChanged += (_, _) => BindSelectedRow();

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 10) };
        gridContainer.Controls.Add(_dgvChiSo);

        Controls.Add(gridContainer);
        Controls.Add(detailGroup);
        Controls.Add(filterPanel);
    }

    private NumericUpDown CreateMeterInput(Point location)
    {
        var input = new NumericUpDown
        {
            Location = location,
            Width = 120,
            Minimum = 0,
            Maximum = 1_000_000,
            ThousandsSeparator = true
        };
        input.ValueChanged += (_, _) => RecalculateSummary();
        return input;
    }

    private void LoadUnitPrices()
    {
        try
        {
            var services = _serviceCatalogService.GetAll(onlyActive: true);
            var dien = services.FirstOrDefault(s =>
                s.MaDichVu.Contains("DIEN", StringComparison.OrdinalIgnoreCase)
                || s.TenDichVu.Contains("Điện", StringComparison.OrdinalIgnoreCase));
            var nuoc = services.FirstOrDefault(s =>
                s.MaDichVu.Contains("NUOC", StringComparison.OrdinalIgnoreCase)
                || s.TenDichVu.Contains("Nước", StringComparison.OrdinalIgnoreCase));

            if (dien is not null) _donGiaDien = dien.DonGia;
            if (nuoc is not null) _donGiaNuoc = nuoc.DonGia;
            RecalculateSummary();
        }
        catch
        {
            // Giữ đơn giá mặc định nếu CSDL chưa sẵn sàng hoặc chưa có dữ liệu dịch vụ
        }
    }

    private void LoadPeriodData()
    {
        try
        {
            int? toaNhaId = _chkLocToaNha.Checked ? (int)_numToaNhaId.Value : null;
            var data = _utilityMeterService.GetByPeriod((int)_numThang.Value, (int)_numNam.Value, toaNhaId);
            _dgvChiSo.DataSource = data.ToList();
            ResetDetail();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void LoadPreviousReading()
    {
        try
        {
            var latest = _utilityMeterService.GetLatestByPhong((int)_numPhongId.Value);
            if (latest is null)
            {
                MessageBox.Show("Chưa có dữ liệu chốt kỳ trước cho phòng này. Chỉ số cũ đặt về 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _numDienCu.Value = 0;
                _numNuocCu.Value = 0;
                return;
            }

            _numDienCu.Value = latest.ChiSoDienMoi;
            _numDienMoi.Value = Math.Max(_numDienMoi.Value, latest.ChiSoDienMoi);
            _numNuocCu.Value = latest.ChiSoNuocMoi;
            _numNuocMoi.Value = Math.Max(_numNuocMoi.Value, latest.ChiSoNuocMoi);
            RecalculateSummary();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void BindSelectedRow()
    {
        if (_dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoDienNuoc item)
            return;

        _selectedId = item.Id;
        _numPhongId.Value = Math.Clamp(item.PhongId, _numPhongId.Minimum, _numPhongId.Maximum);
        _numPhongId.Enabled = false;
        _numDienCu.Value = item.ChiSoDienCu;
        _numDienCu.Enabled = false;
        _numDienMoi.Value = item.ChiSoDienMoi;
        _numNuocCu.Value = item.ChiSoNuocCu;
        _numNuocCu.Enabled = false;
        _numNuocMoi.Value = item.ChiSoNuocMoi;
        _numNguoiChotId.Value = Math.Clamp(item.NguoiChotId, _numNguoiChotId.Minimum, _numNguoiChotId.Maximum);

        _btnUpdate.Enabled = !item.DaLapHoaDon;
        RecalculateSummary();
    }

    private void HandleRecord()
    {
        if (!ValidateUiInput())
            return;

        try
        {
            _utilityMeterService.RecordReading(
                (int)_numPhongId.Value,
                (int)_numThang.Value,
                (int)_numNam.Value,
                (int)_numDienCu.Value,
                (int)_numDienMoi.Value,
                (int)_numNuocCu.Value,
                (int)_numNuocMoi.Value,
                (int)_numNguoiChotId.Value);

            MessageBox.Show("Chốt chỉ số điện nước thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPeriodData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleUpdate()
    {
        if (_selectedId is null || !ValidateUiInput())
            return;

        try
        {
            _utilityMeterService.UpdateReading(_selectedId.Value, (int)_numDienMoi.Value, (int)_numNuocMoi.Value);
            MessageBox.Show("Cập nhật chỉ số điện nước thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPeriodData();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private bool ValidateUiInput()
    {
        if (_numDienMoi.Value < _numDienCu.Value)
        {
            MessageBox.Show("Chỉ số điện mới không được nhỏ hơn chỉ số điện cũ.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numDienMoi.Focus();
            return false;
        }

        if (_numNuocMoi.Value < _numNuocCu.Value)
        {
            MessageBox.Show("Chỉ số nước mới không được nhỏ hơn chỉ số nước cũ.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _numNuocMoi.Focus();
            return false;
        }

        return true;
    }

    private void RecalculateSummary()
    {
        var dienTieuThu = Math.Max(0, (int)(_numDienMoi.Value - _numDienCu.Value));
        var nuocTieuThu = Math.Max(0, (int)(_numNuocMoi.Value - _numNuocCu.Value));
        var uocTinh = dienTieuThu * _donGiaDien + nuocTieuThu * _donGiaNuoc;

        _lblDienTieuThu.Text = $"Điện tiêu thụ: {dienTieuThu:#,##0} kWh (Đơn giá: {_donGiaDien:#,##0})";
        _lblNuocTieuThu.Text = $"Nước tiêu thụ: {nuocTieuThu:#,##0} m3 (Đơn giá: {_donGiaNuoc:#,##0})";
        _lblUocTinhThanhTien.Text = $"Ước tính thành tiền: {uocTinh:#,##0} VNĐ";
    }

    private void ResetDetail()
    {
        _selectedId = null;
        _numPhongId.Enabled = true;
        _numDienCu.Enabled = true;
        _numNuocCu.Enabled = true;
        _numDienCu.Value = 0;
        _numDienMoi.Value = 0;
        _numNuocCu.Value = 0;
        _numNuocMoi.Value = 0;
        _btnUpdate.Enabled = false;
        _dgvChiSo.ClearSelection();
        RecalculateSummary();
    }

    private static Button CreateActionButton(string text, Point location, Color backColor, int width)
    {
        var btn = new Button
        {
            Text = text,
            Location = location,
            Size = new Size(width, 32),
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
