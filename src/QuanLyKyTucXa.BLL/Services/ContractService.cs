using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.BLL.Patterns.State;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ nghiệp vụ Hợp đồng lưu trú (TV1): áp dụng State Pattern, ACID Transaction,
/// phát ContractCreatedEvent và cung cấp IContractQueryService cho phân hệ TV2.
/// </summary>
public class ContractService : IContractQueryService
{
    private readonly IHopDongRepository _hopDongRepository;
    private readonly IPhongRepository _phongRepository;
    private readonly IToaNhaRepository _toaNhaRepository;
    private readonly ISinhVienRepository _sinhVienRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly AuthorizationGuard _guard;
    private readonly IBillingQueryService? _billingQueryService;

    public ContractService(
        IHopDongRepository hopDongRepository,
        IPhongRepository phongRepository,
        IToaNhaRepository toaNhaRepository,
        ISinhVienRepository sinhVienRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher,
        AuthorizationGuard guard,
        IBillingQueryService? billingQueryService = null)
    {
        _hopDongRepository = hopDongRepository ?? throw new ArgumentNullException(nameof(hopDongRepository));
        _phongRepository = phongRepository ?? throw new ArgumentNullException(nameof(phongRepository));
        _toaNhaRepository = toaNhaRepository ?? throw new ArgumentNullException(nameof(toaNhaRepository));
        _sinhVienRepository = sinhVienRepository ?? throw new ArgumentNullException(nameof(sinhVienRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _eventDispatcher = eventDispatcher ?? throw new ArgumentNullException(nameof(eventDispatcher));
        _guard = guard ?? throw new ArgumentNullException(nameof(guard));
        _billingQueryService = billingQueryService;
    }

    public IReadOnlyList<HopDong> GetAllContracts() => _hopDongRepository.GetAll();

    public IReadOnlyList<HopDong> GetContractsByStatus(TrangThaiHopDong trangThai)
        => _hopDongRepository.GetByTrangThai(trangThai);

    public IReadOnlyList<HopDong> GetExpiringContracts(int withinDays = 30)
        => _hopDongRepository.GetExpiringWithinDays(withinDays);

    public IReadOnlyList<LichSuChuyenPhong> GetTransferHistory(int hopDongId)
        => _hopDongRepository.GetLichSuChuyenPhong(hopDongId);

    public int CreateContract(
        string maHopDong,
        int sinhVienId,
        int phongId,
        DateTime ngayBatDau,
        DateTime ngayKetThuc,
        decimal tienCoc,
        string? ghiChu = null)
    {
        var currentUser = _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(maHopDong))
            throw new ValidationException("Mã hợp đồng không được để trống.");
        if (ngayKetThuc.Date <= ngayBatDau.Date)
            throw new ValidationException("Ngày kết thúc hợp đồng phải sau ngày bắt đầu.");
        if (tienCoc < 0)
            throw new ValidationException("Tiền cọc không được âm.");

        var student = _sinhVienRepository.GetById(sinhVienId)
            ?? throw new NotFoundException("Sinh viên", sinhVienId);

        if (_hopDongRepository.GetActiveBySinhVienId(sinhVienId) is not null)
            throw new BusinessRuleException($"Sinh viên '{student.HoTen}' ({student.MaSinhVien}) đang có hợp đồng hiệu lực.");

        var room = _phongRepository.GetById(phongId)
            ?? throw new NotFoundException("Phòng", phongId);

        ValidateRoomEligibility(room, student);

        var contract = new HopDong(
            maHopDong: maHopDong,
            sinhVienId: sinhVienId,
            phongId: phongId,
            nguoiLapId: currentUser.Id,
            ngayBatDau: ngayBatDau,
            ngayKetThuc: ngayKetThuc,
            tienCoc: tienCoc,
            giaThueThang: room.GiaThueThang,
            trangThai: TrangThaiHopDong.HieuLuc,
            ghiChu: ghiChu);

        return ExecuteInTransaction(() =>
        {
            var contractId = _hopDongRepository.Add(contract);
            room.TangSoNguoiO();
            _phongRepository.Update(room);

            _eventDispatcher.Dispatch(new ContractCreatedEvent(
                hopDongId: contractId,
                sinhVienId: sinhVienId,
                phongId: phongId,
                tienCoc: tienCoc,
                giaThueThang: room.GiaThueThang,
                ngayBatDau: ngayBatDau,
                nguoiLapId: currentUser.Id));

            return contractId;
        });
    }

    public void ExtendContract(int hopDongId, DateTime ngayKetThucMoi)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        var contract = _hopDongRepository.GetById(hopDongId)
            ?? throw new NotFoundException("Hợp đồng", hopDongId);

        var state = ContractStateResolver.Resolve(contract.TrangThai);
        state.GiaHan(contract, ngayKetThucMoi);
        _hopDongRepository.Update(contract);
    }

