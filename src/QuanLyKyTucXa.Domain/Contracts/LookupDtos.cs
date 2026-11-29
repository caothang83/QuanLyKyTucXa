namespace QuanLyKyTucXa.Domain.Contracts;

/// <summary>
/// DTO chỉ đọc nhẹ phục vụ ComboBox chọn tòa nhà liên phân hệ (TV1 -> TV2).
/// </summary>
public sealed record BuildingLookupItem(int Id, string MaToaNha, string TenToaNha)
{
    public string DisplayText => $"{MaToaNha} - {TenToaNha}";
}

/// <summary>
/// DTO chỉ đọc nhẹ phục vụ ComboBox chọn phòng liên phân hệ (TV1 -> TV2).
/// </summary>
public sealed record RoomLookupItem(int Id, int ToaNhaId, string MaPhong, string SoPhong, decimal GiaThueThang)
{
    public string DisplayText => $"{MaPhong} (Phòng {SoPhong})";
}

/// <summary>
/// DTO chỉ đọc nhẹ phục vụ ComboBox chọn hợp đồng hiệu lực khi lập hóa đơn ở phân hệ TV2.
/// </summary>
public sealed record ActiveContractLookupItem(
    int HopDongId,
    string MaHopDong,
    int PhongId,
    string MaPhong,
    int SinhVienId,
    string MaSinhVien,
    string HoTenSinhVien,
    decimal GiaThueThang,
    bool DienChinhSach)
{
    public string DisplayText => $"{MaHopDong} — {MaSinhVien} ({HoTenSinhVien}) — {MaPhong}";
}
