using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IDichVuRepository
{
    DichVu? GetById(int id);
    DichVu? GetByCode(string maDichVu);
    IReadOnlyList<DichVu> GetAll(bool onlyActive = false);
    int Add(DichVu dichVu);
    void Update(DichVu dichVu);
    void Delete(int id);
}
