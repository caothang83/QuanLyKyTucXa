using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng TOA_NHA sử dụng 100% Parameterized SQL.
/// </summary>
public class ToaNhaRepository : IToaNhaRepository
{
    private const string BaseSelectSql =
        "SELECT Id, MaToaNha, TenToaNha, SoTang, GioiTinhQuyDinh, MoTa FROM TOA_NHA";

    private readonly SqlUnitOfWork _unitOfWork;

    public ToaNhaRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public ToaNha? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapToaNha(reader) : null;
    }

    public ToaNha? GetByCode(string maToaNha)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE MaToaNha = @MaToaNha");
        cmd.Parameters.AddWithValue("@MaToaNha", maToaNha.Trim().ToUpperInvariant());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapToaNha(reader) : null;
    }

    public IReadOnlyList<ToaNha> GetAll()
    {
        var result = new List<ToaNha>();
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} ORDER BY MaToaNha");
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(MapToaNha(reader));
        }

        return result;
    }

    public int Add(ToaNha toaNha)
    {
        ArgumentNullException.ThrowIfNull(toaNha);

        const string sql = @"
            INSERT INTO TOA_NHA (MaToaNha, TenToaNha, SoTang, GioiTinhQuyDinh, MoTa)
            OUTPUT INSERTED.Id
            VALUES (@MaToaNha, @TenToaNha, @SoTang, @GioiTinhQuyDinh, @MoTa)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaToaNha", toaNha.MaToaNha);
        cmd.Parameters.AddWithValue("@TenToaNha", toaNha.TenToaNha);
        cmd.Parameters.AddWithValue("@SoTang", toaNha.SoTang);
        cmd.Parameters.AddWithValue("@GioiTinhQuyDinh", toaNha.GioiTinhQuyDinh);
        cmd.Parameters.AddWithValue("@MoTa", (object?)toaNha.MoTa ?? DBNull.Value);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        toaNha.GanId(id);
        return id;
    }

    public void Update(ToaNha toaNha)
    {
        ArgumentNullException.ThrowIfNull(toaNha);

        const string sql = @"
            UPDATE TOA_NHA
            SET TenToaNha = @TenToaNha,
                SoTang = @SoTang,
                GioiTinhQuyDinh = @GioiTinhQuyDinh,
                MoTa = @MoTa,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", toaNha.Id);
        cmd.Parameters.AddWithValue("@TenToaNha", toaNha.TenToaNha);
        cmd.Parameters.AddWithValue("@SoTang", toaNha.SoTang);
        cmd.Parameters.AddWithValue("@GioiTinhQuyDinh", toaNha.GioiTinhQuyDinh);
        cmd.Parameters.AddWithValue("@MoTa", (object?)toaNha.MoTa ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = _unitOfWork.CreateCommand("DELETE FROM TOA_NHA WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static ToaNha MapToaNha(SqlDataReader reader)
    {
        return new ToaNha(
            id: reader.GetInt32(0),
            maToaNha: reader.GetString(1),
            tenToaNha: reader.GetString(2),
            soTang: reader.GetInt32(3),
            gioiTinhQuyDinh: reader.GetString(4),
            moTa: reader.IsDBNull(5) ? null : reader.GetString(5));
    }
}
