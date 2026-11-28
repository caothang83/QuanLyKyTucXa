using QuanLyKyTucXa.BLL.Services;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.UI.Forms.NghiepVu;

/// <summary>
/// Form Nghiệp vụ Master-Detail: Hợp đồng/Sinh viên lưu trú (Master) → Danh sách Vi phạm & Sự cố (Detail).
/// Ghi nhận vi phạm có mức phạt sẽ tự động phát ViolationRecordedEvent sang phân hệ TV2.
/// </summary>
public class frm021_nv_vi_pham_su_co : Form
{
    private readonly ViolationService _violationService;
    private readonly ContractService _contractService;
    private readonly StudentService _studentService;
    private readonly RoomManagementService _roomService;

    private Dictionary<int, SinhVien> _studentMap = new();
    private Dictionary<int, Phong> _roomMap = new();
    private int? _selectedContractId;

    private TextBox _txtSearch = null!;
    private Label _lblSummary = null!;
    private DataGridView _dgvContracts = null!;
    private DataGridView _dgvViolations = null!;

    private ComboBox _cboLoaiViPham = null!;
    private DateTimePicker _dtpNgayViPham = null!;
    private NumericUpDown _numMucPhat = null!;
    private TextBox _txtMoTa = null!;

    public frm021_nv_vi_pham_su_co(
        ViolationService violationService,
        ContractService contractService,
        StudentService studentService,
        RoomManagementService roomService)
    {
        _violationService = violationService ?? throw new ArgumentNullException(nameof(violationService));
        _contractService = contractService ?? throw new ArgumentNullException(nameof(contractService));
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

        InitializeLayout();
        Load += (_, _) => NapDuLieuBanDau();
    }

    private void InitializeLayout()
    {
        Text = "Quản lý Vi phạm kỷ luật & Sự cố (Master-Detail)";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        // 1. Top Filter Bar
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White, Padding = new Padding(10) };
        pnlTop.Controls.Add(new Label { Text = "Tìm hợp đồng / sinh viên:", Location = new Point(10, 12), AutoSize = true });
        _txtSearch = new TextBox { Location = new Point(172, 9), Width = 240 };

        var btnFilter = CreateButton("Lọc", new Point(422, 8), 65, Color.FromArgb(30, 58, 138));
        btnFilter.Click += (_, _) => TaiDanhSachHopDong();
        var btnClear = CreateButton("Xóa lọc", new Point(494, 8), 75, Color.FromArgb(107, 114, 128));
        btnClear.Click += (_, _) =>
        {
            _txtSearch.Clear();
            TaiDanhSachHopDong();
        };

        _lblSummary = new Label
        {
            Location = new Point(10, 40),
            Size = new Size(760, 20),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(185, 28, 28),
            Text = "Tổng lượt vi phạm của hợp đồng: 0 | Tổng mức phạt: 0 đ"
        };

        pnlTop.Controls.AddRange(new Control[] { _txtSearch, btnFilter, btnClear, _lblSummary });