    public void TransferRoom(int hopDongId, int phongMoiId, string lyDo)
    {
        var currentUser = _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(lyDo))
            throw new ValidationException("Vui lòng nhập lý do chuyển phòng.");

        var contract = _hopDongRepository.GetById(hopDongId)
            ?? throw new NotFoundException("Hợp đồng", hopDongId);

        var student = _sinhVienRepository.GetById(contract.SinhVienId)
            ?? throw new NotFoundException("Sinh viên", contract.SinhVienId);

        var oldRoom = _phongRepository.GetById(contract.PhongId)
            ?? throw new NotFoundException("Phòng cũ", contract.PhongId);

        var newRoom = _phongRepository.GetById(phongMoiId)
            ?? throw new NotFoundException("Phòng mới", phongMoiId);

        ValidateRoomEligibility(newRoom, student);

        var state = ContractStateResolver.Resolve(contract.TrangThai);

        ExecuteInTransaction(() =>
        {
            var lichSu = state.ChuyenPhong(contract, phongMoiId, newRoom.GiaThueThang, lyDo, currentUser.Id);
            oldRoom.GiamSoNguoiO();
            newRoom.TangSoNguoiO();

            _phongRepository.Update(oldRoom);
            _phongRepository.Update(newRoom);
            _hopDongRepository.Update(contract);
            _hopDongRepository.AddLichSuChuyenPhong(lichSu);
            return 0;
        });
    }

    public void TerminateContract(int hopDongId, string? lyDo = null)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        var contract = _hopDongRepository.GetById(hopDongId)
            ?? throw new NotFoundException("Hợp đồng", hopDongId);

        if (_billingQueryService is not null && _billingQueryService.HasUnpaidDebt(hopDongId))
        {
            var debt = _billingQueryService.GetTotalUnpaidDebt(hopDongId);
            throw new BusinessRuleException(
                $"Không thể thanh lý hợp đồng '{contract.MaHopDong}' vì vẫn còn công nợ chưa thanh toán ({debt:#,##0} đ).");
        }

        var room = _phongRepository.GetById(contract.PhongId)
            ?? throw new NotFoundException("Phòng", contract.PhongId);

        var state = ContractStateResolver.Resolve(contract.TrangThai);

        ExecuteInTransaction(() =>
        {
            state.ThanhLy(contract, lyDo);
            room.GiamSoNguoiO();

            _hopDongRepository.Update(contract);
            _phongRepository.Update(room);
            return 0;
        });
    }

    public void MarkExpired(int hopDongId)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        var contract = _hopDongRepository.GetById(hopDongId)
            ?? throw new NotFoundException("Hợp đồng", hopDongId);

        var state = ContractStateResolver.Resolve(contract.TrangThai);
        state.DanhDauHetHan(contract);
        _hopDongRepository.Update(contract);
    }

    // ==================== IContractQueryService (cho TV2 gọi qua DI) ====================
    public HopDong? GetActiveContractByStudentId(int sinhVienId)
        => _hopDongRepository.GetActiveBySinhVienId(sinhVienId);

    public IReadOnlyList<HopDong> GetActiveContractsByRoomId(int phongId)
        => _hopDongRepository.GetActiveByPhongId(phongId);

    public IReadOnlyList<HopDong> GetAllActiveContracts()
        => _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc);

    public bool IsStudentPolicyEligible(int sinhVienId)
        => _sinhVienRepository.GetById(sinhVienId)?.DienChinhSach ?? false;

    public int CountActiveStudents()
        => _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc).Count;

    public int CountTotalBeds()
        => _phongRepository.GetAll().Sum(p => p.SucChua);

    public int CountOccupiedBeds()
        => _phongRepository.GetAll().Sum(p => p.SoNguoiDangO);

    public IReadOnlyList<BuildingLookupItem> GetBuildingLookups()
        => _toaNhaRepository.GetAll()
            .OrderBy(t => t.MaToaNha)
            .Select(t => new BuildingLookupItem(t.Id, t.MaToaNha, t.TenToaNha))
            .ToList();

    public IReadOnlyList<RoomLookupItem> GetRoomLookups(int? toaNhaId = null)
        => _phongRepository.Search(toaNhaId, null, null)
            .OrderBy(p => p.MaPhong)
            .Select(p => new RoomLookupItem(p.Id, p.ToaNhaId, p.MaPhong, p.SoPhong, p.GiaThueThang))
            .ToList();

    public IReadOnlyList<ActiveContractLookupItem> GetActiveContractLookups()
    {
        var activeContracts = _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc);
        var roomMap = _phongRepository.GetAll().ToDictionary(p => p.Id);
        var studentMap = _sinhVienRepository.GetAll().ToDictionary(s => s.Id);

        return activeContracts
            .OrderBy(c => c.MaHopDong)
            .Select(c =>
            {
                roomMap.TryGetValue(c.PhongId, out var room);
                studentMap.TryGetValue(c.SinhVienId, out var sv);
                return new ActiveContractLookupItem(
                    c.Id,
                    c.MaHopDong,
                    c.PhongId,
                    room?.MaPhong ?? $"P#{c.PhongId}",
                    c.SinhVienId,
                    sv?.MaSinhVien ?? $"SV#{c.SinhVienId}",
                    sv?.HoTen ?? string.Empty,
                    c.GiaThueThang,
                    sv?.DienChinhSach ?? false);
            })
            .ToList();
    }

    private void ValidateRoomEligibility(Phong room, SinhVien student)
    {
        if (!room.ConChoTrong)
            throw new BusinessRuleException($"Phòng '{room.MaPhong}' hiện không còn chỗ trống (Trạng thái: {room.TrangThai}).");

        var building = _toaNhaRepository.GetById(room.ToaNhaId);
        if (building is not null &&
            !building.GioiTinhQuyDinh.Equals("HonHop", StringComparison.OrdinalIgnoreCase))
        {
            var normalizedStudentGender = NormalizeGender(student.GioiTinh);
            var normalizedBuildingGender = NormalizeGender(building.GioiTinhQuyDinh);
            if (!normalizedStudentGender.Equals(normalizedBuildingGender, StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    $"Tòa nhà '{building.TenToaNha}' chỉ dành cho sinh viên giới tính '{building.GioiTinhQuyDinh}'.");
            }
        }
    }

    private static string NormalizeGender(string gender)
        => gender.Trim().Equals("Nữ", StringComparison.OrdinalIgnoreCase) ? "Nu" : gender.Trim();

    private T ExecuteInTransaction<T>(Func<T> action)
    {
        var ownsTransaction = !_unitOfWork.IsInTransaction;
        if (ownsTransaction)
            _unitOfWork.BeginTransaction();

        try
        {
            var result = action();
            if (ownsTransaction)
                _unitOfWork.Commit();
            return result;
        }
        catch
        {
            if (ownsTransaction)
                _unitOfWork.Rollback();
            throw;
        }
    }
}

