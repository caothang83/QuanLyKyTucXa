using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository thao tác bảng DICH_VU (Parameterized SQL 100%).
/// </summary>
public class DichVuRepository : IDichVuRepository
{
    private readonly SqlUnitOfWork _unitOfWork;

    public DichVuRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public DichVu? GetById(int id)
    {
        const string sql = @"
            SELECT Id, MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung
            FROM DICH_VU
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapDichVu(reader) : null;
    }

    public DichVu? GetByCode(string maDichVu)
    {
        const string sql = @"
            SELECT Id, MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung
            FROM DICH_VU
            WHERE MaDichVu = @MaDichVu;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaDichVu", maDichVu.Trim().ToUpperInvariant());

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapDichVu(reader) : null;
    }

    public IReadOnlyList<DichVu> GetAll(bool onlyActive = false)
    {
        var sql = @"
            SELECT Id, MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung
            FROM DICH_VU"
            + (onlyActive ? " WHERE DangApDung = 1" : string.Empty)
            + " ORDER BY MaDichVu;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        using var reader = cmd.ExecuteReader();

        var result = new List<DichVu>();
        while (reader.Read())
        {
            result.Add(MapDichVu(reader));
        }

        return result;
    }

    public int Add(DichVu dichVu)
    {
        ArgumentNullException.ThrowIfNull(dichVu);

        const string sql = @"
            INSERT INTO DICH_VU (MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung, NgayTao)
            OUTPUT INSERTED.Id
            VALUES (@MaDichVu, @TenDichVu, @DonViTinh, @DonGia, @LaDichVuBatBuoc, @DangApDung, @NgayTao);";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaDichVu", dichVu.MaDichVu);
        cmd.Parameters.AddWithValue("@TenDichVu", dichVu.TenDichVu);
        cmd.Parameters.AddWithValue("@DonViTinh", dichVu.DonViTinh);
        cmd.Parameters.AddWithValue("@DonGia", dichVu.DonGia);
        cmd.Parameters.AddWithValue("@LaDichVuBatBuoc", dichVu.LaDichVuBatBuoc);
        cmd.Parameters.AddWithValue("@DangApDung", dichVu.DangApDung);
        cmd.Parameters.AddWithValue("@NgayTao", dichVu.NgayTao);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        dichVu.GanId(id);
        return id;
    }

    public void Update(DichVu dichVu)
    {
        ArgumentNullException.ThrowIfNull(dichVu);

        const string sql = @"
            UPDATE DICH_VU
            SET TenDichVu = @TenDichVu,
                DonViTinh = @DonViTinh,
                DonGia = @DonGia,
                LaDichVuBatBuoc = @LaDichVuBatBuoc,
                DangApDung = @DangApDung,
                NgayCapNhat = @NgayCapNhat
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", dichVu.Id);
        cmd.Parameters.AddWithValue("@TenDichVu", dichVu.TenDichVu);
        cmd.Parameters.AddWithValue("@DonViTinh", dichVu.DonViTinh);
        cmd.Parameters.AddWithValue("@DonGia", dichVu.DonGia);
        cmd.Parameters.AddWithValue("@LaDichVuBatBuoc", dichVu.LaDichVuBatBuoc);
        cmd.Parameters.AddWithValue("@DangApDung", dichVu.DangApDung);
        cmd.Parameters.AddWithValue("@NgayCapNhat", (object?)dichVu.NgayCapNhat ?? DateTime.Now);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM DICH_VU WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    private static DichVu MapDichVu(SqlDataReader reader)
    {
        return new DichVu(
            maDichVu: reader.GetString(1),
            tenDichVu: reader.GetString(2),
            donViTinh: reader.GetString(3),
            donGia: reader.GetDecimal(4),
            laDichVuBatBuoc: reader.GetBoolean(5),
            dangApDung: reader.GetBoolean(6),
            id: reader.GetInt32(0));
    }
}
