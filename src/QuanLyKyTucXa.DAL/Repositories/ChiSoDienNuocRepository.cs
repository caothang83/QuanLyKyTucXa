using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository thao tác bảng CHI_SO_DIEN_NUOC (Parameterized SQL 100%).
/// </summary>
public class ChiSoDienNuocRepository : IChiSoDienNuocRepository
{
    private readonly SqlUnitOfWork _unitOfWork;

    public ChiSoDienNuocRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public ChiSoDienNuoc? GetById(int id)
    {
        const string sql = @"
            SELECT Id, PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi,
                   ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon
            FROM CHI_SO_DIEN_NUOC
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapChiSo(reader) : null;
    }

    public ChiSoDienNuoc? GetByPhongAndPeriod(int phongId, int thang, int nam)
    {
        const string sql = @"
            SELECT Id, PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi,
                   ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon
            FROM CHI_SO_DIEN_NUOC
            WHERE PhongId = @PhongId AND Thang = @Thang AND Nam = @Nam;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@PhongId", phongId);
        cmd.Parameters.AddWithValue("@Thang", thang);
        cmd.Parameters.AddWithValue("@Nam", nam);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapChiSo(reader) : null;
    }

    public ChiSoDienNuoc? GetLatestByPhong(int phongId)
    {
        const string sql = @"
            SELECT TOP 1 Id, PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi,
                         ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon
            FROM CHI_SO_DIEN_NUOC
            WHERE PhongId = @PhongId
            ORDER BY Nam DESC, Thang DESC, Id DESC;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@PhongId", phongId);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapChiSo(reader) : null;
    }

    public IReadOnlyList<ChiSoDienNuoc> GetByPeriod(int thang, int nam, int? toaNhaId = null)
    {
        var sql = toaNhaId.HasValue
            ? @"
                SELECT c.Id, c.PhongId, c.Thang, c.Nam, c.ChiSoDienCu, c.ChiSoDienMoi,
                       c.ChiSoNuocCu, c.ChiSoNuocMoi, c.NgayChot, c.NguoiChotId, c.DaLapHoaDon
                FROM CHI_SO_DIEN_NUOC c
                INNER JOIN PHONG p ON p.Id = c.PhongId
                WHERE c.Thang = @Thang AND c.Nam = @Nam AND p.ToaNhaId = @ToaNhaId
                ORDER BY c.PhongId;"
            : @"
                SELECT Id, PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi,
                       ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon
                FROM CHI_SO_DIEN_NUOC
                WHERE Thang = @Thang AND Nam = @Nam
                ORDER BY PhongId;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Thang", thang);
        cmd.Parameters.AddWithValue("@Nam", nam);
        if (toaNhaId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ToaNhaId", toaNhaId.Value);
        }

        using var reader = cmd.ExecuteReader();
        var result = new List<ChiSoDienNuoc>();
        while (reader.Read())
        {
            result.Add(MapChiSo(reader));
        }

        return result;
    }

    public int Add(ChiSoDienNuoc chiSo)
    {
        ArgumentNullException.ThrowIfNull(chiSo);

        const string sql = @"
            INSERT INTO CHI_SO_DIEN_NUOC
                (PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi, ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon, NgayTao)
            OUTPUT INSERTED.Id
            VALUES
                (@PhongId, @Thang, @Nam, @ChiSoDienCu, @ChiSoDienMoi, @ChiSoNuocCu, @ChiSoNuocMoi, @NgayChot, @NguoiChotId, @DaLapHoaDon, @NgayTao);";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@PhongId", chiSo.PhongId);
        cmd.Parameters.AddWithValue("@Thang", chiSo.Thang);
        cmd.Parameters.AddWithValue("@Nam", chiSo.Nam);
        cmd.Parameters.AddWithValue("@ChiSoDienCu", chiSo.ChiSoDienCu);
        cmd.Parameters.AddWithValue("@ChiSoDienMoi", chiSo.ChiSoDienMoi);
        cmd.Parameters.AddWithValue("@ChiSoNuocCu", chiSo.ChiSoNuocCu);
        cmd.Parameters.AddWithValue("@ChiSoNuocMoi", chiSo.ChiSoNuocMoi);
        cmd.Parameters.AddWithValue("@NgayChot", chiSo.NgayChot);
        cmd.Parameters.AddWithValue("@NguoiChotId", chiSo.NguoiChotId);
        cmd.Parameters.AddWithValue("@DaLapHoaDon", chiSo.DaLapHoaDon);
        cmd.Parameters.AddWithValue("@NgayTao", chiSo.NgayTao);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        chiSo.GanId(id);
        return id;
    }

    public void Update(ChiSoDienNuoc chiSo)
    {
        ArgumentNullException.ThrowIfNull(chiSo);

        const string sql = @"
            UPDATE CHI_SO_DIEN_NUOC
            SET ChiSoDienMoi = @ChiSoDienMoi,
                ChiSoNuocMoi = @ChiSoNuocMoi,
                DaLapHoaDon = @DaLapHoaDon,
                NgayCapNhat = @NgayCapNhat
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", chiSo.Id);
        cmd.Parameters.AddWithValue("@ChiSoDienMoi", chiSo.ChiSoDienMoi);
        cmd.Parameters.AddWithValue("@ChiSoNuocMoi", chiSo.ChiSoNuocMoi);
        cmd.Parameters.AddWithValue("@DaLapHoaDon", chiSo.DaLapHoaDon);
        cmd.Parameters.AddWithValue("@NgayCapNhat", (object?)chiSo.NgayCapNhat ?? DateTime.Now);

        cmd.ExecuteNonQuery();
    }

    private static ChiSoDienNuoc MapChiSo(SqlDataReader reader)
    {
        return new ChiSoDienNuoc(
            phongId: reader.GetInt32(1),
            thang: reader.GetInt32(2),
            nam: reader.GetInt32(3),
            chiSoDienCu: reader.GetInt32(4),
            chiSoDienMoi: reader.GetInt32(5),
            chiSoNuocCu: reader.GetInt32(6),
            chiSoNuocMoi: reader.GetInt32(7),
            ngayChot: reader.GetDateTime(8),
            nguoiChotId: reader.GetInt32(9),
            daLapHoaDon: reader.GetBoolean(10),
            id: reader.GetInt32(0));
    }
}
