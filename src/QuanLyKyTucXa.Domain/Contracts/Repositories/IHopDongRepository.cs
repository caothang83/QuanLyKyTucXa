using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IHopDongRepository
{
    HopDong? GetById(int id);
    HopDong? GetActiveBySinhVienId(int sinhVienId);
    IReadOnlyList<HopDong> GetAll();
    IReadOnlyList<HopDong> GetByTrangThai(TrangThaiHopDong trangThai);
    IReadOnlyList<HopDong> GetActiveByPhongId(int phongId);
    IReadOnlyList<HopDong> GetExpiringWithinDays(int days);
    IReadOnlyList<LichSuChuyenPhong> GetLichSuChuyenPhong(int hopDongId);
    int Add(HopDong hopDong);
    void Update(HopDong hopDong);
    int AddLichSuChuyenPhong(LichSuChuyenPhong lichSu);
}
