using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng HOP_DONG và LICH_SU_CHUYEN_PHONG với 100% Parameterized SQL.
/// </summary>
public class HopDongRepository : IHopDongRepository
{
    private const string BaseSelectSql = @"
        SELECT Id, MaHopDong, SinhVienId, PhongId, NguoiLapId, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThang, TrangThai, GhiChu
        FROM HOP_DONG";

    private readonly SqlUnitOfWork _unitOfWork;

    public HopDongRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public HopDong? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapHopDong(reader) : null;
    }

    public HopDong? GetActiveBySinhVienId(int sinhVienId)
    {
        using var cmd = _unitOfWork.CreateCommand(
            $"{BaseSelectSql} WHERE SinhVienId = @SinhVienId AND TrangThai = @TrangThai");
        cmd.Parameters.AddWithValue("@SinhVienId", sinhVienId);
        cmd.Parameters.AddWithValue("@TrangThai", (int)TrangThaiHopDong.HieuLuc);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapHopDong(reader) : null;
    }

    public IReadOnlyList<HopDong> GetAll()
    {
        return QueryList($"{BaseSelectSql} ORDER BY NgayBatDau DESC, Id DESC");
    }

    public IReadOnlyList<HopDong> GetByTrangThai(TrangThaiHopDong trangThai)
    {
        return QueryList(
            $"{BaseSelectSql} WHERE TrangThai = @TrangThai ORDER BY NgayBatDau DESC, Id DESC",
            cmd => cmd.Parameters.AddWithValue("@TrangThai", (int)trangThai));
    }

    public IReadOnlyList<HopDong> GetActiveByPhongId(int phongId)
    {
        return QueryList(
            $"{BaseSelectSql} WHERE PhongId = @PhongId AND TrangThai = @TrangThai ORDER BY Id",
            cmd =>
            {
                cmd.Parameters.AddWithValue("@PhongId", phongId);
                cmd.Parameters.AddWithValue("@TrangThai", (int)TrangThaiHopDong.HieuLuc);
            });
    }

    public IReadOnlyList<HopDong> GetExpiringWithinDays(int days)
    {
        var cutoff = DateTime.Today.AddDays(days);
        return QueryList(
            $"{BaseSelectSql} WHERE TrangThai = @TrangThai AND NgayKetThuc <= @Cutoff ORDER BY NgayKetThuc",
            cmd =>
            {
                cmd.Parameters.AddWithValue("@TrangThai", (int)TrangThaiHopDong.HieuLuc);
                cmd.Parameters.AddWithValue("@Cutoff", cutoff.Date);
            });
    }

    public IReadOnlyList<LichSuChuyenPhong> GetLichSuChuyenPhong(int hopDongId)
    {
        var result = new List<LichSuChuyenPhong>();
        const string sql = @"
            SELECT Id, HopDongId, PhongCuId, PhongMoiId, NgayChuyen, LyDo, NguoiThucHienId
            FROM LICH_SU_CHUYEN_PHONG
            WHERE HopDongId = @HopDongId
            ORDER BY NgayChuyen DESC, Id DESC";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@HopDongId", hopDongId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new LichSuChuyenPhong(
                id: reader.GetInt32(0),
                hopDongId: reader.GetInt32(1),
                phongCuId: reader.GetInt32(2),
                phongMoiId: reader.GetInt32(3),
                ngayChuyen: reader.GetDateTime(4),
                lyDo: reader.GetString(5),
                nguoiThucHienId: reader.GetInt32(6)));
        }

        return result;
    }

    public int Add(HopDong hopDong)
    {
        ArgumentNullException.ThrowIfNull(hopDong);

        const string sql = @"
            INSERT INTO HOP_DONG (MaHopDong, SinhVienId, PhongId, NguoiLapId, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThang, TrangThai, GhiChu)
            OUTPUT INSERTED.Id
            VALUES (@MaHopDong, @SinhVienId, @PhongId, @NguoiLapId, @NgayBatDau, @NgayKetThuc, @TienCoc, @GiaThueThang, @TrangThai, @GhiChu)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaHopDong", hopDong.MaHopDong);
        cmd.Parameters.AddWithValue("@SinhVienId", hopDong.SinhVienId);
        cmd.Parameters.AddWithValue("@PhongId", hopDong.PhongId);
        cmd.Parameters.AddWithValue("@NguoiLapId", hopDong.NguoiLapId);
        cmd.Parameters.AddWithValue("@NgayBatDau", hopDong.NgayBatDau.Date);
        cmd.Parameters.AddWithValue("@NgayKetThuc", hopDong.NgayKetThuc.Date);
        cmd.Parameters.AddWithValue("@TienCoc", hopDong.TienCoc);
        cmd.Parameters.AddWithValue("@GiaThueThang", hopDong.GiaThueThang);
        cmd.Parameters.AddWithValue("@TrangThai", (int)hopDong.TrangThai);
        cmd.Parameters.AddWithValue("@GhiChu", (object?)hopDong.GhiChu ?? DBNull.Value);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        hopDong.GanId(id);
        return id;
    }

    public void Update(HopDong hopDong)
    {
        ArgumentNullException.ThrowIfNull(hopDong);

        const string sql = @"
            UPDATE HOP_DONG
            SET PhongId = @PhongId,
                NgayKetThuc = @NgayKetThuc,
                GiaThueThang = @GiaThueThang,
                TrangThai = @TrangThai,
                GhiChu = @GhiChu,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", hopDong.Id);
        cmd.Parameters.AddWithValue("@PhongId", hopDong.PhongId);
        cmd.Parameters.AddWithValue("@NgayKetThuc", hopDong.NgayKetThuc.Date);
        cmd.Parameters.AddWithValue("@GiaThueThang", hopDong.GiaThueThang);
        cmd.Parameters.AddWithValue("@TrangThai", (int)hopDong.TrangThai);
        cmd.Parameters.AddWithValue("@GhiChu", (object?)hopDong.GhiChu ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public int AddLichSuChuyenPhong(LichSuChuyenPhong lichSu)
    {
        ArgumentNullException.ThrowIfNull(lichSu);

        const string sql = @"
            INSERT INTO LICH_SU_CHUYEN_PHONG (HopDongId, PhongCuId, PhongMoiId, NgayChuyen, LyDo, NguoiThucHienId)
            OUTPUT INSERTED.Id
            VALUES (@HopDongId, @PhongCuId, @PhongMoiId, @NgayChuyen, @LyDo, @NguoiThucHienId)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@HopDongId", lichSu.HopDongId);
        cmd.Parameters.AddWithValue("@PhongCuId", lichSu.PhongCuId);
        cmd.Parameters.AddWithValue("@PhongMoiId", lichSu.PhongMoiId);
        cmd.Parameters.AddWithValue("@NgayChuyen", lichSu.NgayChuyen);
        cmd.Parameters.AddWithValue("@LyDo", lichSu.LyDo);
        cmd.Parameters.AddWithValue("@NguoiThucHienId", lichSu.NguoiThucHienId);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        lichSu.GanId(id);
        return id;
    }

    private IReadOnlyList<HopDong> QueryList(string sql, Action<SqlCommand>? configure = null)
    {
        var result = new List<HopDong>();
        using var cmd = _unitOfWork.CreateCommand(sql);
        configure?.Invoke(cmd);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapHopDong(reader));
        }

        return result;
    }

    private static HopDong MapHopDong(SqlDataReader reader)
    {
        return new HopDong(
            id: reader.GetInt32(0),
            maHopDong: reader.GetString(1),
            sinhVienId: reader.GetInt32(2),
            phongId: reader.GetInt32(3),
            nguoiLapId: reader.GetInt32(4),
            ngayBatDau: reader.GetDateTime(5),
            ngayKetThuc: reader.GetDateTime(6),
            tienCoc: reader.GetDecimal(7),
            giaThueThang: reader.GetDecimal(8),
            trangThai: (TrangThaiHopDong)reader.GetInt32(9),
            ghiChu: reader.IsDBNull(10) ? null : reader.GetString(10));
    }
}
