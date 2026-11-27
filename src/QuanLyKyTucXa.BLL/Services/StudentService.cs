using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ quản lý hồ sơ Sinh viên (phân hệ TV1).
/// </summary>
public class StudentService
{
    private readonly ISinhVienRepository _sinhVienRepository;
    private readonly AuthorizationGuard _guard;

    public StudentService(ISinhVienRepository sinhVienRepository, AuthorizationGuard guard)
    {
        _sinhVienRepository = sinhVienRepository ?? throw new ArgumentNullException(nameof(sinhVienRepository));
        _guard = guard ?? throw new ArgumentNullException(nameof(guard));
    }

    public IReadOnlyList<SinhVien> GetAllStudents() => _sinhVienRepository.GetAll();

    public SinhVien? GetById(int id) => _sinhVienRepository.GetById(id);

    public IReadOnlyList<SinhVien> SearchStudents(string? keyword, string? khoa, string? gioiTinh, bool? dienChinhSach)
        => _sinhVienRepository.Search(keyword, khoa, gioiTinh, dienChinhSach);

    public int CreateStudent(
        string maSinhVien,
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        string cccd,
        string? soDienThoai = null,
        string? email = null,
        string? khoa = null,
        string? lop = null,
        string? queQuan = null,
        bool dienChinhSach = false)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        ValidateCommon(hoTen, ngaySinh, gioiTinh, cccd);
        if (string.IsNullOrWhiteSpace(maSinhVien))
            throw new ValidationException("Mã sinh viên không được để trống.");

        var normalizedCode = maSinhVien.Trim().ToUpperInvariant();
        if (_sinhVienRepository.GetByMaSinhVien(normalizedCode) is not null)
            throw new BusinessRuleException($"Mã sinh viên '{normalizedCode}' đã tồn tại trong hệ thống.");

        var entity = new SinhVien(
            normalizedCode, hoTen, ngaySinh, gioiTinh, cccd,
            soDienThoai, email, khoa, lop, queQuan, dienChinhSach);

        return _sinhVienRepository.Add(entity);
    }

    public void UpdateStudent(
        int id,
        string hoTen,
        DateTime ngaySinh,
        string gioiTinh,
        string cccd,
        string? soDienThoai,
        string? email,
        string? khoa,
        string? lop,
        string? queQuan,
        bool dienChinhSach)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        ValidateCommon(hoTen, ngaySinh, gioiTinh, cccd);

        var student = _sinhVienRepository.GetById(id)
            ?? throw new NotFoundException("Sinh viên", id);

        student.CapNhatHoSo(hoTen, ngaySinh, gioiTinh, cccd, soDienThoai, email, khoa, lop, queQuan, dienChinhSach);
        _sinhVienRepository.Update(student);
    }

    public void DeleteStudent(int id)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        _ = _sinhVienRepository.GetById(id) ?? throw new NotFoundException("Sinh viên", id);
        _sinhVienRepository.Delete(id);
    }

    private static void ValidateCommon(string hoTen, DateTime ngaySinh, string gioiTinh, string cccd)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ValidationException("Họ tên sinh viên không được để trống.");
        if (ngaySinh.Date >= DateTime.Today)
            throw new ValidationException("Ngày sinh phải trước ngày hiện tại.");
        if (string.IsNullOrWhiteSpace(gioiTinh))
            throw new ValidationException("Vui lòng chọn giới tính.");
        if (string.IsNullOrWhiteSpace(cccd) || cccd.Trim().Length < 9)
            throw new ValidationException("Số CCCD không hợp lệ (tối thiểu 9 ký tự).");
    }
}
