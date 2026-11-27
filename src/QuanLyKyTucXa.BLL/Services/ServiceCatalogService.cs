using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.Domain.Contracts.Repositories;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Exceptions;

namespace QuanLyKyTucXa.BLL.Services;

/// <summary>
/// Service quản lý danh mục dịch vụ và biểu giá (TV2).
/// </summary>
public class ServiceCatalogService
{
    private readonly IDichVuRepository _dichVuRepository;

    public ServiceCatalogService(IDichVuRepository dichVuRepository)
    {
        _dichVuRepository = dichVuRepository ?? throw new ArgumentNullException(nameof(dichVuRepository));
    }

    public IReadOnlyList<DichVu> GetAll(bool onlyActive = false)
    {
        return _dichVuRepository.GetAll(onlyActive);
    }

    public IReadOnlyList<DichVu> Search(string? keyword, bool onlyActive = false)
    {
        var items = _dichVuRepository.GetAll(onlyActive);
        if (string.IsNullOrWhiteSpace(keyword))
            return items;

        var normalized = keyword.Trim();
        return items
            .Where(d => d.MaDichVu.Contains(normalized, StringComparison.OrdinalIgnoreCase)
                     || d.TenDichVu.Contains(normalized, StringComparison.OrdinalIgnoreCase)
                     || d.DonViTinh.Contains(normalized, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public DichVu GetById(int id)
    {
        if (id <= 0)
            throw new ValidationException("Id dịch vụ không hợp lệ.");

        return _dichVuRepository.GetById(id)
            ?? throw new NotFoundException("Dịch vụ", id);
    }

    public DichVu? GetByCode(string maDichVu)
    {
        if (string.IsNullOrWhiteSpace(maDichVu))
            return null;

        return _dichVuRepository.GetByCode(maDichVu.Trim().ToUpperInvariant());
    }

    public DichVu Create(
        string maDichVu,
        string tenDichVu,
        string donViTinh,
        decimal donGia,
        bool laDichVuBatBuoc = false,
        bool dangApDung = true)
    {
        ValidateInput(maDichVu, tenDichVu, donViTinh, donGia, requireCode: true);

        var normalizedCode = maDichVu.Trim().ToUpperInvariant();
        if (_dichVuRepository.GetByCode(normalizedCode) is not null)
        {
            throw new BusinessRuleException($"Mã dịch vụ '{normalizedCode}' đã tồn tại trong hệ thống.");
        }

        var entity = new DichVu(normalizedCode, tenDichVu, donViTinh, donGia, laDichVuBatBuoc, dangApDung);
        _dichVuRepository.Add(entity);
        return entity;
    }

    public DichVu Update(
        int id,
        string tenDichVu,
        string donViTinh,
        decimal donGia,
        bool laDichVuBatBuoc,
        bool dangApDung)
    {
        var existing = GetById(id);
        ValidateInput(existing.MaDichVu, tenDichVu, donViTinh, donGia, requireCode: false);

        existing.CapNhat(tenDichVu, donViTinh, donGia, laDichVuBatBuoc, dangApDung);
        _dichVuRepository.Update(existing);
        return existing;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);

        try
        {
            _dichVuRepository.Delete(existing.Id);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new BusinessRuleException(
                $"Không thể xóa dịch vụ '{existing.MaDichVu}' vì đã phát sinh trong hóa đơn. Hãy tắt trạng thái 'Đang áp dụng' thay thế.");
        }
    }

    private static void ValidateInput(string maDichVu, string tenDichVu, string donViTinh, decimal donGia, bool requireCode)
    {
        var errors = new Dictionary<string, string>();

        if (requireCode && string.IsNullOrWhiteSpace(maDichVu))
            errors["MaDichVu"] = "Mã dịch vụ không được để trống.";
        else if (requireCode && maDichVu.Trim().Length > 20)
            errors["MaDichVu"] = "Mã dịch vụ không được vượt quá 20 ký tự.";

        if (string.IsNullOrWhiteSpace(tenDichVu))
            errors["TenDichVu"] = "Tên dịch vụ không được để trống.";
        else if (tenDichVu.Trim().Length > 120)
            errors["TenDichVu"] = "Tên dịch vụ không được vượt quá 120 ký tự.";

        if (string.IsNullOrWhiteSpace(donViTinh))
            errors["DonViTinh"] = "Đơn vị tính không được để trống.";
        else if (donViTinh.Trim().Length > 30)
            errors["DonViTinh"] = "Đơn vị tính không được vượt quá 30 ký tự.";

        if (donGia < 0)
            errors["DonGia"] = "Đơn giá không được nhỏ hơn 0.";

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors.Values), errors);
        }
    }
}
