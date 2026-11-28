using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Nghiệp vụ Master-Detail: Quản lý Hợp đồng lưu trú (Master) → Lịch sử chuyển phòng (Detail).
/// Hỗ trợ Lập hợp đồng, Gia hạn, Chuyển phòng, Thanh lý với Validation 2 lớp.
/// </summary>
public class frm020_nv_hop_dong : Form
{
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;
    private readonly RoomManagementService _roomService;

    private Dictionary<int, SinhVien> _studentMap = new();
    private Dictionary<int, Phong> _roomMap = new();
    private int? _selectedContractId;

    // Filter & Summary
    private TextBox _txtKeyword = null!;
    private ComboBox _cboStatusFilter = null!;
    private Label _lblSummary = null!;

    // Master-Detail Grids
    private DataGridView _dgvContracts = null!;
    private DataGridView _dgvTransferHistory = null!;

    // Action Panel Controls
    private TextBox _txtMaHopDong = null!;
    private ComboBox _cboSinhVien = null!;
    private ComboBox _cboPhong = null!;
    private DateTimePicker _dtpBatDau = null!;
    private DateTimePicker _dtpKetThuc = null!;
    private NumericUpDown _numTienCoc = null!;
    private TextBox _txtGhiChu = null!;
    private ComboBox _cboPhongChuyen = null!;
    private DateTimePicker _dtpGiaHan = null!;
    private TextBox _txtLyDo = null!;

    public frm020_nv_hop_dong(
        ContractService contractService,
        StudentService studentService,
        RoomManagementService roomService)
    {
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        Text = "Quản lý Hợp đồng lưu trú (Master-Detail)";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // 1. Top Filter & Summary Bar
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.White, Padding = new Padding(10) };
        pnlTop.Controls.Add(new Label { Text = "Từ khóa (Mã HĐ/SV):", Location = new Point(10, 12), AutoSize = true });
        _txtKeyword = new TextBox { Location = new Point(145, 9), Width = 180 };

