using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;
using QuanLyKyTucXa.UI.Theme;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Master-Detail chốt chỉ số điện nước theo kỳ (TV2 - frm022):
/// chọn Tòa nhà/Phòng trực quan qua IContractQueryService, tự lấy người chốt từ phiên đăng nhập và gắn ErrorProvider.
/// </summary>
public class frm022_nv_chot_dien_nuoc : Form
{
    private const decimal DefaultElectricityPrice = 3_500m;
    private const decimal DefaultWaterPrice = 15_000m;

    private readonly UtilityMeterService _utilityMeterService;
    private readonly ServiceCatalogService _serviceCatalogService;
    private readonly IContractQueryService _contractQueryService;
    private readonly AuthService _authService;

    private int? _selectedId;
    private decimal _donGiaDien = DefaultElectricityPrice;
    private decimal _donGiaNuoc = DefaultWaterPrice;
    private IReadOnlyList<RoomLookupItem> _rooms = Array.Empty<RoomLookupItem>();

    private ErrorProvider _errorProvider = null!;

    // Master filter controls
    private NumericUpDown _numThang = null!;
    private NumericUpDown _numNam = null!;
    private ComboBox _cboToaNha = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvChiSo = null!;
    private Label _lblEmpty = null!;

    // Detail editor controls
    private ComboBox _cboPhong = null!;
    private Label _lblNguoiChotValue = null!;
    private NumericUpDown _numDienCu = null!;
    private NumericUpDown _numDienMoi = null!;
    private NumericUpDown _numNuocCu = null!;
    private NumericUpDown _numNuocMoi = null!;

    private Label _lblDienTieuThu = null!;
    private Label _lblNuocTieuThu = null!;
    private Label _lblUocTinhThanhTien = null!;

    private Button _btnRecord = null!;
    private Button _btnUpdate = null!;
    private Button _btnReset = null!;

    public frm022_nv_chot_dien_nuoc(
        UtilityMeterService utilityMeterService,
        ServiceCatalogService serviceCatalogService,
        IContractQueryService contractQueryService,
        AuthService authService)
    {
        _utilityMeterService = utilityMeterService ?? throw new ArgumentNullException(nameof(utilityMeterService));
        _serviceCatalogService = serviceCatalogService ?? throw new ArgumentNullException(nameof(serviceCatalogService));
        _contractQueryService = contractQueryService ?? throw new ArgumentNullException(nameof(contractQueryService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));

        InitializeLayout();
        Load += (_, _) =>
        {
            LoadUnitPrices();
            LoadLookups();
            LoadPeriodData();
        };
    }

