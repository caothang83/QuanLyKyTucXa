using QuanLyKyTucXa.BLL.DTOs;
using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Master-Detail lập hóa đơn tổng hợp & thu tiền (TV2 - frm023).
/// </summary>
public class frm023_nv_hoa_don_thu_tien : Form
{
    private readonly BillingService _billingService;
    private HoaDon? _selectedHoaDon;

    // Master filter controls
    private CheckBox _chkLocKy = null!;
    private NumericUpDown _numFilterThang = null!;
    private NumericUpDown _numFilterNam = null!;
    private ComboBox _cboFilterTrangThai = null!;
    private TextBox _txtKeyword = null!;
    private Button _btnSearch = null!;
    private DataGridView _dgvHoaDon = null!;

    // Detail Tab 1: Chi tiết & Lập hóa đơn
    private DataGridView _dgvChiTiet = null!;
    private NumericUpDown _numHopDongId = null!;
    private NumericUpDown _numPhongId = null!;
    private NumericUpDown _numSinhVienId = null!;
    private NumericUpDown _numThangLap = null!;
    private NumericUpDown _numNamLap = null!;
    private NumericUpDown _numTienPhong = null!;
    private NumericUpDown _numTienCoc = null!;
    private NumericUpDown _numNguoiLapId = null!;
    private CheckBox _chkChinhSach = null!;
    private CheckBox _chkDichVuBatBuoc = null!;
    private TextBox _txtGhiChuHd = null!;
    private Button _btnLapHoaDon = null!;

    // Detail Tab 2: Phiếu thu & Thu tiền
    private DataGridView _dgvPhieuThu = null!;
    private Label _lblSelectedInvoiceInfo = null!;
    private NumericUpDown _numSoTienThu = null!;
    private ComboBox _cboPhuongThuc = null!;
    private NumericUpDown _numNguoiThuId = null!;
    private TextBox _txtGhiChuPt = null!;
    private Button _btnThuTien = null!;
    private Button _btnHuyHoaDon = null!;

    public frm023_nv_hoa_don_thu_tien(BillingService billingService)
    {
        _billingService = billingService ?? throw new ArgumentNullException(nameof(billingService));
        InitializeLayout();
        Load += (_, _) => LoadInvoices();
    }