        pnlTop.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(338, 12), AutoSize = true });
        _cboStatusFilter = new ComboBox
        {
            Location = new Point(410, 9),
            Width = 145,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboStatusFilter.Items.AddRange(new object[]
        {
            "-- Tất cả --",
            TrangThaiHopDong.HieuLuc,
            TrangThaiHopDong.HetHan,
            TrangThaiHopDong.DaThanhLy,
            TrangThaiHopDong.DaHuy
        });
        _cboStatusFilter.SelectedIndex = 0;

        var btnFilter = CreateButton("Lọc", new Point(565, 8), 65, Color.FromArgb(30, 58, 138));
        btnFilter.Click += (_, _) => TaiDanhSachHopDong();
        var btnClear = CreateButton("Xóa lọc", new Point(636, 8), 75, Color.FromArgb(107, 114, 128));
        btnClear.Click += (_, _) =>
        {
            _txtKeyword.Clear();
            _cboStatusFilter.SelectedIndex = 0;
            TaiDanhSachHopDong();
        };

        _lblSummary = new Label
        {
            Location = new Point(10, 42),
            Size = new Size(760, 22),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(22, 101, 52),
            Text = "Tổng hợp đồng: 0 | Hiệu lực: 0 | Tổng tiền cọc: 0 đ"
        };

        pnlTop.Controls.AddRange(new Control[] { _txtKeyword, _cboStatusFilter, btnFilter, btnClear, _lblSummary });

        // 2. Right Action Panel
        var pnlRight = new Panel { Dock = DockStyle.Right, Width = 360, BackColor = Color.White, AutoScroll = true, Padding = new Padding(14) };
        pnlRight.Controls.Add(new Label
        {
            Text = "LẬP HỢP ĐỒNG MỚI",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(14, 10),
            AutoSize = true
        });

        int y = 36;
        _txtMaHopDong = AddTextBox(pnlRight, "Mã hợp đồng (*):", ref y);
        _cboSinhVien = AddComboBox(pnlRight, "Sinh viên (*):", ref y);
        _cboPhong = AddComboBox(pnlRight, "Phòng còn trống (*):", ref y);

        pnlRight.Controls.Add(new Label { Text = "Ngày bắt đầu:", Location = new Point(14, y), AutoSize = true });
        _dtpBatDau = new DateTimePicker { Location = new Point(14, y + 20), Width = 152, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today };
        pnlRight.Controls.Add(_dtpBatDau);

        pnlRight.Controls.Add(new Label { Text = "Ngày kết thúc:", Location = new Point(176, y), AutoSize = true });
        _dtpKetThuc = new DateTimePicker { Location = new Point(176, y + 20), Width = 152, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddMonths(6) };
        pnlRight.Controls.Add(_dtpKetThuc);
        y += 52;

        pnlRight.Controls.Add(new Label { Text = "Tiền cọc (VNĐ):", Location = new Point(14, y), AutoSize = true });
        _numTienCoc = new NumericUpDown
        {
            Location = new Point(14, y + 20),
            Width = 314,
            Maximum = 50_000_000,
            Increment = 100_000,
            ThousandsSeparator = true,
            Value = 500_000
        };
        pnlRight.Controls.Add(_numTienCoc);
        y += 52;

        _txtGhiChu = AddTextBox(pnlRight, "Ghi chú:", ref y);

        var btnCreate = CreateButton("Lập hợp đồng", new Point(14, y), 314, Color.FromArgb(22, 163, 74));
        btnCreate.Click += (_, _) => LapHopDong();
        pnlRight.Controls.Add(btnCreate);
        y += 46;

        // Section: Thao tác trên HĐ đang chọn
        pnlRight.Controls.Add(new Label
        {
            Text = "XỬ LÝ HỢP ĐỒNG ĐANG CHỌN",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(14, y),
            AutoSize = true
        });
        y += 28;

        pnlRight.Controls.Add(new Label { Text = "Ngày kết thúc gia hạn:", Location = new Point(14, y), AutoSize = true });
        _dtpGiaHan = new DateTimePicker { Location = new Point(14, y + 20), Width = 190, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddMonths(12) };
        var btnExtend = CreateButton("Gia hạn", new Point(214, y + 18), 114, Color.FromArgb(30, 58, 138));
        btnExtend.Click += (_, _) => GiaHanHopDong();
        pnlRight.Controls.AddRange(new Control[] { _dtpGiaHan, btnExtend });
        y += 56;

        _cboPhongChuyen = AddComboBox(pnlRight, "Phòng mới (khi chuyển phòng):", ref y);
        _txtLyDo = AddTextBox(pnlRight, "Lý do chuyển phòng / thanh lý:", ref y);

        var btnTransfer = CreateButton("Chuyển phòng", new Point(14, y), 152, Color.FromArgb(217, 119, 6));
        btnTransfer.Click += (_, _) => ChuyenPhong();
        var btnTerminate = CreateButton("Thanh lý HĐ", new Point(176, y), 152, Color.FromArgb(220, 38, 38));
        btnTerminate.Click += (_, _) => ThanhLyHopDong();
        pnlRight.Controls.AddRange(new Control[] { btnTransfer, btnTerminate });

        // 3. Left Master-Detail Split (Top: Hợp đồng | Bottom: Lịch sử chuyển phòng)
        var splitLeft = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 360,
            BackColor = Color.FromArgb(229, 231, 235)
        };

        var pnlMaster = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
        pnlMaster.Controls.Add(new Label
        {
            Text = "DANH SÁCH HỢP ĐỒNG LƯU TRÚ (MASTER)",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        });
        _dgvContracts = CreateGrid();
        _dgvContracts.SelectionChanged += (_, _) => ChonHopDong();
        pnlMaster.Controls.Add(_dgvContracts);
        _dgvContracts.BringToFront();
        splitLeft.Panel1.Controls.Add(pnlMaster);

        var pnlDetail = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
        pnlDetail.Controls.Add(new Label
        {
            Text = "LỊCH SỬ CHUYỂN PHÒNG CỦA HỢP ĐỒNG ĐANG CHỌN (DETAIL)",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        });
        _dgvTransferHistory = CreateGrid();
        pnlDetail.Controls.Add(_dgvTransferHistory);
        _dgvTransferHistory.BringToFront();
        splitLeft.Panel2.Controls.Add(pnlDetail);

        Controls.Add(splitLeft);
        Controls.Add(pnlRight);
        Controls.Add(pnlTop);
    }

    private void NapDuLieuBanDau()
    {
        NapDanhMucPhuTro();
        TaiDanhSachHopDong();
    }

    private void NapDanhMucPhuTro()
    {
        var students = _studentService.GetAllStudents();
        _studentMap = students.ToDictionary(s => s.Id);
        _cboSinhVien.DataSource = students.Select(s => new { s.Id, Display = $"{s.MaSinhVien} - {s.HoTen} ({s.GioiTinh})" }).ToList();
        _cboSinhVien.DisplayMember = "Display";
        _cboSinhVien.ValueMember = "Id";

        var rooms = _roomService.SearchRooms(null, null, null);
        _roomMap = rooms.ToDictionary(r => r.Id);
        var availableRooms = rooms.Where(r => r.ConChoTrong)
            .Select(r => new { r.Id, Display = $"{r.MaPhong} (Trống {r.SoChoTrong}/{r.SucChua} - {r.GiaThueThang:#,##0} đ)" })
            .ToList();

        _cboPhong.DataSource = availableRooms.ToList();
        _cboPhong.DisplayMember = "Display";
        _cboPhong.ValueMember = "Id";

        _cboPhongChuyen.DataSource = availableRooms.ToList();
        _cboPhongChuyen.DisplayMember = "Display";
        _cboPhongChuyen.ValueMember = "Id";
    }

    private void TaiDanhSachHopDong()
    {
        var contracts = _cboStatusFilter.SelectedItem is TrangThaiHopDong status
            ? _contractService.GetContractsByStatus(status)
            : _contractService.GetAllContracts();

        var kw = _txtKeyword.Text.Trim();
        if (!string.IsNullOrWhiteSpace(kw))
        {
            contracts = contracts.Where(c =>
                c.MaHopDong.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (_studentMap.TryGetValue(c.SinhVienId, out var sv) &&
                 (sv.MaSinhVien.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                  sv.HoTen.Contains(kw, StringComparison.OrdinalIgnoreCase)))).ToList();
        }

        _dgvContracts.DataSource = contracts.Select(c => new
        {
            c.Id,
            c.MaHopDong,
            SinhVien = _studentMap.TryGetValue(c.SinhVienId, out var sv) ? $"{sv.MaSinhVien} - {sv.HoTen}" : $"SV#{c.SinhVienId}",
            Phong = _roomMap.TryGetValue(c.PhongId, out var p) ? p.MaPhong : $"P#{c.PhongId}",
            NgayBatDau = c.NgayBatDau.ToString("dd/MM/yyyy"),
            NgayKetThuc = c.NgayKetThuc.ToString("dd/MM/yyyy"),
            TienCoc = c.TienCoc.ToString("#,##0"),
            GiaThue = c.GiaThueThang.ToString("#,##0"),
            TrangThai = c.TrangThai.ToString(),
            c.GhiChu
        }).ToList();

        DatTieuDeCot(_dgvContracts, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["MaHopDong"] = "Mã hợp đồng",
            ["SinhVien"] = "Sinh viên",
            ["Phong"] = "Phòng",
            ["NgayBatDau"] = "Ngày bắt đầu",
            ["NgayKetThuc"] = "Ngày kết thúc",
            ["TienCoc"] = "Tiền cọc (VNĐ)",
            ["GiaThue"] = "Giá thuê (VNĐ)",
            ["TrangThai"] = "Trạng thái",
            ["GhiChu"] = "Ghi chú"
        });

        var activeCount = contracts.Count(c => c.TrangThai == TrangThaiHopDong.HieuLuc);
        var totalDeposit = contracts.Sum(c => c.TienCoc);
        _lblSummary.Text = $"Tổng hợp đồng: {contracts.Count} | Đang hiệu lực: {activeCount} | Tổng tiền cọc: {totalDeposit:#,##0} đ";

        if (_dgvContracts.Rows.Count == 0)
        {
            _selectedContractId = null;
            _dgvTransferHistory.DataSource = null;
        }
    }

    private void ChonHopDong()
    {
        if (_dgvContracts.CurrentRow is null)
            return;

        _selectedContractId = Convert.ToInt32(_dgvContracts.CurrentRow.Cells["Id"].Value);
        var history = _contractService.GetTransferHistory(_selectedContractId.Value);

        _dgvTransferHistory.DataSource = history.Select(h => new
        {
            h.Id,
            PhongCu = _roomMap.TryGetValue(h.PhongCuId, out var pc) ? pc.MaPhong : $"P#{h.PhongCuId}",
            PhongMoi = _roomMap.TryGetValue(h.PhongMoiId, out var pm) ? pm.MaPhong : $"P#{h.PhongMoiId}",
            NgayChuyen = h.NgayChuyen.ToString("dd/MM/yyyy HH:mm"),
            h.LyDo
        }).ToList();

        DatTieuDeCot(_dgvTransferHistory, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["PhongCu"] = "Phòng cũ",
            ["PhongMoi"] = "Phòng mới",
            ["NgayChuyen"] = "Ngày chuyển",
            ["LyDo"] = "Lý do"
        });
    }

    private void LapHopDong()
    {
        if (string.IsNullOrWhiteSpace(_txtMaHopDong.Text))
        {
            MessageBox.Show("Vui lòng nhập Mã hợp đồng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_cboSinhVien.SelectedValue is not int svId || _cboPhong.SelectedValue is not int phongId)
        {
            MessageBox.Show("Vui lòng chọn Sinh viên và Phòng còn trống.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _contractService.CreateContract(
                _txtMaHopDong.Text, svId, phongId,
                _dtpBatDau.Value.Date, _dtpKetThuc.Value.Date,
                _numTienCoc.Value, _txtGhiChu.Text);

            _txtMaHopDong.Clear();
            _txtGhiChu.Clear();
            MessageBox.Show("Lập hợp đồng thành công (đã cập nhật sĩ số phòng).", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GiaHanHopDong()
    {
        if (!_selectedContractId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn hợp đồng cần gia hạn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _contractService.ExtendContract(_selectedContractId.Value, _dtpGiaHan.Value.Date);
            MessageBox.Show("Gia hạn hợp đồng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSachHopDong();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ChuyenPhong()
    {
        if (!_selectedContractId.HasValue || _cboPhongChuyen.SelectedValue is not int phongMoiId)
        {
            MessageBox.Show("Vui lòng chọn hợp đồng và phòng mới cần chuyển.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _contractService.TransferRoom(_selectedContractId.Value, phongMoiId, _txtLyDo.Text);
            _txtLyDo.Clear();
            MessageBox.Show("Chuyển phòng thành công (đã lưu lịch sử chuyển phòng).", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ThanhLyHopDong()
    {
        if (!_selectedContractId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn hợp đồng cần thanh lý.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Xác nhận thanh lý hợp đồng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            _contractService.TerminateContract(_selectedContractId.Value, _txtLyDo.Text);
            _txtLyDo.Clear();
            MessageBox.Show("Thanh lý hợp đồng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDuLieuBanDau();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Không thể thanh lý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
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
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        return grid;
    }

    private static void DatTieuDeCot(DataGridView grid, Dictionary<string, string> headers)
    {
        foreach (var (colName, text) in headers)
        {
            if (grid.Columns[colName] is DataGridViewColumn col)
                col.HeaderText = text;
        }
    }

    private static TextBox AddTextBox(Panel parent, string labelText, ref int y)
    {
        parent.Controls.Add(new Label { Text = labelText, Location = new Point(14, y), AutoSize = true });
        var tb = new TextBox { Location = new Point(14, y + 20), Width = 314 };
        parent.Controls.Add(tb);
        y += 50;
        return tb;
    }

    private static ComboBox AddComboBox(Panel parent, string labelText, ref int y)
    {
        parent.Controls.Add(new Label { Text = labelText, Location = new Point(14, y), AutoSize = true });
        var cb = new ComboBox { Location = new Point(14, y + 20), Width = 314, DropDownStyle = ComboBoxStyle.DropDownList };
        parent.Controls.Add(cb);
        y += 50;
        return cb;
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
