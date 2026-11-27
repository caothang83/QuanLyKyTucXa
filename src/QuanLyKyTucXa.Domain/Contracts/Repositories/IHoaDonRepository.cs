using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.Domain.Contracts.Repositories;

public interface IHoaDonRepository
{
    HoaDon? GetById(int id);
    HoaDon? GetByHopDongAndPeriod(int hopDongId, int thang, int nam);
    IReadOnlyList<HoaDon> GetAll();
    IReadOnlyList<HoaDon> GetByHopDongId(int hopDongId);
    IReadOnlyList<HoaDon> Search(int? thang, int? nam, TrangThaiHoaDon? trangThai, string? keyword);
    int Add(HoaDon hoaDon);
    void Update(HoaDon hoaDon);
    int AddChiTiet(ChiTietHoaDon chiTiet);
}