        // 2. Right Panel: Ghi nhận vi phạm mới
        var pnlRight = new Panel { Dock = DockStyle.Right, Width = 350, BackColor = Color.White, Padding = new Padding(14) };
        pnlRight.Controls.Add(new Label
        {
            Text = "GHI NHẬN VI PHẠM / SỰ CỐ",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138),
            Location = new Point(14, 12),
            AutoSize = true
        });

        int y = 46;
        pnlRight.Controls.Add(new Label { Text = "Loại vi phạm (*):", Location = new Point(14, y), AutoSize = true });
        _cboLoaiViPham = new ComboBox
        {
            Location = new Point(14, y + 22),
            Width = 316,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cboLoaiViPham.Items.AddRange(new object[]
        {
            "Vi phạm giờ giấc nội quy",
            "Làm hư hỏng cơ sở vật chất",
            "Mất trật tự / An ninh KTX",
            "Vệ sinh phòng ở không đạt",
            "Sự cố / Vi phạm khác"
        });
        _cboLoaiViPham.SelectedIndex = 0;
        pnlRight.Controls.Add(_cboLoaiViPham);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Ngày vi phạm:", Location = new Point(14, y), AutoSize = true });
        _dtpNgayViPham = new DateTimePicker
        {
            Location = new Point(14, y + 22),
            Width = 316,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today
        };
        pnlRight.Controls.Add(_dtpNgayViPham);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Mức phạt / Bồi thường (VNĐ):", Location = new Point(14, y), AutoSize = true });
        _numMucPhat = new NumericUpDown
        {
            Location = new Point(14, y + 22),
            Width = 316,
            Maximum = 50_000_000,
            Increment = 50_000,
            ThousandsSeparator = true,
            Value = 100_000
        };
        pnlRight.Controls.Add(_numMucPhat);
        y += 58;

        pnlRight.Controls.Add(new Label { Text = "Mô tả chi tiết (*):", Location = new Point(14, y), AutoSize = true });
        _txtMoTa = new TextBox
        {
            Location = new Point(14, y + 22),
            Size = new Size(316, 110),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };
        pnlRight.Controls.Add(_txtMoTa);
        y += 144;

        var btnRecord = CreateButton("Ghi nhận vi phạm", new Point(14, y), 316, Color.FromArgb(220, 38, 38));
        btnRecord.Height = 36;
        btnRecord.Click += (_, _) => GhiNhanViPham();
        pnlRight.Controls.Add(btnRecord);

        // 3. Left Master-Detail Split
        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 300,
            BackColor = Color.FromArgb(229, 231, 235)
        };

        var pnlMaster = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
        pnlMaster.Controls.Add(new Label
        {
            Text = "HỢP ĐỒNG ĐANG LƯU TRÚ (MASTER)",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        });
        _dgvContracts = CreateGrid();
        _dgvContracts.SelectionChanged += (_, _) => ChonHopDong();
        pnlMaster.Controls.Add(_dgvContracts);
        _dgvContracts.BringToFront();
        split.Panel1.Controls.Add(pnlMaster);

        var pnlDetail = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
        pnlDetail.Controls.Add(new Label
        {
            Text = "LỊCH SỬ VI PHẠM / SỰ CỐ CỦA HỢP ĐỒNG ĐANG CHỌN (DETAIL)",
            Dock = DockStyle.Top,
            Height = 24,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 138)
        });
        _dgvViolations = CreateGrid();
        pnlDetail.Controls.Add(_dgvViolations);
        _dgvViolations.BringToFront();
        split.Panel2.Controls.Add(pnlDetail);

        Controls.Add(split);
        Controls.Add(pnlRight);
        Controls.Add(pnlTop);
    }

    private void NapDuLieuBanDau()
    {
        _studentMap = _studentService.GetAllStudents().ToDictionary(s => s.Id);
        _roomMap = _roomService.SearchRooms(null, null, null).ToDictionary(r => r.Id);
        TaiDanhSachHopDong();
    }

    private void TaiDanhSachHopDong()
    {
        var contracts = _contractService.GetContractsByStatus(TrangThaiHopDong.HieuLuc);
        var kw = _txtSearch.Text.Trim();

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
            NgayHetHan = c.NgayKetThuc.ToString("dd/MM/yyyy")
        }).ToList();

        DatTieuDeCot(_dgvContracts, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["MaHopDong"] = "Mã hợp đồng",
            ["SinhVien"] = "Sinh viên",
            ["Phong"] = "Phòng",
            ["NgayHetHan"] = "Ngày hết hạn"
        });

        if (_dgvContracts.Rows.Count == 0)
        {
            _selectedContractId = null;
            _dgvViolations.DataSource = null;
            _lblSummary.Text = "Tổng lượt vi phạm của hợp đồng: 0 | Tổng mức phạt: 0 đ";
        }
    }

    private void ChonHopDong()
    {
        if (_dgvContracts.CurrentRow is null)
            return;

        _selectedContractId = Convert.ToInt32(_dgvContracts.CurrentRow.Cells["Id"].Value);
        TaiDanhSachViPham();
    }

    private void TaiDanhSachViPham()
    {
        if (!_selectedContractId.HasValue)
            return;

        var violations = _violationService.GetByContract(_selectedContractId.Value);
        _dgvViolations.DataSource = violations.Select(v => new
        {
            v.Id,
            v.LoaiViPham,
            NgayViPham = v.NgayViPham.ToString("dd/MM/yyyy"),
            MucPhat = v.MucPhat.ToString("#,##0"),
            ChuyenHoaDon = v.DaChuyenHoaDon ? "Đã chuyển" : "Chưa chuyển",
            v.MoTa
        }).ToList();

        DatTieuDeCot(_dgvViolations, new Dictionary<string, string>
        {
            ["Id"] = "ID",
            ["LoaiViPham"] = "Loại vi phạm",
            ["NgayViPham"] = "Ngày vi phạm",
            ["MucPhat"] = "Mức phạt (VNĐ)",
            ["ChuyenHoaDon"] = "Chuyển hóa đơn",
            ["MoTa"] = "Mô tả"
        });

        var totalFine = violations.Sum(v => v.MucPhat);
        _lblSummary.Text = $"Tổng lượt vi phạm của hợp đồng: {violations.Count} | Tổng mức phạt: {totalFine:#,##0} đ";
    }

    private void GhiNhanViPham()
    {
        if (!_selectedContractId.HasValue)
        {
            MessageBox.Show("Vui lòng chọn hợp đồng sinh viên cần ghi nhận vi phạm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtMoTa.Text))
        {
            MessageBox.Show("Vui lòng nhập mô tả chi tiết vi phạm/sự cố.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtMoTa.Focus();
            return;
        }

        try
        {
            _violationService.RecordViolation(
                _selectedContractId.Value,
                _cboLoaiViPham.SelectedItem?.ToString() ?? "Vi phạm khác",
                _txtMoTa.Text,
                _dtpNgayViPham.Value.Date,
                _numMucPhat.Value);

            _txtMoTa.Clear();
            MessageBox.Show(
                _numMucPhat.Value > 0
                    ? "Ghi nhận vi phạm thành công và đã tự động chuyển khoản phạt sang hệ thống Hóa đơn."
                    : "Ghi nhận vi phạm thành công.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            TaiDanhSachViPham();
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "Thông báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
