using System.Text;
using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository thao tác bảng HOA_DON và CHI_TIET_HOA_DON (Parameterized SQL 100%).
/// </summary>
public class HoaDonRepository : IHoaDonRepository
{
    private readonly SqlUnitOfWork _unitOfWork;
    private readonly IPhieuThuRepository _phieuThuRepository;

    public HoaDonRepository(SqlUnitOfWork unitOfWork, IPhieuThuRepository phieuThuRepository)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _phieuThuRepository = phieuThuRepository ?? throw new ArgumentNullException(nameof(phieuThuRepository));
    }

    public HoaDon? GetById(int id)
    {
        const string sql = @"
            SELECT Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam,
                   NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu
            FROM HOA_DON
            WHERE Id = @Id;";

        HoaDon? hoaDon;
        using (var cmd = _unitOfWork.CreateCommand(sql))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            hoaDon = reader.Read() ? MapHoaDon(reader) : null;
        }

        if (hoaDon is not null)
        {
            LoadRelatedData(hoaDon);
        }

        return hoaDon;
    }

    public HoaDon? GetByHopDongAndPeriod(int hopDongId, int thang, int nam)
    {
        const string sql = @"
            SELECT TOP 1 Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam,
                         NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu
            FROM HOA_DON
            WHERE HopDongId = @HopDongId AND Thang = @Thang AND Nam = @Nam AND TrangThai <> @DaHuy
            ORDER BY Id DESC;";

        HoaDon? hoaDon;
        using (var cmd = _unitOfWork.CreateCommand(sql))
        {
            cmd.Parameters.AddWithValue("@HopDongId", hopDongId);
            cmd.Parameters.AddWithValue("@Thang", thang);
            cmd.Parameters.AddWithValue("@Nam", nam);
            cmd.Parameters.AddWithValue("@DaHuy", (int)TrangThaiHoaDon.DaHuy);

            using var reader = cmd.ExecuteReader();
            hoaDon = reader.Read() ? MapHoaDon(reader) : null;
        }

        if (hoaDon is not null)
        {
            LoadRelatedData(hoaDon);
        }

        return hoaDon;
    }

    public IReadOnlyList<HoaDon> GetAll()
    {
        const string sql = @"
            SELECT Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam,
                   NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu
            FROM HOA_DON
            ORDER BY Nam DESC, Thang DESC, Id DESC;";

        var list = ExecuteHoaDonList(sql, null);
        LoadRelatedData(list);
        return list;
    }

    public IReadOnlyList<HoaDon> GetByHopDongId(int hopDongId)
    {
        const string sql = @"
            SELECT Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam,
                   NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu
            FROM HOA_DON
            WHERE HopDongId = @HopDongId
            ORDER BY Nam DESC, Thang DESC, Id DESC;";

        var list = ExecuteHoaDonList(sql, cmd => cmd.Parameters.AddWithValue("@HopDongId", hopDongId));
        LoadRelatedData(list);
        return list;
    }

    public IReadOnlyList<HoaDon> Search(int? thang, int? nam, TrangThaiHoaDon? trangThai, string? keyword)
    {
        var sb = new StringBuilder(@"
            SELECT Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam,
                   NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu
            FROM HOA_DON
            WHERE 1 = 1");

        if (thang.HasValue)
            sb.Append(" AND Thang = @Thang");
        if (nam.HasValue)
            sb.Append(" AND Nam = @Nam");
        if (trangThai.HasValue)
            sb.Append(" AND TrangThai = @TrangThai");
        if (!string.IsNullOrWhiteSpace(keyword))
            sb.Append(" AND (MaHoaDon LIKE @Keyword OR GhiChu LIKE @Keyword)");

        sb.Append(" ORDER BY Nam DESC, Thang DESC, Id DESC;");

        var list = ExecuteHoaDonList(sb.ToString(), cmd =>
        {
            if (thang.HasValue)
                cmd.Parameters.AddWithValue("@Thang", thang.Value);
            if (nam.HasValue)
                cmd.Parameters.AddWithValue("@Nam", nam.Value);
            if (trangThai.HasValue)
                cmd.Parameters.AddWithValue("@TrangThai", (int)trangThai.Value);
            if (!string.IsNullOrWhiteSpace(keyword))
                cmd.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
        });

        LoadRelatedData(list);
        return list;
    }

    public int Add(HoaDon hoaDon)
    {
        ArgumentNullException.ThrowIfNull(hoaDon);

        const string sql = @"
            INSERT INTO HOA_DON
                (MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam, NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu, NgayTao)
            OUTPUT INSERTED.Id
            VALUES
                (@MaHoaDon, @HopDongId, @PhongId, @SinhVienId, @Thang, @Nam, @NgayLap, @HanThanhToan, @NguoiLapId, @TrangThai, @GhiChu, @NgayTao);";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaHoaDon", hoaDon.MaHoaDon);
        cmd.Parameters.AddWithValue("@HopDongId", hoaDon.HopDongId);
        cmd.Parameters.AddWithValue("@PhongId", hoaDon.PhongId);
        cmd.Parameters.AddWithValue("@SinhVienId", hoaDon.SinhVienId);
        cmd.Parameters.AddWithValue("@Thang", hoaDon.Thang);
        cmd.Parameters.AddWithValue("@Nam", hoaDon.Nam);
        cmd.Parameters.AddWithValue("@NgayLap", hoaDon.NgayLap);
        cmd.Parameters.AddWithValue("@HanThanhToan", hoaDon.HanThanhToan);
        cmd.Parameters.AddWithValue("@NguoiLapId", hoaDon.NguoiLapId);
        cmd.Parameters.AddWithValue("@TrangThai", (int)hoaDon.TrangThai);
        cmd.Parameters.AddWithValue("@GhiChu", (object?)hoaDon.GhiChu ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@NgayTao", hoaDon.NgayTao);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        hoaDon.GanId(id);
        return id;
    }

    public void Update(HoaDon hoaDon)
    {
        ArgumentNullException.ThrowIfNull(hoaDon);

        const string sql = @"
            UPDATE HOA_DON
            SET TrangThai = @TrangThai,
                GhiChu = @GhiChu,
                HanThanhToan = @HanThanhToan,
                NgayCapNhat = @NgayCapNhat
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", hoaDon.Id);
        cmd.Parameters.AddWithValue("@TrangThai", (int)hoaDon.TrangThai);
        cmd.Parameters.AddWithValue("@GhiChu", (object?)hoaDon.GhiChu ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@HanThanhToan", hoaDon.HanThanhToan);
        cmd.Parameters.AddWithValue("@NgayCapNhat", (object?)hoaDon.NgayCapNhat ?? DateTime.Now);

        cmd.ExecuteNonQuery();
    }

    public int AddChiTiet(ChiTietHoaDon chiTiet)
    {
        ArgumentNullException.ThrowIfNull(chiTiet);

        const string sql = @"
            INSERT INTO CHI_TIET_HOA_DON
                (HoaDonId, DichVuId, LoaiKhoanThu, MoTa, SoLuong, DonGia, NgayTao)
            OUTPUT INSERTED.Id
            VALUES
                (@HoaDonId, @DichVuId, @LoaiKhoanThu, @MoTa, @SoLuong, @DonGia, @NgayTao);";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@HoaDonId", chiTiet.HoaDonId);
        cmd.Parameters.AddWithValue("@DichVuId", (object?)chiTiet.DichVuId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@LoaiKhoanThu", chiTiet.LoaiKhoanThu);
        cmd.Parameters.AddWithValue("@MoTa", chiTiet.MoTa);
        cmd.Parameters.AddWithValue("@SoLuong", chiTiet.SoLuong);
        cmd.Parameters.AddWithValue("@DonGia", chiTiet.DonGia);
        cmd.Parameters.AddWithValue("@NgayTao", chiTiet.NgayTao);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        chiTiet.GanId(id);
        return id;
    }

    private List<HoaDon> ExecuteHoaDonList(string sql, Action<SqlCommand>? configureParams)
    {
        var result = new List<HoaDon>();
        using var cmd = _unitOfWork.CreateCommand(sql);
        configureParams?.Invoke(cmd);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapHoaDon(reader));
        }

        return result;
    }

    private void LoadRelatedData(IEnumerable<HoaDon> hoaDons)
    {
        foreach (var hoaDon in hoaDons)
        {
            LoadRelatedData(hoaDon);
        }
    }

    private void LoadRelatedData(HoaDon hoaDon)
    {
        var chiTiets = GetChiTietsByHoaDonId(hoaDon.Id);
        var phieuThus = _phieuThuRepository.GetByHoaDonId(hoaDon.Id);
        hoaDon.NapDuLieuLienKet(chiTiets, phieuThus);
    }

    private List<ChiTietHoaDon> GetChiTietsByHoaDonId(int hoaDonId)
    {
        const string sql = @"
            SELECT Id, HoaDonId, DichVuId, LoaiKhoanThu, MoTa, SoLuong, DonGia
            FROM CHI_TIET_HOA_DON
            WHERE HoaDonId = @HoaDonId
            ORDER BY Id ASC;";

        var result = new List<ChiTietHoaDon>();
        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@HoaDonId", hoaDonId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new ChiTietHoaDon(
                hoaDonId: reader.GetInt32(1),
                loaiKhoanThu: reader.GetString(3),
                moTa: reader.GetString(4),
                soLuong: reader.GetDecimal(5),
                donGia: reader.GetDecimal(6),
                dichVuId: reader.IsDBNull(2) ? null : reader.GetInt32(2),
                id: reader.GetInt32(0)));
        }

        return result;
    }

    private static HoaDon MapHoaDon(SqlDataReader reader)
    {
        return new HoaDon(
            maHoaDon: reader.GetString(1),
            hopDongId: reader.GetInt32(2),
            phongId: reader.GetInt32(3),
            sinhVienId: reader.GetInt32(4),
            thang: reader.GetInt32(5),
            nam: reader.GetInt32(6),
            ngayLap: reader.GetDateTime(7),
            hanThanhToan: reader.GetDateTime(8),
            nguoiLapId: reader.GetInt32(9),
            trangThai: (TrangThaiHoaDon)reader.GetInt32(10),
            ghiChu: reader.IsDBNull(11) ? null : reader.GetString(11),
            id: reader.GetInt32(0));
    }
}