/// <summary>
/// Cài đặt thuần đọc (Query) cho IContractQueryService nhằm phá Circular Dependency trong DI giữa ContractService ↔ BillingService.
/// </summary>
public class ContractQueryService : IContractQueryService
{
    private readonly IHopDongRepository _hopDongRepository;
    private readonly IPhongRepository _phongRepository;
    private readonly ISinhVienRepository _sinhVienRepository;
    private readonly IToaNhaRepository _toaNhaRepository;

    public ContractQueryService(
        IHopDongRepository hopDongRepository,
        IPhongRepository phongRepository,
        ISinhVienRepository sinhVienRepository,
        IToaNhaRepository toaNhaRepository)
    {
        _hopDongRepository = hopDongRepository ?? throw new ArgumentNullException(nameof(hopDongRepository));
        _phongRepository = phongRepository ?? throw new ArgumentNullException(nameof(phongRepository));
        _sinhVienRepository = sinhVienRepository ?? throw new ArgumentNullException(nameof(sinhVienRepository));
        _toaNhaRepository = toaNhaRepository ?? throw new ArgumentNullException(nameof(toaNhaRepository));
    }

    public HopDong? GetActiveContractByStudentId(int sinhVienId)
        => _hopDongRepository.GetActiveBySinhVienId(sinhVienId);

