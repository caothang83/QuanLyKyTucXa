using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ quản lý Tòa nhà, Loại phòng và Phòng/Giường (phân hệ TV1).
/// </summary>
public class RoomManagementService
{
    private readonly IToaNhaRepository _toaNhaRepository;
    private readonly IPhongRepository _phongRepository;
    private readonly AuthorizationGuard _guard;

    public RoomManagementService(
        IToaNhaRepository toaNhaRepository,
        IPhongRepository phongRepository,
        AuthorizationGuard guard)
    {
        _toaNhaRepository = toaNhaRepository ?? throw new ArgumentNullException(nameof(toaNhaRepository));
        _phongRepository = phongRepository ?? throw new ArgumentNullException(nameof(phongRepository));
        _guard = guard ?? throw new ArgumentNullException(nameof(guard));
    }

    public IReadOnlyList<ToaNha> GetAllBuildings() => _toaNhaRepository.GetAll();

    public IReadOnlyList<LoaiPhong> GetAllRoomTypes() => _phongRepository.GetAllLoaiPhongs();

    public IReadOnlyList<Phong> GetRoomsByBuilding(int toaNhaId) => _phongRepository.GetByToaNhaId(toaNhaId);

    public IReadOnlyList<Phong> SearchRooms(int? toaNhaId, TrangThaiPhong? trangThai, string? keyword)
        => _phongRepository.Search(toaNhaId, trangThai, keyword);

    public int CreateBuilding(string maToaNha, string tenToaNha, int soTang, string gioiTinhQuyDinh, string? moTa = null)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(maToaNha) || string.IsNullOrWhiteSpace(tenToaNha))
            throw new ValidationException("Mã tòa nhà và tên tòa nhà không được để trống.");
        if (soTang <= 0)
            throw new ValidationException("Số tầng phải lớn hơn 0.");

        var normalizedCode = maToaNha.Trim().ToUpperInvariant();
        if (_toaNhaRepository.GetByCode(normalizedCode) is not null)
            throw new BusinessRuleException($"Mã tòa nhà '{normalizedCode}' đã tồn tại.");

        var entity = new ToaNha(normalizedCode, tenToaNha, soTang, gioiTinhQuyDinh, moTa);
        return _toaNhaRepository.Add(entity);
    }

    public void UpdateBuilding(int id, string tenToaNha, int soTang, string gioiTinhQuyDinh, string? moTa = null)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(tenToaNha))
            throw new ValidationException("Tên tòa nhà không được để trống.");
        if (soTang <= 0)
            throw new ValidationException("Số tầng phải lớn hơn 0.");

        var building = _toaNhaRepository.GetById(id)
            ?? throw new NotFoundException("Tòa nhà", id);

        building.CapNhat(tenToaNha, soTang, gioiTinhQuyDinh, moTa);
        _toaNhaRepository.Update(building);
    }

    public void DeleteBuilding(int id)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        _ = _toaNhaRepository.GetById(id) ?? throw new NotFoundException("Tòa nhà", id);

        if (_phongRepository.GetByToaNhaId(id).Count > 0)
            throw new BusinessRuleException("Không thể xóa tòa nhà đang có phòng. Vui lòng xóa hoặc chuyển phòng trước.");

        _toaNhaRepository.Delete(id);
    }

    public int CreateRoom(string maPhong, string soPhong, int toaNhaId, int loaiPhongId, int tang, int? sucChuaOverride = null, decimal? giaThueOverride = null)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(maPhong) || string.IsNullOrWhiteSpace(soPhong))
            throw new ValidationException("Mã phòng và số phòng không được để trống.");

        var building = _toaNhaRepository.GetById(toaNhaId)
            ?? throw new NotFoundException("Tòa nhà", toaNhaId);

        if (tang <= 0 || tang > building.SoTang)
            throw new ValidationException($"Tầng phải nằm trong khoảng 1 đến {building.SoTang}.");

        var roomType = _phongRepository.GetLoaiPhongById(loaiPhongId)
            ?? throw new NotFoundException("Loại phòng", loaiPhongId);

        var normalizedCode = maPhong.Trim().ToUpperInvariant();
        if (_phongRepository.GetByCode(normalizedCode) is not null)
            throw new BusinessRuleException($"Mã phòng '{normalizedCode}' đã tồn tại.");

        var sucChua = sucChuaOverride ?? roomType.SucChuaToiDa;
        var giaThue = giaThueOverride ?? roomType.GiaThueThang;
        if (sucChua <= 0)
            throw new ValidationException("Sức chứa phòng phải lớn hơn 0.");
        if (giaThue < 0)
            throw new ValidationException("Giá thuê tháng không được âm.");

        var room = new Phong(normalizedCode, soPhong, toaNhaId, loaiPhongId, tang, sucChua, giaThue);
        return _phongRepository.Add(room);
    }

    public void SetMaintenance(int phongId, bool isMaintenance)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        var room = _phongRepository.GetById(phongId)
            ?? throw new NotFoundException("Phòng", phongId);

        try
        {
            if (isMaintenance)
                room.ChuyenBaoTri();
            else
                room.KetThucBaoTri();
        }
        catch (InvalidOperationException ex)
        {
            throw new BusinessRuleException(ex.Message);
        }

        _phongRepository.Update(room);
    }

    public void DeleteRoom(int phongId)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        var room = _phongRepository.GetById(phongId)
            ?? throw new NotFoundException("Phòng", phongId);

        if (room.SoNguoiDangO > 0)
            throw new BusinessRuleException($"Không thể xóa phòng {room.MaPhong} vì đang có {room.SoNguoiDangO} sinh viên lưu trú.");

        _phongRepository.Delete(phongId);
    }
}