    private void InitializeLayout()
    {
        Text = "Quản lý Hóa đơn & Thu tiền";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Padding = new Padding(12);

        // 1. Thanh lọc Master (Top)
        var filterPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        _chkLocKy = new CheckBox { Text = "Kỳ:", AutoSize = true, Location = new Point(12, 16) };
        _numFilterThang = new NumericUpDown
        {
            Location = new Point(62, 12),
            Width = 54,
            Minimum = 1,
            Maximum = 12,
            Value = DateTime.Today.Month,
            Enabled = false
        };
        _numFilterNam = new NumericUpDown
        {
            Location = new Point(122, 12),
            Width = 74,
            Minimum = 2000,
            Maximum = 2100,
            Value = DateTime.Today.Year,
            Enabled = false
        };
        _chkLocKy.CheckedChanged += (_, _) =>
        {
            _numFilterThang.Enabled = _chkLocKy.Checked;
            _numFilterNam.Enabled = _chkLocKy.Checked;
        };

        var lblTrangThai = new Label { Text = "Trạng thái:", AutoSize = true, Location = new Point(212, 16) };
        _cboFilterTrangThai = new ComboBox
        {
            Location = new Point(288, 12),
            Width = 155,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboFilterTrangThai.Items.AddRange(new object[]
        {
            "Tất cả",
            TrangThaiHoaDon.ChuaThanhToan,
            TrangThaiHoaDon.ThanhToanMotPhan,
            TrangThaiHoaDon.DaThanhToan,
            TrangThaiHoaDon.QuaHan,
            TrangThaiHoaDon.DaHuy
        });
        _cboFilterTrangThai.SelectedIndex = 0;

        var lblKey = new Label { Text = "Từ khóa:", AutoSize = true, Location = new Point(458, 16) };
        _txtKeyword = new TextBox { Location = new Point(522, 12), Width = 200, PlaceholderText = "Mã hóa đơn, ghi chú..." };

        _btnSearch = CreateActionButton("Tìm kiếm", new Point(734, 10), Color.FromArgb(37, 99, 235), 96);
        _btnSearch.Click += (_, _) => LoadInvoices();

        filterPanel.Controls.AddRange(new Control[]
        {
            _chkLocKy, _numFilterThang, _numFilterNam,
            lblTrangThai, _cboFilterTrangThai, lblKey, _txtKeyword, _btnSearch
        });

        // 2. Khu vực Detail với TabControl (Bottom)
        var tabControl = new TabControl
        {
            Dock = DockStyle.Bottom,
            Height = 310
        };

        var tabChiTiet = new TabPage("Chi tiết hóa đơn & Lập hóa đơn mới") { BackColor = Color.White, Padding = new Padding(8) };
        BuildChiTietAndCreateTab(tabChiTiet);

        var tabPhieuThu = new TabPage("Phiếu thu & Thanh toán") { BackColor = Color.White, Padding = new Padding(8) };
        BuildPhieuThuTab(tabPhieuThu);

        tabControl.TabPages.AddRange(new[] { tabChiTiet, tabPhieuThu });

        // 3. Bảng Master danh sách hóa đơn (12 cột -> DisplayedCells + MinimumWidth + cuộn ngang mượt)
        _dgvHoaDon = CreateReadOnlyGrid(DataGridViewAutoSizeColumnsMode.DisplayedCells);
        _dgvHoaDon.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", MinimumWidth = 45 },
            new DataGridViewTextBoxColumn { Name = "MaHoaDon", HeaderText = "Mã hóa đơn", DataPropertyName = "MaHoaDon", MinimumWidth = 135 },
            new DataGridViewTextBoxColumn { Name = "HopDongId", HeaderText = "HĐ ID", DataPropertyName = "HopDongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "PhongId", HeaderText = "Phòng", DataPropertyName = "PhongId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "SinhVienId", HeaderText = "SV ID", DataPropertyName = "SinhVienId", MinimumWidth = 65 },
            new DataGridViewTextBoxColumn { Name = "Thang", HeaderText = "Tháng", DataPropertyName = "Thang", MinimumWidth = 60 },
            new DataGridViewTextBoxColumn { Name = "Nam", HeaderText = "Năm", DataPropertyName = "Nam", MinimumWidth = 65 },
            CreateMoneyColumn("TongTien", "Tổng tiền", "TongTien", 12, 110),
            CreateMoneyColumn("DaThanhToan", "Đã thu", "DaThanhToan", 11, 105),
            CreateMoneyColumn("ConNo", "Còn nợ", "ConNo", 11, 105),
            new DataGridViewTextBoxColumn
            {
                Name = "HanThanhToan",
                HeaderText = "Hạn TT",
                DataPropertyName = "HanThanhToan",
                MinimumWidth = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            },
            new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", DataPropertyName = "TrangThai", MinimumWidth = 120 }
        );
        _dgvHoaDon.SelectionChanged += (_, _) => BindSelectedInvoice();

        var masterContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 8) };
        masterContainer.Controls.Add(_dgvHoaDon);

        Controls.Add(masterContainer);
        Controls.Add(tabControl);
        Controls.Add(filterPanel);
    }

    private void BuildChiTietAndCreateTab(TabPage tab)
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 500
        };

        // Trái: Bảng chi tiết hóa đơn đang chọn
        _dgvChiTiet = CreateReadOnlyGrid();
        _dgvChiTiet.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "LoaiKhoanThu", HeaderText = "Loại khoản", DataPropertyName = "LoaiKhoanThu", FillWeight = 18 },
            new DataGridViewTextBoxColumn { Name = "MoTa", HeaderText = "Mô tả", DataPropertyName = "MoTa", FillWeight = 44 },
            new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL", DataPropertyName = "SoLuong", FillWeight = 10 },
            CreateMoneyColumn("DonGia", "Đơn giá", "DonGia", 14),
            CreateMoneyColumn("ThanhTien", "Thành tiền", "ThanhTien", 16)
        );
        split.Panel1.Controls.Add(_dgvChiTiet);

        // Phải: Form lập hóa đơn mới
        var createPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(8) };

        var lblHd = new Label { Text = "HĐ ID:", AutoSize = true, Location = new Point(8, 12) };
        _numHopDongId = new NumericUpDown { Location = new Point(78, 8), Width = 80, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblPhong = new Label { Text = "Phòng ID:", AutoSize = true, Location = new Point(172, 12) };
        _numPhongId = new NumericUpDown { Location = new Point(248, 8), Width = 80, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblSv = new Label { Text = "SV ID:", AutoSize = true, Location = new Point(340, 12) };
        _numSinhVienId = new NumericUpDown { Location = new Point(392, 8), Width = 80, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblKy = new Label { Text = "Kỳ (T/N):", AutoSize = true, Location = new Point(8, 46) };
        _numThangLap = new NumericUpDown { Location = new Point(78, 42), Width = 54, Minimum = 1, Maximum = 12, Value = DateTime.Today.Month };
        _numNamLap = new NumericUpDown { Location = new Point(138, 42), Width = 72, Minimum = 2000, Maximum = 2100, Value = DateTime.Today.Year };

        var lblNguoiLap = new Label { Text = "Người lập:", AutoSize = true, Location = new Point(225, 46) };
        _numNguoiLapId = new NumericUpDown { Location = new Point(302, 42), Width = 70, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblTienPhong = new Label { Text = "Tiền phòng:", AutoSize = true, Location = new Point(8, 80) };
        _numTienPhong = new NumericUpDown { Location = new Point(92, 76), Width = 130, Minimum = 0, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true, Value = 1_200_000 };

        var lblTienCoc = new Label { Text = "Tiền cọc:", AutoSize = true, Location = new Point(236, 80) };
        _numTienCoc = new NumericUpDown { Location = new Point(302, 76), Width = 130, Minimum = 0, Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true, Value = 0 };

        _chkChinhSach = new CheckBox { Text = "Áp dụng diện chính sách (Strategy miễn giảm)", AutoSize = true, Location = new Point(8, 114) };
        _chkDichVuBatBuoc = new CheckBox { Text = "Gồm dịch vụ bắt buộc", AutoSize = true, Checked = true, Location = new Point(310, 114) };

        var lblGhiChu = new Label { Text = "Ghi chú:", AutoSize = true, Location = new Point(8, 148) };
        _txtGhiChuHd = new TextBox { Location = new Point(78, 144), Width = 354, MaxLength = 500 };

        _btnLapHoaDon = CreateActionButton("Lập hóa đơn tổng hợp", new Point(78, 184), Color.FromArgb(22, 163, 74), 175);
        _btnLapHoaDon.Click += (_, _) => HandleCreateInvoice();

        createPanel.Controls.AddRange(new Control[]
        {
            lblHd, _numHopDongId, lblPhong, _numPhongId, lblSv, _numSinhVienId,
            lblKy, _numThangLap, _numNamLap, lblNguoiLap, _numNguoiLapId,
            lblTienPhong, _numTienPhong, lblTienCoc, _numTienCoc,
            _chkChinhSach, _chkDichVuBatBuoc, lblGhiChu, _txtGhiChuHd, _btnLapHoaDon
        });

        split.Panel2.Controls.Add(createPanel);
        tab.Controls.Add(split);
    }

    private void BuildPhieuThuTab(TabPage tab)
    {
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 500
        };

        // Trái: Bảng phiếu thu của hóa đơn đang chọn
        _dgvPhieuThu = CreateReadOnlyGrid();
        _dgvPhieuThu.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "MaPhieuThu", HeaderText = "Mã phiếu thu", DataPropertyName = "MaPhieuThu", FillWeight = 28 },
            new DataGridViewTextBoxColumn
            {
                Name = "NgayThu",
                HeaderText = "Ngày thu",
                DataPropertyName = "NgayThu",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            },
            CreateMoneyColumn("SoTienThu", "Số tiền thu", "SoTienThu", 18),
            new DataGridViewTextBoxColumn { Name = "PhuongThucThanhToan", HeaderText = "Phương thức", DataPropertyName = "PhuongThucThanhToan", FillWeight = 16 },
            new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", DataPropertyName = "GhiChu", FillWeight = 22 }
        );
        split.Panel1.Controls.Add(_dgvPhieuThu);

        // Phải: Form thu tiền & hủy hóa đơn
        var payPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

        _lblSelectedInvoiceInfo = new Label
        {
            Text = "Chưa chọn hóa đơn nào.",
            AutoSize = true,
            Location = new Point(10, 12),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        };

        var lblSoTien = new Label { Text = "Số tiền thu (VNĐ):", AutoSize = true, Location = new Point(10, 48) };
        _numSoTienThu = new NumericUpDown
        {
            Location = new Point(140, 44),
            Width = 170,
            Minimum = 0,
            Maximum = 500_000_000,
            Increment = 50_000,
            ThousandsSeparator = true
        };

        var lblPt = new Label { Text = "Phương thức:", AutoSize = true, Location = new Point(10, 84) };
        _cboPhuongThuc = new ComboBox
        {
            Location = new Point(140, 80),
            Width = 170,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboPhuongThuc.Items.AddRange(new object[] { "TienMat", "ChuyenKhoan" });
        _cboPhuongThuc.SelectedIndex = 0;

        var lblNguoiThu = new Label { Text = "Người thu ID:", AutoSize = true, Location = new Point(10, 120) };
        _numNguoiThuId = new NumericUpDown { Location = new Point(140, 116), Width = 90, Minimum = 1, Maximum = 100_000, Value = 1 };

        var lblGhiChu = new Label { Text = "Ghi chú:", AutoSize = true, Location = new Point(10, 156) };
        _txtGhiChuPt = new TextBox { Location = new Point(140, 152), Width = 260, MaxLength = 500 };

        _btnThuTien = CreateActionButton("Lập phiếu thu", new Point(140, 194), Color.FromArgb(22, 163, 74), 130);
        _btnThuTien.Enabled = false;
        _btnThuTien.Click += (_, _) => HandleRecordPayment();

        _btnHuyHoaDon = CreateActionButton("Hủy hóa đơn", new Point(282, 194), Color.FromArgb(220, 38, 38), 118);
        _btnHuyHoaDon.Enabled = false;
        _btnHuyHoaDon.Click += (_, _) => HandleCancelInvoice();

        payPanel.Controls.AddRange(new Control[]
        {
            _lblSelectedInvoiceInfo,
            lblSoTien, _numSoTienThu,
            lblPt, _cboPhuongThuc,
            lblNguoiThu, _numNguoiThuId,
            lblGhiChu, _txtGhiChuPt,
            _btnThuTien, _btnHuyHoaDon
        });

        split.Panel2.Controls.Add(payPanel);
        tab.Controls.Add(split);
    }

    private void LoadInvoices()
    {
        try
        {
            int? thang = _chkLocKy.Checked ? (int)_numFilterThang.Value : null;
            int? nam = _chkLocKy.Checked ? (int)_numFilterNam.Value : null;
            TrangThaiHoaDon? trangThai = _cboFilterTrangThai.SelectedItem is TrangThaiHoaDon st ? st : null;

            var list = _billingService.SearchInvoices(thang, nam, trangThai, _txtKeyword.Text);
            _dgvHoaDon.DataSource = list.ToList();
            BindSelectedInvoice();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void BindSelectedInvoice()
    {
        _selectedHoaDon = _dgvHoaDon.CurrentRow?.DataBoundItem as HoaDon;

        if (_selectedHoaDon is null)
        {
            _dgvChiTiet.DataSource = null;
            _dgvPhieuThu.DataSource = null;
            _lblSelectedInvoiceInfo.Text = "Chưa chọn hóa đơn nào.";
            _numSoTienThu.Value = 0;
            _btnThuTien.Enabled = false;
            _btnHuyHoaDon.Enabled = false;
            return;
        }

        _dgvChiTiet.DataSource = _selectedHoaDon.ChiTiets.ToList();
        _dgvPhieuThu.DataSource = _selectedHoaDon.PhieuThus.ToList();
        _lblSelectedInvoiceInfo.Text = $"HĐ: {_selectedHoaDon.MaHoaDon} | Tổng: {_selectedHoaDon.TongTien:#,##0} | Còn nợ: {_selectedHoaDon.ConNo:#,##0} VNĐ";
        _numSoTienThu.Value = Math.Clamp(_selectedHoaDon.ConNo, _numSoTienThu.Minimum, _numSoTienThu.Maximum);

        var canPay = _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaHuy
                  && _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaThanhToan
                  && _selectedHoaDon.ConNo > 0;
        _btnThuTien.Enabled = canPay;
        _btnHuyHoaDon.Enabled = _selectedHoaDon.TrangThai != TrangThaiHoaDon.DaHuy && _selectedHoaDon.DaThanhToan == 0;
    }

    private void HandleCreateInvoice()
    {
        try
        {
            var dto = new InvoiceCreateDto
            {
                HopDongId = (int)_numHopDongId.Value,
                PhongId = (int)_numPhongId.Value,
                SinhVienId = (int)_numSinhVienId.Value,
                Thang = (int)_numThangLap.Value,
                Nam = (int)_numNamLap.Value,
                NguoiLapId = (int)_numNguoiLapId.Value,
                TienPhong = _numTienPhong.Value,
                TienCoc = _numTienCoc.Value,
                ApDungChinhSach = _chkChinhSach.Checked,
                BaoGomDichVuBatBuoc = _chkDichVuBatBuoc.Checked,
                GhiChu = _txtGhiChuHd.Text
            };

            var created = _billingService.CreateInvoice(dto);
            MessageBox.Show(
                $"Lập hóa đơn '{created.MaHoaDon}' thành công.\nTổng tiền: {created.TongTien:#,##0} VNĐ",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _txtGhiChuHd.Clear();
            LoadInvoices();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleRecordPayment()
    {
        if (_selectedHoaDon is null)
            return;

        if (_numSoTienThu.Value <= 0)
        {
            MessageBox.Show("Số tiền thu phải lớn hơn 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var phuongThuc = _cboPhuongThuc.SelectedItem?.ToString() ?? "TienMat";
            var pt = _billingService.RecordPayment(
                _selectedHoaDon.Id,
                _numSoTienThu.Value,
                phuongThuc,
                (int)_numNguoiThuId.Value,
                _txtGhiChuPt.Text);

            MessageBox.Show(
                $"Lập phiếu thu '{pt.MaPhieuThu}' thành công ({pt.SoTienThu:#,##0} VNĐ).",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _txtGhiChuPt.Clear();
            LoadInvoices();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void HandleCancelInvoice()
    {
        if (_selectedHoaDon is null)
            return;

        var confirm = MessageBox.Show(
            $"Xác nhận hủy hóa đơn '{_selectedHoaDon.MaHoaDon}'?",
            "Xác nhận hủy",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            _billingService.CancelInvoice(_selectedHoaDon.Id, _txtGhiChuPt.Text);
            MessageBox.Show("Đã hủy hóa đơn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadInvoices();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private static DataGridView CreateReadOnlyGrid(
        DataGridViewAutoSizeColumnsMode autoSizeMode = DataGridViewAutoSizeColumnsMode.Fill)
    {
        var grid = new DataGridView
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
            AutoSizeColumnsMode = autoSizeMode
        };
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        return grid;
    }

    private static DataGridViewTextBoxColumn CreateMoneyColumn(
        string name,
        string header,
        string property,
        float weight,
        int minWidth = 95)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight,
            MinimumWidth = minWidth,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "#,##0",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        };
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
