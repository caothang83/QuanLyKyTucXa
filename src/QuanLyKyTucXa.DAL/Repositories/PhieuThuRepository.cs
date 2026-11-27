using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.DAL.Database;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.DAL.Repositories;

/// <summary>
/// Repository thao tác bảng PHIEU_THU (Parameterized SQL 100%).
/// </summary>
public class PhieuThuRepository : IPhieuThuRepository
{
    private readonly SqlUnitOfWork _unitOfWork;

    public PhieuThuRepository(SqlUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public PhieuThu? GetById(int id)
    {
        const string sql = @"
            SELECT Id, MaPhieuThu, HoaDonId, NguoiThuId, NgayThu, SoTienThu, PhuongThucThanhToan, GhiChu
            FROM PHIEU_THU
            WHERE Id = @Id;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapPhieuThu(reader) : null;
    }

    public IReadOnlyList<PhieuThu> GetByHoaDonId(int hoaDonId)
    {
        const string sql = @"
            SELECT Id, MaPhieuThu, HoaDonId, NguoiThuId, NgayThu, SoTienThu, PhuongThucThanhToan, GhiChu
            FROM PHIEU_THU
            WHERE HoaDonId = @HoaDonId
            ORDER BY NgayThu ASC, Id ASC;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@HoaDonId", hoaDonId);

        using var reader = cmd.ExecuteReader();
        var result = new List<PhieuThu>();
        while (reader.Read())
        {
            result.Add(MapPhieuThu(reader));
        }

        return result;
    }

    public IReadOnlyList<PhieuThu> GetByDateRange(DateTime tuNgay, DateTime denNgay)
    {
        const string sql = @"
            SELECT Id, MaPhieuThu, HoaDonId, NguoiThuId, NgayThu, SoTienThu, PhuongThucThanhToan, GhiChu
            FROM PHIEU_THU
            WHERE NgayThu >= @TuNgay AND NgayThu <= @DenNgay
            ORDER BY NgayThu DESC, Id DESC;";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay);

        using var reader = cmd.ExecuteReader();
        var result = new List<PhieuThu>();
        while (reader.Read())
        {
            result.Add(MapPhieuThu(reader));
        }

        return result;
    }

    public int Add(PhieuThu phieuThu)
    {
        ArgumentNullException.ThrowIfNull(phieuThu);

        const string sql = @"
            INSERT INTO PHIEU_THU
                (MaPhieuThu, HoaDonId, NguoiThuId, NgayThu, SoTienThu, PhuongThucThanhToan, GhiChu, NgayTao)
            OUTPUT INSERTED.Id
            VALUES
                (@MaPhieuThu, @HoaDonId, @NguoiThuId, @NgayThu, @SoTienThu, @PhuongThucThanhToan, @GhiChu, @NgayTao);";

        using var cmd = _unitOfWork.CreateCommand(sql);
        cmd.Parameters.AddWithValue("@MaPhieuThu", phieuThu.MaPhieuThu);
        cmd.Parameters.AddWithValue("@HoaDonId", phieuThu.HoaDonId);
        cmd.Parameters.AddWithValue("@NguoiThuId", phieuThu.NguoiThuId);
        cmd.Parameters.AddWithValue("@NgayThu", phieuThu.NgayThu);
        cmd.Parameters.AddWithValue("@SoTienThu", phieuThu.SoTienThu);
        cmd.Parameters.AddWithValue("@PhuongThucThanhToan", phieuThu.PhuongThucThanhToan);
        cmd.Parameters.AddWithValue("@GhiChu", (object?)phieuThu.GhiChu ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@NgayTao", phieuThu.NgayTao);

        var id = Convert.ToInt32(cmd.ExecuteScalar());
        phieuThu.GanId(id);
        return id;
    }

    private static PhieuThu MapPhieuThu(SqlDataReader reader)
    {
        return new PhieuThu(
            maPhieuThu: reader.GetString(1),
            hoaDonId: reader.GetInt32(2),
            nguoiThuId: reader.GetInt32(3),
            ngayThu: reader.GetDateTime(4),
            soTienThu: reader.GetDecimal(5),
            phuongThucThanhToan: reader.GetString(6),
            ghiChu: reader.IsDBNull(7) ? null : reader.GetString(7),
            id: reader.GetInt32(0));
    }
}
