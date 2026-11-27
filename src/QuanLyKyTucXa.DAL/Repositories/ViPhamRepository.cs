using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng VI_PHAM_KY_LUAT sử dụng 100% Parameterized SQL.
/// </summary>
public class ViPhamRepository : IViPhamRepository
{
    private const string BaseSelectSql = @"
        SELECT Id, SinhVienId, HopDongId, NguoiGhiNhanId, LoaiViPham, MoTa, NgayViPham, MucPhat, DaChuyenHoaDon, HoaDonId
        FROM VI_PHAM_KY_LUAT";

    private readonly SqlUnitOfWork _unitOfWork;

    public ViPhamRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public ViPhamKyLuat? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapViPham(reader) : null;
    }

    public IReadOnlyList<ViPhamKyLuat> GetAll()
        => QueryList($"{BaseSelectSql} ORDER BY NgayViPham DESC, Id DESC");

    public IReadOnlyList<ViPhamKyLuat> GetBySinhVienId(int sinhVienId)
        => QueryList(
            $"{BaseSelectSql} WHERE SinhVienId = @SinhVienId ORDER BY NgayViPham DESC, Id DESC",
            cmd => cmd.Parameters.AddWithValue("@SinhVienId", sinhVienId));

    public IReadOnlyList<ViPhamKyLuat> GetByHopDongId(int hopDongId)
        => QueryList(
            $"{BaseSelectSql} WHERE HopDongId = @HopDongId ORDER BY NgayViPham DESC, Id DESC",
            cmd => cmd.Parameters.AddWithValue("@HopDongId", hopDongId));

    public IReadOnlyList<ViPhamKyLuat> GetUnbilledByHopDongId(int hopDongId)
        => QueryList(
            $"{BaseSelectSql} WHERE HopDongId = @HopDongId AND DaChuyenHoaDon = 0 AND MucPhat > 0 ORDER BY NgayViPham DESC",
            cmd => cmd.Parameters.AddWithValue("@HopDongId", hopDongId));

    public int Add(ViPhamKyLuat viPham)
    {
        ArgumentNullException.ThrowIfNull(viPham);

        const string sql = @"
            INSERT INTO VI_PHAM_KY_LUAT (SinhVienId, HopDongId, NguoiGhiNhanId, LoaiViPham, MoTa, NgayViPham, MucPhat, DaChuyenHoaDon, HoaDonId)
            OUTPUT INSERTED.Id
            VALUES (@SinhVienId, @HopDongId, @NguoiGhiNhanId, @LoaiViPham, @MoTa, @NgayViPham, @MucPhat, @DaChuyenHoaDon, @HoaDonId)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@SinhVienId", viPham.SinhVienId);
        cmd.Parameters.AddWithValue("@HopDongId", viPham.HopDongId);
        cmd.Parameters.AddWithValue("@NguoiGhiNhanId", viPham.NguoiGhiNhanId);
        cmd.Parameters.AddWithValue("@LoaiViPham", viPham.LoaiViPham);
        cmd.Parameters.AddWithValue("@MoTa", viPham.MoTa);
        cmd.Parameters.AddWithValue("@NgayViPham", viPham.NgayViPham);
        cmd.Parameters.AddWithValue("@MucPhat", viPham.MucPhat);
        cmd.Parameters.AddWithValue("@DaChuyenHoaDon", viPham.DaChuyenHoaDon);
        cmd.Parameters.AddWithValue("@HoaDonId", (object?)viPham.HoaDonId ?? DBNull.Value);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        viPham.GanId(id);
        return id;
    }

    public void Update(ViPhamKyLuat viPham)
    {
        ArgumentNullException.ThrowIfNull(viPham);

        const string sql = @"
            UPDATE VI_PHAM_KY_LUAT
            SET DaChuyenHoaDon = @DaChuyenHoaDon,
                HoaDonId = @HoaDonId,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", viPham.Id);
        cmd.Parameters.AddWithValue("@DaChuyenHoaDon", viPham.DaChuyenHoaDon);
        cmd.Parameters.AddWithValue("@HoaDonId", (object?)viPham.HoaDonId ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    private IReadOnlyList<ViPhamKyLuat> QueryList(string sql, Action<SqlCommand>? configure = null)
    {
        var result = new List<ViPhamKyLuat>();
        using var cmd = _unitOfWork.CreateCommand(sql);
        configure?.Invoke(cmd);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapViPham(reader));
        }

        return result;
    }

    private static ViPhamKyLuat MapViPham(SqlDataReader reader)
    {
        return new ViPhamKyLuat(
            id: reader.GetInt32(0),
            sinhVienId: reader.GetInt32(1),
            hopDongId: reader.GetInt32(2),
            nguoiGhiNhanId: reader.GetInt32(3),
            loaiViPham: reader.GetString(4),
            moTa: reader.GetString(5),
            ngayViPham: reader.GetDateTime(6),
            mucPhat: reader.GetDecimal(7),
            daChuyenHoaDon: reader.GetBoolean(8),
            hoaDonId: reader.IsDBNull(9) ? null : reader.GetInt32(9));
    }
}
