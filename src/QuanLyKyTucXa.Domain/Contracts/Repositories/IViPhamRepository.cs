using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IViPhamRepository
{
    ViPhamKyLuat? GetById(int id);
    IReadOnlyList<ViPhamKyLuat> GetAll();
    IReadOnlyList<ViPhamKyLuat> GetBySinhVienId(int sinhVienId);
    IReadOnlyList<ViPhamKyLuat> GetByHopDongId(int hopDongId);
    IReadOnlyList<ViPhamKyLuat> GetUnbilledByHopDongId(int hopDongId);
    int Add(ViPhamKyLuat viPham);
    void Update(ViPhamKyLuat viPham);
}
