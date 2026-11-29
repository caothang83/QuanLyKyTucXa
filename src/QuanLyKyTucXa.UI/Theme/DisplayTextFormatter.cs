using QuanLyKyTucXa.Domain.Enums;

namespace QuanLyKyTucXa.UI.Theme;

/// <summary>
/// Chuẩn hóa hiển thị nhãn tiếng Việt có dấu cho toàn bộ Enum/mã trạng thái trên giao diện.
/// </summary>
public static class DisplayTextFormatter
{
    public static string FormatVaiTro(VaiTroType vaiTro) => vaiTro switch
    {
        VaiTroType.Admin => "Quản trị viên",
        VaiTroType.QuanLyPhong => "Quản lý phòng",
        VaiTroType.KeToanDichVu => "Kế toán & Dịch vụ",
        _ => vaiTro.ToString()
    };

    public static string FormatTrangThaiPhong(TrangThaiPhong trangThai) => trangThai switch
    {
        TrangThaiPhong.ConTrong => "Còn trống",
        TrangThaiPhong.DaDay => "Đã đầy",
        TrangThaiPhong.BaoTri => "Đang bảo trì",
        _ => trangThai.ToString()
    };

    public static string FormatTrangThaiHopDong(TrangThaiHopDong trangThai) => trangThai switch
    {
        TrangThaiHopDong.HieuLuc => "Đang hiệu lực",
        TrangThaiHopDong.HetHan => "Đã hết hạn",
        TrangThaiHopDong.DaThanhLy => "Đã thanh lý",
        TrangThaiHopDong.DaHuy => "Đã hủy",
        _ => trangThai.ToString()
    };

    public static string FormatTrangThaiHoaDon(TrangThaiHoaDon trangThai) => trangThai switch
    {
        TrangThaiHoaDon.ChuaThanhToan => "Chưa thanh toán",
        TrangThaiHoaDon.ThanhToanMotPhan => "Thu một phần",
        TrangThaiHoaDon.DaThanhToan => "Đã thanh toán",
        TrangThaiHoaDon.QuaHan => "Quá hạn",
        TrangThaiHoaDon.DaHuy => "Đã hủy",
        _ => trangThai.ToString()
    };

    public static string FormatGioiTinhQuyDinh(string? raw) => raw?.Trim() switch
    {
        "Nam" => "Nam",
        "Nu" or "Nữ" => "Nữ",
        "HonHop" or "Hỗn hợp" => "Hỗn hợp",
        _ => raw ?? "Hỗn hợp"
    };

    public static string NormalizeGioiTinhToCode(string? display) => display?.Trim() switch
    {
        "Nam" => "Nam",
        "Nữ" or "Nu" => "Nu",
        _ => "HonHop"
    };

    public static string FormatPhuongThucThanhToan(string? raw) => raw?.Trim() switch
    {
        "TienMat" => "Tiền mặt",
        "ChuyenKhoan" => "Chuyển khoản",
        _ => raw ?? string.Empty
    };
}
