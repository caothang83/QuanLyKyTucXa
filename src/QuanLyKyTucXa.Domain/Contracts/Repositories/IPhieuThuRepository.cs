using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IPhieuThuRepository
{
    PhieuThu? GetById(int id);
    IReadOnlyList<PhieuThu> GetByHoaDonId(int hoaDonId);
    IReadOnlyList<PhieuThu> GetByDateRange(DateTime tuNgay, DateTime denNgay);
    int Add(PhieuThu phieuThu);
}
