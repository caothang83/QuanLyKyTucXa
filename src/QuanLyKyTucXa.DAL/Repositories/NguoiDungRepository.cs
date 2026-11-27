using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository quản lý bảng NGUOI_DUNG và VAI_TRO sử dụng 100% Parameterized SQL.
/// </summary>
public class NguoiDungRepository : INguoiDungRepository
{
    private const string BaseSelectSql = @"
        SELECT nd.Id, nd.TenDangNhap, nd.MatKhauHash, nd.HoTen, nd.Email, nd.SoDienThoai,
               nd.VaiTroId, vt.LoaiVaiTro, nd.DangHoatDong
        FROM NGUOI_DUNG nd
        INNER JOIN VAI_TRO vt ON nd.VaiTroId = vt.Id";

    private readonly SqlUnitOfWork _unitOfWork;

    public NguoiDungRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public NguoiDung? GetById(int id)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE nd.Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapNguoiDung(reader) : null;
    }

    public NguoiDung? GetByUsername(string tenDangNhap)
    {
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} WHERE nd.TenDangNhap = @TenDangNhap");
        cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap.Trim());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapNguoiDung(reader) : null;
    }

    public IReadOnlyList<NguoiDung> GetAll()
    {
        var result = new List<NguoiDung>();
        using var cmd = _unitOfWork.CreateCommand($"{BaseSelectSql} ORDER BY nd.Id");
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(MapNguoiDung(reader));
        }

        return result;
    }

    public IReadOnlyList<VaiTro> GetAllRoles()
    {
        var result = new List<VaiTro>();
        using var cmd = _unitOfWork.CreateCommand(
            "SELECT Id, MaVaiTro, TenVaiTro, LoaiVaiTro, MoTa FROM VAI_TRO ORDER BY Id");
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            result.Add(new VaiTro(
                id: reader.GetInt32(0),
                maVaiTro: reader.GetString(1),
                tenVaiTro: reader.GetString(2),
                loaiVaiTro: (VaiTroType)reader.GetInt32(3),
                moTa: reader.IsDBNull(4) ? null : reader.GetString(4)));
        }

        return result;
    }

    public int Add(NguoiDung nguoiDung)
    {
        ArgumentNullException.ThrowIfNull(nguoiDung);

        const string sql = @"
            INSERT INTO NGUOI_DUNG (TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTroId, DangHoatDong)
            OUTPUT INSERTED.Id
            VALUES (@TenDangNhap, @MatKhauHash, @HoTen, @Email, @SoDienThoai, @VaiTroId, @DangHoatDong)";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@TenDangNhap", nguoiDung.TenDangNhap);
        cmd.Parameters.AddWithValue("@MatKhauHash", nguoiDung.MatKhauHash);
        cmd.Parameters.AddWithValue("@HoTen", nguoiDung.HoTen);
        cmd.Parameters.AddWithValue("@Email", (object?)nguoiDung.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@SoDienThoai", (object?)nguoiDung.SoDienThoai ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VaiTroId", nguoiDung.VaiTroId);
        cmd.Parameters.AddWithValue("@DangHoatDong", nguoiDung.DangHoatDong);

        var insertedId = Convert.ToInt32(cmd.ExecuteScalar());
        nguoiDung.GanId(insertedId);
        return insertedId;
    }

    public void Update(NguoiDung nguoiDung)
    {
        ArgumentNullException.ThrowIfNull(nguoiDung);

        const string sql = @"
            UPDATE NGUOI_DUNG
            SET MatKhauHash = @MatKhauHash,
                HoTen = @HoTen,
                Email = @Email,
                SoDienThoai = @SoDienThoai,
                VaiTroId = @VaiTroId,
                DangHoatDong = @DangHoatDong,
                NgayCapNhat = SYSDATETIME()
            WHERE Id = @Id";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", nguoiDung.Id);
        cmd.Parameters.AddWithValue("@MatKhauHash", nguoiDung.MatKhauHash);
        cmd.Parameters.AddWithValue("@HoTen", nguoiDung.HoTen);
        cmd.Parameters.AddWithValue("@Email", (object?)nguoiDung.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@SoDienThoai", (object?)nguoiDung.SoDienThoai ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VaiTroId", nguoiDung.VaiTroId);
        cmd.Parameters.AddWithValue("@DangHoatDong", nguoiDung.DangHoatDong);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = _unitOfWork.CreateCommand("DELETE FROM NGUOI_DUNG WHERE Id = @Id");
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static NguoiDung MapNguoiDung(SqlDataReader reader)
    {
        return new NguoiDung(
            id: reader.GetInt32(0),
            tenDangNhap: reader.GetString(1),
            matKhauHash: reader.GetString(2),
            hoTen: reader.GetString(3),
            email: reader.IsDBNull(4) ? null : reader.GetString(4),
            soDienThoai: reader.IsDBNull(5) ? null : reader.GetString(5),
            vaiTroId: reader.GetInt32(6),
            loaiVaiTro: (VaiTroType)reader.GetInt32(7),
            dangHoatDong: reader.GetBoolean(8));
    }
}
