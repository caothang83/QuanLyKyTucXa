using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface ISinhVienRepository
{
    SinhVien? GetById(int id);
    SinhVien? GetByMaSinhVien(string maSinhVien);
    IReadOnlyList<SinhVien> GetAll();
    IReadOnlyList<SinhVien> Search(string? keyword, string? khoa, string? gioiTinh, bool? dienChinhSach);
    int Add(SinhVien sinhVien);
    void Update(SinhVien sinhVien);
    void Delete(int id);
}
