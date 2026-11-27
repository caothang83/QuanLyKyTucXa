using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Common;

/// <summary>
/// Bộ bảo vệ phân quyền RBAC tại tầng BLL/Service.
/// </summary>
public class AuthorizationGuard
{
    public NguoiDung? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null && CurrentUser.DangHoatDong;

    public void SetCurrentUser(NguoiDung? user)
    {
        CurrentUser = user;
    }

    public void Clear()
    {
        CurrentUser = null;
    }

    public NguoiDung RequireAuthenticated()
    {
        if (CurrentUser is null)
            throw new UnauthorizedAccessAppException("Vui lòng đăng nhập để thực hiện chức năng này.");

        if (!CurrentUser.DangHoatDong)
            throw new UnauthorizedAccessAppException("Tài khoản của bạn đã bị khóa.");

        return CurrentUser;
    }

    public NguoiDung RequireRole(params VaiTroType[] allowedRoles)
    {
        var user = RequireAuthenticated();

        if (allowedRoles is null || allowedRoles.Length == 0)
            return user;

        if (!allowedRoles.Contains(user.LoaiVaiTro))
        {
            throw new UnauthorizedAccessAppException(
                $"Tài khoản '{user.TenDangNhap}' ({user.LoaiVaiTro}) không có quyền thực hiện thao tác này.");
        }

        return user;
    }
}