    private void InitializeLayout()
    {
        UiComponentFactory.ApplyFormDefaults(this, "Chốt chỉ số điện nước theo kỳ");
        _errorProvider = UiComponentFactory.CreateErrorProvider(this);

        // 1. Thanh lọc Master FlowLayoutPanel (Top)
        var filterBar = UiComponentFactory.CreateFilterFlowBar();
        var lblThang = UiComponentFactory.CreateFilterLabel("Tháng:");
        _numThang = new NumericUpDown
        {
            Width = 58,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var lblNam = UiComponentFactory.CreateFilterLabel("Năm:");
        _numNam = new NumericUpDown
        {
            Width = 76,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var lblToaNha = UiComponentFactory.CreateFilterLabel("Tòa nhà:");
        _cboToaNha = new ComboBox
        {
            Width = 200,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(DesignTokens.Space1, DesignTokens.Space2, DesignTokens.Space2, DesignTokens.Space2)
        };

        var btnLoad = UiComponentFactory.CreateSecondaryButton("Lọc kỳ chốt", 104, DesignTokens.ButtonHeightSm);
        btnLoad.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnLoad.Click += (_, _) => LoadPeriodData();

        var btnClearFilter = UiComponentFactory.CreateSecondaryButton("Xóa lọc", 86, DesignTokens.ButtonHeightSm);
        btnClearFilter.Margin = new Padding(DesignTokens.Space1, DesignTokens.Space1 + 2, DesignTokens.Space1, DesignTokens.Space1);
        btnClearFilter.Click += (_, _) =>
        {
            _numThang.Value = DateTime.Today.Month;
            _numNam.Value = DateTime.Today.Year;
            if (_cboToaNha.Items.Count > 0) _cboToaNha.SelectedIndex = 0;
            LoadPeriodData();
        };

        filterBar.Controls.AddRange(new Control[] { lblThang, _numThang, lblNam, _numNam, lblToaNha, _cboToaNha, btnLoad, btnClearFilter });

        // 2. Summary Banner
        var summaryBanner = UiComponentFactory.CreateSummaryBanner(out _lblSummary);

        // 3. Khu vực nhập Detail Card (Bottom)
        var detailCard = UiComponentFactory.CreateCardPanel(new Padding(DesignTokens.Space4));
        detailCard.Dock = DockStyle.Bottom;
        detailCard.Height = 232;

        var lblHeader = UiComponentFactory.CreateSectionHeader("Chi tiết chốt chỉ số điện nước");
        var body = new Panel { Dock = DockStyle.Fill };

        var lblPhong = new Label { Text = "Phòng (*):", AutoSize = true, Location = new Point(4, 14), ForeColor = DesignTokens.TextSecondary };
        _cboPhong = new ComboBox
        {
            Location = new Point(108, 10),
            Width = 220,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboPhong.SelectedIndexChanged += (_, _) => _errorProvider.SetError(_cboPhong, string.Empty);

        var btnLayKyTruoc = UiComponentFactory.CreateSecondaryButton("Lấy chỉ số kỳ trước", 148, DesignTokens.ButtonHeightSm);
        btnLayKyTruoc.Location = new Point(338, 8);
        btnLayKyTruoc.Click += (_, _) => LoadPreviousReading();

        var lblNguoiChot = new Label { Text = "Người chốt:", AutoSize = true, Location = new Point(504, 14), ForeColor = DesignTokens.TextSecondary };
        _lblNguoiChotValue = new Label
        {
            AutoSize = true,
            Location = new Point(588, 14),
            Font = DesignTokens.FontBodyBold,
            ForeColor = DesignTokens.TextHeading,
            Text = _authService.CurrentUser?.HoTen ?? "Kế toán (mặc định)"
        };

        var lblDienCu = new Label { Text = "Điện cũ (kWh):", AutoSize = true, Location = new Point(4, 54), ForeColor = DesignTokens.TextSecondary };
        _numDienCu = CreateMeterInput(new Point(108, 50));

        var lblDienMoi = new Label { Text = "Điện mới (kWh):", AutoSize = true, Location = new Point(250, 54), ForeColor = DesignTokens.TextSecondary };
        _numDienMoi = CreateMeterInput(new Point(364, 50));

        var lblNuocCu = new Label { Text = "Nước cũ (m3):", AutoSize = true, Location = new Point(4, 92), ForeColor = DesignTokens.TextSecondary };
        _numNuocCu = CreateMeterInput(new Point(108, 88));

        var lblNuocMoi = new Label { Text = "Nước mới (m3):", AutoSize = true, Location = new Point(250, 92), ForeColor = DesignTokens.TextSecondary };
        _numNuocMoi = CreateMeterInput(new Point(364, 88));

        // Card ước tính thành tiền dùng MutedSurface + thanh accent trái 3px
        var summaryCard = new Panel
        {
            Location = new Point(504, 48),
            Size = new Size(370, 92),
            BackColor = DesignTokens.MutedSurface,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var accent = new Panel { Dock = DockStyle.Left, Width = 3, BackColor = DesignTokens.Primary };
        var summaryInner = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 8, 8) };
        _lblDienTieuThu = new Label { Text = "Điện tiêu thụ: 0 kWh", AutoSize = true, Location = new Point(12, 8), ForeColor = DesignTokens.TextSecondary };
        _lblNuocTieuThu = new Label { Text = "Nước tiêu thụ: 0 m3", AutoSize = true, Location = new Point(12, 32), ForeColor = DesignTokens.TextSecondary };
        _lblUocTinhThanhTien = new Label
        {
            Text = "Ước tính thành tiền: 0 VNĐ",
            AutoSize = true,
            Location = new Point(12, 58),
            Font = DesignTokens.FontSection,
            ForeColor = DesignTokens.TextHeading
        };
        summaryInner.Controls.AddRange(new Control[] { _lblDienTieuThu, _lblNuocTieuThu, _lblUocTinhThanhTien });
        summaryCard.Controls.Add(summaryInner);
        summaryCard.Controls.Add(accent);

        _btnRecord = UiComponentFactory.CreatePrimaryButton("Chốt chỉ số mới", 140);
        _btnRecord.Location = new Point(108, 144);
        _btnRecord.Click += (_, _) => HandleRecord();

        _btnUpdate = UiComponentFactory.CreateSecondaryButton("Cập nhật chỉ số", 132);
        _btnUpdate.Location = new Point(258, 144);
        _btnUpdate.Enabled = false;
        _btnUpdate.Click += (_, _) => HandleUpdate();

        _btnReset = UiComponentFactory.CreateSecondaryButton("Làm mới", 96);
        _btnReset.Location = new Point(400, 144);
        _btnReset.Click += (_, _) => ResetDetail();

        body.Controls.AddRange(new Control[]
        {
            lblPhong, _cboPhong, btnLayKyTruoc, lblNguoiChot, _lblNguoiChotValue,
            lblDienCu, _numDienCu, lblDienMoi, _numDienMoi,
            lblNuocCu, _numNuocCu, lblNuocMoi, _numNuocMoi,
            summaryCard, _btnRecord, _btnUpdate, _btnReset
        });
        detailCard.Controls.Add(body);
        detailCard.Controls.Add(lblHeader);

        // 4. Bảng Master danh sách bản ghi chốt trong kỳ (Fill)
        _dgvChiSo = UiComponentFactory.CreateDataGridView(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvChiSo.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", MinimumWidth = 45 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng ID", DataPropertyName = "PhongId", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "ChiSoDienCu", HeaderText = "Điện cũ", DataPropertyName = "ChiSoDienCu", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "ChiSoDienMoi", HeaderText = "Điện mới", DataPropertyName = "ChiSoDienMoi", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "SoDienTieuThu", HeaderText = "Điện TT (kWh)", DataPropertyName = "SoDienTieuThu", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "ChiSoNuocCu", HeaderText = "Nước cũ", DataPropertyName = "ChiSoNuocCu", MinimumWidth = 75 },
            new DataGridViewTextBoxColumn { Name = "ChiSoNuocMoi", HeaderText = "Nước mới", DataPropertyName = "ChiSoNuocMoi", MinimumWidth = 80 },
            new DataGridViewTextBoxColumn { Name = "SoNuocTieuThu", HeaderText = "Nước TT (m3)", DataPropertyName = "SoNuocTieuThu", MinimumWidth = 105 },
            new DataGridViewTextBoxColumn { Name = "NgayChot", HeaderText = "Ngày chốt", DataPropertyName = "NgayChot", MinimumWidth = 95 },
            new DataGridViewCheckBoxColumn { Name = "DaLapHoaDon", HeaderText = "Đã lập HĐ", DataPropertyName = "DaLapHoaDon", MinimumWidth = 85 }
        );
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "ChiSoDienCu", "Điện cũ");
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "ChiSoDienMoi", "Điện mới");
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "SoDienTieuThu", "Điện TT (kWh)");
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "ChiSoNuocCu", "Nước cũ");
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "ChiSoNuocMoi", "Nước mới");
        UiComponentFactory.ConfigureNumberColumn(_dgvChiSo, "SoNuocTieuThu", "Nước TT (m3)");
        UiComponentFactory.ConfigureDateColumn(_dgvChiSo, "NgayChot", "Ngày chốt");
        _dgvChiSo.SelectionChanged += (_, _) => BindSelectedRow();

        var gridCard = UiComponentFactory.CreateCardPanel(new Padding(1));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Controls.Add(_dgvChiSo);
        _lblEmpty = UiComponentFactory.CreateEmptyStateOverlay(gridCard, "Chưa có bản ghi chốt chỉ số nào trong kỳ này.");

        var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, DesignTokens.Space2, 0, DesignTokens.Space2) };
        gridContainer.Controls.Add(gridCard);

        Controls.Add(gridContainer);
        Controls.Add(detailCard);
        Controls.Add(summaryBanner);
        Controls.Add(filterBar);
    }

    private NumericUpDown CreateMeterInput(Point location)
    {
        var input = new NumericUpDown
        {
            Location = location,
            Width = 118,
            Minimum = 0,
            Maximum = 1_000_000,
            ThousandsSeparator = true
        };
        input.ValueChanged += (_, _) =>
        {
            _errorProvider.SetError(input, string.Empty);
            RecalculateSummary();
        };
        return input;
    }

    private void LoadLookups()
    {
        try
        {
            var buildings = _contractQueryService.GetBuildingLookups();
            var buildingOptions = new List<BuildingOption> { new(null, "Tất cả tòa nhà") };
            buildingOptions.AddRange(buildings.Select(b => new BuildingOption(b.Id, b.DisplayText)));
            _cboToaNha.DataSource = buildingOptions;
            _cboToaNha.DisplayMember = nameof(BuildingOption.DisplayText);
            _cboToaNha.ValueMember = nameof(BuildingOption.Id);

            _rooms = _contractQueryService.GetRoomLookups();
            _cboPhong.DataSource = _rooms.ToList();
            _cboPhong.DisplayMember = nameof(RoomLookupItem.DisplayText);
            _cboPhong.ValueMember = nameof(RoomLookupItem.Id);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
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
            // Giữ đơn giá mặc định nếu CSDL chưa có dịch vụ
        }
    }

    private void LoadPeriodData()
    {
        try
        {
            int? toaNhaId = (_cboToaNha.SelectedItem as BuildingOption)?.Id;
            var data = _utilityMeterService.GetByPeriod((int)_numThang.Value, (int)_numNam.Value, toaNhaId);
            _dgvChiSo.DataSource = data.ToList();
            UiComponentFactory.ToggleEmptyState(_dgvChiSo, _lblEmpty);
            _lblSummary.Text = $"Kỳ {(int)_numThang.Value:D2}/{(int)_numNam.Value}: {data.Count} phòng đã chốt | Tổng điện: {data.Sum(x => x.SoDienTieuThu):#,##0} kWh | Tổng nước: {data.Sum(x => x.SoNuocTieuThu):#,##0} m3";
            ResetDetail();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void LoadPreviousReading()
    {
        if (_cboPhong.SelectedItem is not RoomLookupItem room)
            return;

        try
        {
            var latest = _utilityMeterService.GetLatestByPhong(room.Id);
            if (latest is null)
            {
                MessageBox.Show($"Chưa có dữ liệu kỳ trước cho {room.DisplayText}. Chỉ số cũ đặt về 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        _errorProvider.Clear();
        _selectedId = item.Id;
        var matchedRoom = _rooms.FirstOrDefault(r => r.Id == item.PhongId);
        if (matchedRoom is not null)
        {
            _cboPhong.SelectedItem = matchedRoom;
        }
        _cboPhong.Enabled = false;
        _numDienCu.Value = item.ChiSoDienCu;
        _numDienCu.Enabled = false;
        _numDienMoi.Value = item.ChiSoDienMoi;
        _numNuocCu.Value = item.ChiSoNuocCu;
        _numNuocCu.Enabled = false;
        _numNuocMoi.Value = item.ChiSoNuocMoi;

        _btnUpdate.Enabled = !item.DaLapHoaDon;
        RecalculateSummary();
    }

    private void HandleRecord()
    {
        if (!ValidateUiInput())
            return;

        var room = (RoomLookupItem)_cboPhong.SelectedItem!;
        var nguoiChotId = _authService.CurrentUser?.Id ?? 1;

        try
        {
            _utilityMeterService.RecordReading(
                room.Id,
                (int)_numThang.Value,
                (int)_numNam.Value,
                (int)_numDienCu.Value,
                (int)_numDienMoi.Value,
                (int)_numNuocCu.Value,
                (int)_numNuocMoi.Value,
                nguoiChotId);

            MessageBox.Show($"Chốt chỉ số điện nước cho {room.DisplayText} thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        _errorProvider.Clear();
        var valid = true;

        if (_cboPhong.SelectedItem is not RoomLookupItem)
        {
            _errorProvider.SetError(_cboPhong, "Vui lòng chọn phòng.");
            valid = false;
        }

        if (_numDienMoi.Value < _numDienCu.Value)
        {
            _errorProvider.SetError(_numDienMoi, "Chỉ số điện mới không được nhỏ hơn chỉ số điện cũ.");
            valid = false;
        }

        if (_numNuocMoi.Value < _numNuocCu.Value)
        {
            _errorProvider.SetError(_numNuocMoi, "Chỉ số nước mới không được nhỏ hơn chỉ số nước cũ.");
            valid = false;
        }

        return valid;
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
        _errorProvider.Clear();
        _selectedId = null;
        _cboPhong.Enabled = true;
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

    private static void ShowError(Exception ex)
    {
        var icon = ex is DomainException ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, icon);
    }

    private sealed record BuildingOption(int? Id, string DisplayText);
}
