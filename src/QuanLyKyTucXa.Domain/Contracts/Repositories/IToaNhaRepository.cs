using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IToaNhaRepository
{
    ToaNha? GetById(int id);
    ToaNha? GetByCode(string maToaNha);
    IReadOnlyList<ToaNha> GetAll();
    int Add(ToaNha toaNha);
    void Update(ToaNha toaNha);
    void Delete(int id);
}
