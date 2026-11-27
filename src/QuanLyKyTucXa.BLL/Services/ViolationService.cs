using QuanLyKyTucXa.BLL.Common;
using QuanLyKyTucXa.Domain.Contracts;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Events;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Dịch vụ quản lý Vi phạm kỷ luật & Sự cố (TV1): phát ViolationRecordedEvent sang phân hệ TV2 qua IDomainEventDispatcher.
/// </summary>
public class ViolationService
{
    private readonly IViPhamRepository _viPhamRepository;
    private readonly IHopDongRepository _hopDongRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly AuthorizationGuard _guard;

    public ViolationService(
        IViPhamRepository viPhamRepository,
        IHopDongRepository hopDongRepository,
        IUnitOfWork unitOfWork,
        IDomainEventDispatcher eventDispatcher,
        AuthorizationGuard guard)
    {
        _viPhamRepository = viPhamRepository ?? throw new ArgumentNullException(nameof(viPhamRepository));
        _hopDongRepository = hopDongRepository ?? throw new ArgumentNullException(nameof(hopDongRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _eventDispatcher = eventDispatcher ?? throw new ArgumentNullException(nameof(eventDispatcher));
        _guard = guard ?? throw new ArgumentNullException(nameof(guard));
    }

    public IReadOnlyList<ViPhamKyLuat> GetAllViolations() => _viPhamRepository.GetAll();

    public IReadOnlyList<ViPhamKyLuat> GetByStudent(int sinhVienId) => _viPhamRepository.GetBySinhVienId(sinhVienId);

    public IReadOnlyList<ViPhamKyLuat> GetByContract(int hopDongId) => _viPhamRepository.GetByHopDongId(hopDongId);

    public int RecordViolation(
        int hopDongId,
        string loaiViPham,
        string moTa,
        DateTime ngayViPham,
        decimal mucPhat)
    {
        var currentUser = _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong);

        if (string.IsNullOrWhiteSpace(loaiViPham))
            throw new ValidationException("Loại vi phạm không được để trống.");
        if (string.IsNullOrWhiteSpace(moTa))
            throw new ValidationException("Mô tả vi phạm không được để trống.");
        if (mucPhat < 0)
            throw new ValidationException("Mức phạt không được âm.");

        var contract = _hopDongRepository.GetById(hopDongId)
            ?? throw new NotFoundException("Hợp đồng", hopDongId);

        if (contract.TrangThai is TrangThaiHopDong.DaThanhLy or TrangThaiHopDong.DaHuy)
            throw new BusinessRuleException($"Không thể ghi nhận vi phạm cho hợp đồng đã kết thúc ({contract.TrangThai}).");

        var violation = new ViPhamKyLuat(
            sinhVienId: contract.SinhVienId,
            hopDongId: contract.Id,
            nguoiGhiNhanId: currentUser.Id,
            loaiViPham: loaiViPham,
            moTa: moTa,
            ngayViPham: ngayViPham,
            mucPhat: mucPhat);

        var ownsTransaction = !_unitOfWork.IsInTransaction;
        if (ownsTransaction)
            _unitOfWork.BeginTransaction();

        try
        {
            var violationId = _viPhamRepository.Add(violation);

            if (mucPhat > 0)
            {
                _eventDispatcher.Dispatch(new ViolationRecordedEvent(
                    viPhamId: violationId,
                    sinhVienId: contract.SinhVienId,
                    hopDongId: contract.Id,
                    loaiViPham: violation.LoaiViPham,
                    moTa: violation.MoTa,
                    mucPhat: violation.MucPhat,
                    ngayViPham: violation.NgayViPham,
                    nguoiGhiNhanId: currentUser.Id));
            }

            if (ownsTransaction)
                _unitOfWork.Commit();

            return violationId;
        }
        catch
        {
            if (ownsTransaction)
                _unitOfWork.Rollback();
            throw;
        }
    }

    public void MarkBilled(int viPhamId, int hoaDonId)
    {
        _guard.RequireRole(VaiTroType.Admin, VaiTroType.QuanLyPhong, VaiTroType.KeToanDichVu);

        var violation = _viPhamRepository.GetById(viPhamId)
            ?? throw new NotFoundException("Vi phạm kỷ luật", viPhamId);

        violation.DanhDauDaChuyenHoaDon(hoaDonId);
        _viPhamRepository.Update(violation);
    }
}
