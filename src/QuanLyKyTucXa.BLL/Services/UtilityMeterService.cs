using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Service chốt và quản lý chỉ số điện nước theo kỳ tháng/năm (TV2).
/// </summary>
public class UtilityMeterService
{
    private readonly IChiSoDienNuocRepository _chiSoRepository;

    public UtilityMeterService(IChiSoDienNuocRepository chiSoRepository)
    {
        _chiSoRepository = chiSoRepository ?? throw new ArgumentNullException(nameof(chiSoRepository));
    }

    public IReadOnlyList<ChiSoDienNuoc> GetByPeriod(int thang, int nam, int? toaNhaId = null)
    {
        ValidatePeriod(thang, nam);
        return _chiSoRepository.GetByPeriod(thang, nam, toaNhaId);
    }

    public ChiSoDienNuoc? GetLatestByPhong(int phongId)
    {
        if (phongId <= 0)
            throw new ValidationException("Mã phòng không hợp lệ.");

        return _chiSoRepository.GetLatestByPhong(phongId);
    }

    public ChiSoDienNuoc RecordReading(
        int phongId,
        int thang,
        int nam,
        int chiSoDienCu,
        int chiSoDienMoi,
        int chiSoNuocCu,
        int chiSoNuocMoi,
        int nguoiChotId)
    {
        ValidatePeriod(thang, nam);
        ValidateReadingValues(phongId, chiSoDienCu, chiSoDienMoi, chiSoNuocCu, chiSoNuocMoi, nguoiChotId);

        if (_chiSoRepository.GetByPhongAndPeriod(phongId, thang, nam) is not null)
        {
            throw new BusinessRuleException($"Phòng ID {phongId} đã được chốt chỉ số điện nước kỳ {thang:D2}/{nam}.");
        }

        var entity = new ChiSoDienNuoc(
            phongId,
            thang,
            nam,
            chiSoDienCu,
            chiSoDienMoi,
            chiSoNuocCu,
            chiSoNuocMoi,
            DateTime.Now,
            nguoiChotId);

        _chiSoRepository.Add(entity);
        return entity;
    }

    public ChiSoDienNuoc UpdateReading(int id, int chiSoDienMoi, int chiSoNuocMoi)
    {
        if (id <= 0)
            throw new ValidationException("Id bản ghi chỉ số không hợp lệ.");

        var existing = _chiSoRepository.GetById(id)
            ?? throw new NotFoundException("Chỉ số điện nước", id);

        if (existing.DaLapHoaDon)
            throw new BusinessRuleException("Không thể chỉnh sửa chỉ số điện nước vì bản ghi đã được lập hóa đơn.");

        if (chiSoDienMoi < existing.ChiSoDienCu)
            throw new ValidationException("Chỉ số điện mới không được nhỏ hơn chỉ số điện cũ.");

        if (chiSoNuocMoi < existing.ChiSoNuocCu)
            throw new ValidationException("Chỉ số nước mới không được nhỏ hơn chỉ số nước cũ.");

        existing.CapNhatChiSo(chiSoDienMoi, chiSoNuocMoi);
        _chiSoRepository.Update(existing);
        return existing;
    }

    private static void ValidatePeriod(int thang, int nam)
    {
        if (thang < 1 || thang > 12)
            throw new ValidationException("Tháng phải nằm trong khoảng từ 1 đến 12.");

        if (nam < 2000 || nam > 2100)
            throw new ValidationException("Năm chốt chỉ số không hợp lệ.");
    }

    private static void ValidateReadingValues(
        int phongId,
        int chiSoDienCu,
        int chiSoDienMoi,
        int chiSoNuocCu,
        int chiSoNuocMoi,
        int nguoiChotId)
    {
        var errors = new Dictionary<string, string>();

        if (phongId <= 0)
            errors["PhongId"] = "Phòng không hợp lệ (Phòng ID phải lớn hơn 0).";
        if (nguoiChotId <= 0)
            errors["NguoiChotId"] = "Người chốt chỉ số không hợp lệ.";
        if (chiSoDienCu < 0)
            errors["ChiSoDienCu"] = "Chỉ số điện cũ không được âm.";
        if (chiSoDienMoi < chiSoDienCu)
            errors["ChiSoDienMoi"] = "Chỉ số điện mới không được nhỏ hơn chỉ số điện cũ.";
        if (chiSoNuocCu < 0)
            errors["ChiSoNuocCu"] = "Chỉ số nước cũ không được âm.";
        if (chiSoNuocMoi < chiSoNuocCu)
            errors["ChiSoNuocMoi"] = "Chỉ số nước mới không được nhỏ hơn chỉ số nước cũ.";

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors.Values), errors);
        }
    }
}
