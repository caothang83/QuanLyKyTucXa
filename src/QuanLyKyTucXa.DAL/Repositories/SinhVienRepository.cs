using System.Text;
using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng SINH_VIEN sử dụng 100% Parameterized SQL.
/// </summary>
public class SinhVienRepository : ISinhVienRepository
{
    private const string BaseSelectSql = @"
        SELECT Id, MaSinhVien, HoTen, NgaySinh, GioiTinh, Cccd, SoDienThoai, Email, Khoa, Lop, QueQuan, DienChinhSach
        FROM SINH_VIEN";

    private readonly SqlUnitOfWork _unitOfWork;

    public SinhVienRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public SinhVien? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapSinhVien(reader) : null;
    }

    public SinhVien? GetByMaSinhVien(string maSinhVien)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE MaSinhVien = @MaSinhVien");
        cmd.Parameters.AddWithValue("@MaSinhVien", maSinhVien.Trim().ToUpperInvariant());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapSinhVien(reader) : null;
    }

    public IReadOnlyList<SinhVien> GetAll()
    {
        var result = new List<SinhVien>();
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} ORDER BY MaSinhVien");
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(MapSinhVien(reader));
        }

        return result;
    }

    public IReadOnlyList<SinhVien> Search(string? keyword, string? khoa, string? gioiTinh, bool? dienChinhSach)
    {
        var sql = new StringBuilder($"{BaseSelectSql} WHERE 1 = 1");
        using var cmd = _unitOfWork.CreateCommand(string.Empty);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql.Append(" AND (MaSinhVien LIKE @Keyword OR HoTen LIKE @Keyword OR Cccd LIKE @Keyword OR Lop LIKE @Keyword)");
            cmd.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(khoa))
        {
            sql.Append(" AND Khoa LIKE @Khoa");
            cmd.Parameters.AddWithValue("@Khoa", $"%{khoa.Trim()}%");
        }

        if (!string.IsNullOrWhiteSpace(gioiTinh))
        {
            var gt = gioiTinh.Trim();
            if (gt.Equals("Nu", StringComparison.OrdinalIgnoreCase) || gt.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                sql.Append(" AND GioiTinh IN (N'Nữ', N'Nu')");
            }
            else
            {
                sql.Append(" AND GioiTinh = @GioiTinh");
                cmd.Parameters.AddWithValue("@GioiTinh", gt);
            }
        }

        if (dienChinhSach.HasValue)
        {
            sql.Append(" AND DienChinhSach = @DienChinhSach");
            cmd.Parameters.AddWithValue("@DienChinhSach", dienChinhSach.Value);
        }

        sql.Append(" ORDER BY MaSinhVien");
        cmd.CommandText = sql.ToString();

        var result = new List<SinhVien>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapSinhVien(reader));
        }

        return result;
    }

    public int Add(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        const string sql = @"
            INSERT INTO SINH_VIEN (MaSinhVien, HoTen, NgaySinh, GioiTinh, Cccd, SoDienThoai, Email, Khoa, Lop, QueQuan, DienChinhSach)
            OUTPUT INSERTED.Id
            VALUES (@MaSinhVien, @HoTen, @NgaySinh, @GioiTinh, @Cccd, @SoDienThoai, @Email, @Khoa, @Lop, @QueQuan, @DienChinhSach)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        BindParameters(cmd, sinhVien);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        sinhVien.GanId(id);
        return id;
    }

    public void Update(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        const string sql = @"
            UPDATE SINH_VIEN
            SET HoTen = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                Cccd = @Cccd,
                SoDienThoai = @SoDienThoai,
                Email = @Email,
                Khoa = @Khoa,
                Lop = @Lop,
                QueQuan = @QueQuan,
                DienChinhSach = @DienChinhSach,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", sinhVien.Id);
        BindParameters(cmd, sinhVien, includeMaSinhVien: false);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = _unitOfWork.CreateCommand("DELETE FROM SINH_VIEN WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static void BindParameters(SqlCommand cmd, SinhVien sv, bool includeMaSinhVien = true)
    {
        if (includeMaSinhVien)
            cmd.Parameters.AddWithValue("@MaSinhVien", sv.MaSinhVien);

        cmd.Parameters.AddWithValue("@HoTen", sv.HoTen);
        cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh.Date);
        cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
        cmd.Parameters.AddWithValue("@Cccd", sv.Cccd);
        cmd.Parameters.AddWithValue("@SoDienThoai", (object?)sv.SoDienThoai ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Email", (object?)sv.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Khoa", (object?)sv.Khoa ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Lop", (object?)sv.Lop ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@QueQuan", (object?)sv.QueQuan ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DienChinhSach", sv.DienChinhSach);
    }

    private static SinhVien MapSinhVien(SqlDataReader reader)
    {
        return new SinhVien(
            id: reader.GetInt32(0),
            maSinhVien: reader.GetString(1),
            hoTen: reader.GetString(2),
            ngaySinh: reader.GetDateTime(3),
            gioiTinh: reader.GetString(4),
            cccd: reader.GetString(5),
            soDienThoai: reader.IsDBNull(6) ? null : reader.GetString(6),
            email: reader.IsDBNull(7) ? null : reader.GetString(7),
            khoa: reader.IsDBNull(8) ? null : reader.GetString(8),
            lop: reader.IsDBNull(9) ? null : reader.GetString(9),
            queQuan: reader.IsDBNull(10) ? null : reader.GetString(10),
            dienChinhSach: reader.GetBoolean(11));
    }
}
