using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IPhongRepository
{
    Phong? GetById(int id);
    Phong? GetByCode(string maPhong);
    IReadOnlyList<Phong> GetAll();
    IReadOnlyList<Phong> GetByToaNhaId(int toaNhaId);
    IReadOnlyList<Phong> Search(int? toaNhaId, TrangThaiPhong? trangThai, string? keyword);
    IReadOnlyList<LoaiPhong> GetAllLoaiPhongs();
    LoaiPhong? GetLoaiPhongById(int loaiPhongId);
    int Add(Phong phong);
    void Update(Phong phong);
    void Delete(int id);
}
