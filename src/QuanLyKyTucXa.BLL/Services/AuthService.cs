using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ xác thực đăng nhập, đổi mật khẩu và quản lý tài khoản phân quyền (RBAC).
/// </summary>
public class AuthService
{
    private const int MinPasswordLength = 6;

    private readonly INguoiDungRepository _nguoiDungRepository;
    private readonly PasswordHasher _passwordHasher;
    private readonly AuthorizationGuard _guard;

    public AuthService(
        INguoiDungRepository nguoiDungRepository,
        PasswordHasher passwordHasher,
        AuthorizationGuard guard)
    {
        _nguoiDungRepository = nguoiDungRepository ?? throw new ArgumentNullException(nameof(nguoiDungRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _guard = guard ?? throw new ArgumentNullException(nameof(guard));
    }

    public NguoiDung? CurrentUser => _guard.CurrentUser;

    public NguoiDung Login(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new ValidationException("Vui lòng nhập tên đăng nhập.");
        if (string.IsNullOrWhiteSpace(matKhau))
            throw new ValidationException("Vui lòng nhập mật khẩu.");

        var user = _nguoiDungRepository.GetByUsername(tenDangNhap.Trim());
        if (user is null || !_passwordHasher.Verify(matKhau, user.MatKhauHash))
            throw new UnauthorizedAccessAppException("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (!user.DangHoatDong)
            throw new UnauthorizedAccessAppException("Tài khoản này đã bị khóa. Vui lòng liên hệ Quản trị viên.");

        _guard.SetCurrentUser(user);
        return user;
    }

    public void Logout()
    {
        _guard.Clear();
    }

    public void ChangePassword(string matKhauCu, string matKhauMoi)
    {
        var current = _guard.RequireAuthenticated();

        if (string.IsNullOrWhiteSpace(matKhauCu))
            throw new ValidationException("Vui lòng nhập mật khẩu hiện tại.");
        ValidatePasswordStrength(matKhauMoi);

        if (!_passwordHasher.Verify(matKhauCu, current.MatKhauHash))
            throw new BusinessRuleException("Mật khẩu hiện tại không chính xác.");

        current.DoiMatKhauHash(_passwordHasher.Hash(matKhauMoi));
        _nguoiDungRepository.Update(current);
    }

    public IReadOnlyList<NguoiDung> GetAllUsers(string? keyword = null, VaiTroType? loaiVaiTro = null)
    {
        _guard.RequireRole(VaiTroType.Admin);

        var users = _nguoiDungRepository.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            users = users.Where(u =>
                u.TenDangNhap.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.HoTen.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (u.Email?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (loaiVaiTro.HasValue)
        {
            users = users.Where(u => u.LoaiVaiTro == loaiVaiTro.Value);
        }

        return users.ToList();
    }

    public IReadOnlyList<VaiTro> GetAllRoles()
    {
        _guard.RequireRole(VaiTroType.Admin);
        return _nguoiDungRepository.GetAllRoles();
    }

    public int CreateUser(
        string tenDangNhap,
        string matKhau,
        string hoTen,
        int vaiTroId,
        string? email = null,
        string? soDienThoai = null)
    {
        _guard.RequireRole(VaiTroType.Admin);

        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new ValidationException("Tên đăng nhập không được để trống.");
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ValidationException("Họ tên không được để trống.");
        ValidatePasswordStrength(matKhau);

        var normalizedUsername = tenDangNhap.Trim();
        if (_nguoiDungRepository.GetByUsername(normalizedUsername) is not null)
            throw new BusinessRuleException($"Tên đăng nhập '{normalizedUsername}' đã tồn tại.");

        var role = ResolveRole(vaiTroId);
        var hash = _passwordHasher.Hash(matKhau);
        var entity = new NguoiDung(
            tenDangNhap: normalizedUsername,
            matKhauHash: hash,
            hoTen: hoTen.Trim(),
            vaiTroId: role.Id,
            loaiVaiTro: role.LoaiVaiTro,
            email: email,
            soDienThoai: soDienThoai,
            dangHoatDong: true);

        return _nguoiDungRepository.Add(entity);
    }

    public void UpdateUser(int userId, string hoTen, int vaiTroId, string? email = null, string? soDienThoai = null)
    {
        _guard.RequireRole(VaiTroType.Admin);

        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ValidationException("Họ tên không được để trống.");

        var user = _nguoiDungRepository.GetById(userId)
            ?? throw new NotFoundException("Người dùng", userId);

        var role = ResolveRole(vaiTroId);
        user.CapNhatThongTin(hoTen.Trim(), role.Id, role.LoaiVaiTro, email, soDienThoai);
        _nguoiDungRepository.Update(user);
    }

    public void ResetPassword(int userId, string matKhauMoi)
    {
        _guard.RequireRole(VaiTroType.Admin);
        ValidatePasswordStrength(matKhauMoi);

        var user = _nguoiDungRepository.GetById(userId)
            ?? throw new NotFoundException("Người dùng", userId);

        user.DoiMatKhauHash(_passwordHasher.Hash(matKhauMoi));
        _nguoiDungRepository.Update(user);
    }

    public void SetUserActiveStatus(int userId, bool dangHoatDong)
    {
        var current = _guard.RequireRole(VaiTroType.Admin);

        if (!dangHoatDong && current.Id == userId)
            throw new BusinessRuleException("Bạn không thể tự khóa tài khoản đang đăng nhập.");

        var user = _nguoiDungRepository.GetById(userId)
            ?? throw new NotFoundException("Người dùng", userId);

        user.DatTrangThaiHoatDong(dangHoatDong);
        _nguoiDungRepository.Update(user);
    }

    private VaiTro ResolveRole(int vaiTroId)
    {
        var role = _nguoiDungRepository.GetAllRoles().FirstOrDefault(r => r.Id == vaiTroId);
        if (role is null)
            throw new NotFoundException("Vai trò", vaiTroId);

        return role;
    }

    private static void ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
            throw new ValidationException($"Mật khẩu phải có ít nhất {MinPasswordLength} ký tự.");
    }
}
