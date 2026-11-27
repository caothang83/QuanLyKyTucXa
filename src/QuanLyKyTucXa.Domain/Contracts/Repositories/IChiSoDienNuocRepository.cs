using QuanLyKyTucXa.Domain.Entities;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IChiSoDienNuocRepository
{
    ChiSoDienNuoc? GetById(int id);
    ChiSoDienNuoc? GetByPhongAndPeriod(int phongId, int thang, int nam);
    ChiSoDienNuoc? GetLatestByPhong(int phongId);
    IReadOnlyList<ChiSoDienNuoc> GetByPeriod(int thang, int nam, int? toaNhaId = null);
    int Add(ChiSoDienNuoc chiSo);
    void Update(ChiSoDienNuoc chiSo);
}