    public IReadOnlyList<HopDong> GetActiveContractsByRoomId(int phongId)
        => _hopDongRepository.GetActiveByPhongId(phongId);

    public IReadOnlyList<HopDong> GetAllActiveContracts()
        => _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc);

    public bool IsStudentPolicyEligible(int sinhVienId)
        => _sinhVienRepository.GetById(sinhVienId)?.DienChinhSach ?? false;

    public int CountActiveStudents()
        => _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc).Count;

    public int CountTotalBeds()
        => _phongRepository.GetAll().Sum(p => p.SucChua);

    public int CountOccupiedBeds()
        => _phongRepository.GetAll().Sum(p => p.SoNguoiDangO);

    public IReadOnlyList<BuildingLookupItem> GetBuildingLookups()
        => _toaNhaRepository.GetAll()
            .OrderBy(t => t.MaToaNha)
            .Select(t => new BuildingLookupItem(t.Id, t.MaToaNha, t.TenToaNha))
            .ToList();

    public IReadOnlyList<RoomLookupItem> GetRoomLookups(int? toaNhaId = null)
        => _phongRepository.Search(toaNhaId, null, null)
            .OrderBy(p => p.MaPhong)
            .Select(p => new RoomLookupItem(p.Id, p.ToaNhaId, p.MaPhong, p.SoPhong, p.GiaThueThang))
            .ToList();

    public IReadOnlyList<ActiveContractLookupItem> GetActiveContractLookups()
    {
        var activeContracts = _hopDongRepository.GetByTrangThai(TrangThaiHopDong.HieuLuc);
        var roomMap = _phongRepository.GetAll().ToDictionary(p => p.Id);
        var studentMap = _sinhVienRepository.GetAll().ToDictionary(s => s.Id);

        return activeContracts
            .OrderBy(c => c.MaHopDong)
            .Select(c =>
            {
                roomMap.TryGetValue(c.PhongId, out var room);
                studentMap.TryGetValue(c.SinhVienId, out var sv);
                return new ActiveContractLookupItem(
                    c.Id,
                    c.MaHopDong,
                    c.PhongId,
                    room?.MaPhong ?? $"P#{c.PhongId}",
                    c.SinhVienId,
                    sv?.MaSinhVien ?? $"SV#{c.SinhVienId}",
                    sv?.HoTen ?? string.Empty,
                    c.GiaThueThang,
                    sv?.DienChinhSach ?? false);
            })
            .ToList();
    }
}
