using System.Text;
using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng PHONG và LOAI_PHONG sử dụng 100% Parameterized SQL.
/// </summary>
public class PhongRepository : IPhongRepository
{
    private const string BaseSelectSql = @"
        SELECT Id, MaPhong, SoPhong, ToaNhaId, LoaiPhongId, Tang, SucChua, SoNguoiDangO, GiaThueThang, TrangThai
        FROM PHONG";

    private readonly SqlUnitOfWork _unitOfWork;

    public PhongRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public Phong? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapPhong(reader) : null;
    }

    public Phong? GetByCode(string maPhong)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE MaPhong = @MaPhong");
        cmd.Parameters.AddWithValue("@MaPhong", maPhong.Trim().ToUpperInvariant());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapPhong(reader) : null;
    }

    public IReadOnlyList<Phong> GetAll()
    {
        var result = new List<Phong>();
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} ORDER BY ToaNhaId, Tang, SoPhong");
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(MapPhong(reader));
        }

        return result;
    }

    public IReadOnlyList<Phong> GetByToaNhaId(int toaNhaId)
    {
        var result = new List<Phong>();
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE ToaNhaId = @ToaNhaId ORDER BY Tang, SoPhong");
        cmd.Parameters.AddWithValue("@ToaNhaId", toaNhaId);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapPhong(reader));
        }

        return result;
    }

    public IReadOnlyList<Phong> Search(int? toaNhaId, TrangThaiPhong? trangThai, string? keyword)
    {
        var sql = new StringBuilder($"{BaseSelectSql} WHERE 1 = 1");
        using var cmd = _unitOfWork.CreateCommand(string.Empty);

        if (toaNhaId.HasValue)
        {
            sql.Append(" AND ToaNhaId = @ToaNhaId");
            cmd.Parameters.AddWithValue("@ToaNhaId", toaNhaId.Value);
        }

        if (trangThai.HasValue)
        {
            sql.Append(" AND TrangThai = @TrangThai");
            cmd.Parameters.AddWithValue("@TrangThai", (int)trangThai.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql.Append(" AND (MaPhong LIKE @Keyword OR SoPhong LIKE @Keyword)");
            cmd.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
        }

        sql.Append(" ORDER BY ToaNhaId, Tang, SoPhong");
        cmd.CommandText = sql.ToString();

        var result = new List<Phong>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapPhong(reader));
        }

        return result;
    }

    public IReadOnlyList<LoaiPhong> GetAllLoaiPhongs()
    {
        var result = new List<LoaiPhong>();
        using var cmd = _unitOfWork.CreateCommand(
            "SELECT Id, MaLoaiPhong, TenLoaiPhong, SucChuaToiDa, GiaThueThang, MoTa FROM LOAI_PHONG ORDER BY Id");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(MapLoaiPhong(reader));
        }

        return result;
    }

    public LoaiPhong? GetLoaiPhongById(int loaiPhongId)
    {
        using var cmd = _unitOfWork.CreateCommand(
            "SELECT Id, MaLoaiPhong, TenLoaiPhong, SucChuaToiDa, GiaThueThang, MoTa FROM LOAI_PHONG WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", loaiPhongId);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapLoaiPhong(reader) : null;
    }

    public int Add(Phong phong)
    {
        ArgumentNullException.ThrowIfNull(phong);

        const string sql = @"
            INSERT INTO PHONG (MaPhong, SoPhong, ToaNhaId, LoaiPhongId, Tang, SucChua, SoNguoiDangO, GiaThueThang, TrangThai)
            OUTPUT INSERTED.Id
            VALUES (@MaPhong, @SoPhong, @ToaNhaId, @LoaiPhongId, @Tang, @SucChua, @SoNguoiDangO, @GiaThueThang, @TrangThai)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaPhong", phong.MaPhong);
        cmd.Parameters.AddWithValue("@SoPhong", phong.SoPhong);
        cmd.Parameters.AddWithValue("@ToaNhaId", phong.ToaNhaId);
        cmd.Parameters.AddWithValue("@LoaiPhongId", phong.LoaiPhongId);
        cmd.Parameters.AddWithValue("@Tang", phong.Tang);
        cmd.Parameters.AddWithValue("@SucChua", phong.SucChua);
        cmd.Parameters.AddWithValue("@SoNguoiDangO", phong.SoNguoiDangO);
        cmd.Parameters.AddWithValue("@GiaThueThang", phong.GiaThueThang);
        cmd.Parameters.AddWithValue("@TrangThai", (int)phong.TrangThai);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        phong.GanId(id);
        return id;
    }

    public void Update(Phong phong)
    {
        ArgumentNullException.ThrowIfNull(phong);

        const string sql = @"
            UPDATE PHONG
            SET SoPhong = @SoPhong,
                ToaNhaId = @ToaNhaId,
                LoaiPhongId = @LoaiPhongId,
                Tang = @Tang,
                SucChua = @SucChua,
                SoNguoiDangO = @SoNguoiDangO,
                GiaThueThang = @GiaThueThang,
                TrangThai = @TrangThai,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", phong.Id);
        cmd.Parameters.AddWithValue("@SoPhong", phong.SoPhong);
        cmd.Parameters.AddWithValue("@ToaNhaId", phong.ToaNhaId);
        cmd.Parameters.AddWithValue("@LoaiPhongId", phong.LoaiPhongId);
        cmd.Parameters.AddWithValue("@Tang", phong.Tang);
        cmd.Parameters.AddWithValue("@SucChua", phong.SucChua);
        cmd.Parameters.AddWithValue("@SoNguoiDangO", phong.SoNguoiDangO);
        cmd.Parameters.AddWithValue("@GiaThueThang", phong.GiaThueThang);
        cmd.Parameters.AddWithValue("@TrangThai", (int)phong.TrangThai);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = _unitOfWork.CreateCommand("DELETE FROM PHONG WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static Phong MapPhong(SqlDataReader reader)
    {
        return new Phong(
            id: reader.GetInt32(0),
            maPhong: reader.GetString(1),
            soPhong: reader.GetString(2),
            toaNhaId: reader.GetInt32(3),
            loaiPhongId: reader.GetInt32(4),
            tang: reader.GetInt32(5),
            sucChua: reader.GetInt32(6),
            soNguoiDangO: reader.GetInt32(7),
            giaThueThang: reader.GetDecimal(8),
            trangThai: (TrangThaiPhong)reader.GetInt32(9));
    }

    private static LoaiPhong MapLoaiPhong(SqlDataReader reader)
    {
        return new LoaiPhong(
            id: reader.GetInt32(0),
            maLoaiPhong: reader.GetString(1),
            tenLoaiPhong: reader.GetString(2),
            sucChuaToiDa: reader.GetInt32(3),
            giaThueThang: reader.GetDecimal(4),
            moTa: reader.IsDBNull(5) ? null : reader.GetString(5));
    }
}
