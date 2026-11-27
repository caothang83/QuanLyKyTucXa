using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface INguoiDungRepository
{
    NguoiDung? GetById(int id);
    NguoiDung? GetByUsername(string tenDangNhap);
    IReadOnlyList<NguoiDung> GetAll();
    IReadOnlyList<VaiTro> GetAllRoles();
    int Add(NguoiDung nguoiDung);
    void Update(NguoiDung nguoiDung);
    void Delete(int id);
}
