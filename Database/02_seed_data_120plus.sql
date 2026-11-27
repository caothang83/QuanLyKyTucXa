-- ============================================================================
-- HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ - DỮ LIỆU MẪU (SEED DATA >= 120 BẢN GHI)
-- Yêu cầu: Chạy sau Database/01_schema_3nf.sql trên CSDL QuanLyKyTucXa
-- ============================================================================
-- Tài khoản đăng nhập demo (Mật khẩu mặc định chung: 123456)
--   1. admin   | Quản trị hệ thống  (VaiTroId = 1 - ADMIN)
--   2. quanly1 | Quản lý phòng A1/C1 (VaiTroId = 2 - QUAN_LY_PHONG)
--   3. quanly2 | Quản lý phòng B1    (VaiTroId = 2 - QUAN_LY_PHONG)
--   4. ketoan1 | Kế toán trưởng      (VaiTroId = 3 - KE_TOAN_DICH_VU)
--   5. ketoan2 | Nhân viên thu ngân  (VaiTroId = 3 - KE_TOAN_DICH_VU)
-- ============================================================================

USE QuanLyKyTucXa;
GO

SET NOCOUNT ON;
GO

-- ============================================================================
-- PHẦN 1: DỮ LIỆU MẪU LƯU TRÚ & NỘI TRÚ (TV1 - 90 BẢN GHI / 9 BẢNG)
-- ============================================================================

-- 1.1. VAI_TRO (3 bản ghi)
INSERT INTO VAI_TRO (Id, MaVaiTro, TenVaiTro, LoaiVaiTro, MoTa) VALUES
(1, N'ADMIN',           N'Quản trị hệ thống',         1, N'Toàn quyền cấu hình hệ thống, quản lý tài khoản và dữ liệu'),
(2, N'QUAN_LY_PHONG',   N'Quản lý lưu trú & nội trú', 2, N'Quản lý tòa nhà, phòng, sinh viên, hợp đồng và vi phạm kỷ luật'),
(3, N'KE_TOAN_DICH_VU', N'Kế toán & dịch vụ',         3, N'Quản lý biểu giá dịch vụ, chốt điện nước, hóa đơn, thu tiền và báo cáo tài chính');
GO

-- 1.2. NGUOI_DUNG (5 bản ghi - Mật khẩu: 123456, băm PBKDF2-SHA256 100,000 vòng)
SET IDENTITY_INSERT NGUOI_DUNG ON;
INSERT INTO NGUOI_DUNG (Id, TenDangNhap, MatKhauHash, HoTen, Email, SoDienThoai, VaiTroId, DangHoatDong) VALUES
(1, N'admin',   N'v1.100000.aMALaH7jN+eGTQM4c29A6Q==.yQRFMUkm0TvQejXCe6d0VzF9+Mno/gWxm6rcV40DwAo=', N'Nguyễn Minh Quản',  N'admin@ktx.edu.vn',   N'0901000001', 1, 1),
(2, N'quanly1', N'v1.100000.TZ/y6q8hYm6f9WNkLRNHJw==.TgBWZCWsF3J3DF6MgK625MDn3MmqZT8EM9CO0sQ6yyg=', N'Trần Văn Hùng',     N'quanly1@ktx.edu.vn', N'0901000002', 2, 1),
(3, N'quanly2', N'v1.100000.aK0MJ5b710JCAfsKdx0yLA==.DMSy+OiCYZeSEO2MueUZNCcLUnD+dAvoBsAr3a1S5SU=', N'Lê Thị Thu Hà',     N'quanly2@ktx.edu.vn', N'0901000003', 2, 1),
(4, N'ketoan1', N'v1.100000.0dGYeXLsMAN1JO+E6CK86A==.VZgwxz6uTC1KLJ8ZgM8/1/axm+h1uUynnmnArAdn71Q=', N'Phạm Thị Lan Anh',  N'ketoan1@ktx.edu.vn', N'0901000004', 3, 1),
(5, N'ketoan2', N'v1.100000.Y8eSUHHcvRFXC16J1vV8jA==.Rks+LRMrtyMT/vNAJTXlBwyDgsRekITvnovevyXhFcc=', N'Hoàng Quốc Bảo',    N'ketoan2@ktx.edu.vn', N'0901000005', 3, 1);
SET IDENTITY_INSERT NGUOI_DUNG OFF;
GO

-- 1.3. TOA_NHA (3 bản ghi)
SET IDENTITY_INSERT TOA_NHA ON;
INSERT INTO TOA_NHA (Id, MaToaNha, TenToaNha, SoTang, GioiTinhQuyDinh, MoTa) VALUES
(1, N'A1', N'Tòa nhà A1 - Khu Nam',      5, N'Nam',    N'Khu nội trú dành riêng cho sinh viên nam, gần sân thể thao'),
(2, N'B1', N'Tòa nhà B1 - Khu Nữ',       5, N'Nu',     N'Khu nội trú dành riêng cho sinh viên nữ, có bảo vệ 24/7'),
(3, N'C1', N'Tòa nhà C1 - Khu Dịch vụ',  4, N'HonHop', N'Khu chất lượng cao phân tầng riêng theo giới tính');
SET IDENTITY_INSERT TOA_NHA OFF;
GO

-- 1.4. LOAI_PHONG (4 bản ghi)
SET IDENTITY_INSERT LOAI_PHONG ON;
INSERT INTO LOAI_PHONG (Id, MaLoaiPhong, TenLoaiPhong, SucChuaToiDa, GiaThueThang, MoTa) VALUES
(1, N'LP-VIP2', N'Phòng VIP 2 người',        2, 1800000.00, N'Trang bị điều hòa, nóng lạnh, tủ lạnh mini, bàn học riêng'),
(2, N'LP-TC4',  N'Phòng Tiêu chuẩn 4 người', 4, 1200000.00, N'Trang bị điều hòa, bình nóng lạnh, giường tầng cao cấp'),
(3, N'LP-PT6',  N'Phòng Phổ thông 6 người',  6,  850000.00, N'Quạt trần, nhà vệ sinh khép kín, tủ đồ cá nhân'),
(4, N'LP-TK8',  N'Phòng Tiết kiệm 8 người',  8,  600000.00, N'Phòng tiêu chuẩn tiết kiệm dành cho sinh viên ưu tiên');
SET IDENTITY_INSERT LOAI_PHONG OFF;
GO

-- 1.5. PHONG (15 bản ghi - SoNguoiDangO khớp tuyệt đối với số hợp đồng TrangThai = 1)
-- TrangThai: 1=ConTrong, 2=DaDay, 3=BaoTri
SET IDENTITY_INSERT PHONG ON;
INSERT INTO PHONG (Id, MaPhong, SoPhong, ToaNhaId, LoaiPhongId, Tang, SucChua, SoNguoiDangO, GiaThueThang, TrangThai) VALUES
-- Tòa A1 (Nam): tổng 7 SV đang ở
( 1, N'A1-101', N'101', 1, 1, 1, 2, 2, 1800000.00, 2),
( 2, N'A1-102', N'102', 1, 2, 1, 4, 2, 1200000.00, 1),
( 3, N'A1-201', N'201', 1, 2, 2, 4, 2, 1200000.00, 1),
( 4, N'A1-202', N'202', 1, 3, 2, 6, 1,  850000.00, 1),
( 5, N'A1-301', N'301', 1, 4, 3, 8, 0,  600000.00, 3),
-- Tòa B1 (Nữ): tổng 5 SV đang ở
( 6, N'B1-101', N'101', 2, 1, 1, 2, 2, 1800000.00, 2),
( 7, N'B1-102', N'102', 2, 2, 1, 4, 2, 1200000.00, 1),
( 8, N'B1-201', N'201', 2, 3, 2, 6, 1,  850000.00, 1),
( 9, N'B1-202', N'202', 2, 3, 2, 6, 0,  850000.00, 1),
(10, N'B1-301', N'301', 2, 4, 3, 8, 0,  600000.00, 3),
-- Tòa C1 (Hỗn hợp): tổng 2 SV đang ở
(11, N'C1-101', N'101', 3, 1, 1, 2, 1, 1800000.00, 1),
(12, N'C1-102', N'102', 3, 2, 1, 4, 1, 1200000.00, 1),
(13, N'C1-201', N'201', 3, 2, 2, 4, 0, 1200000.00, 1),
(14, N'C1-202', N'202', 3, 3, 2, 6, 0,  850000.00, 1),
(15, N'C1-301', N'301', 3, 4, 3, 8, 0,  600000.00, 1);
SET IDENTITY_INSERT PHONG OFF;
GO

-- 1.6. SINH_VIEN (25 bản ghi - 13 Nam, 12 Nữ; 6 sinh viên DienChinhSach = 1)
SET IDENTITY_INSERT SINH_VIEN ON;
INSERT INTO SINH_VIEN (Id, MaSinhVien, HoTen, NgaySinh, GioiTinh, Cccd, SoDienThoai, Email, Khoa, Lop, QueQuan, DienChinhSach) VALUES
( 1, N'SV2024001', N'Nguyễn Văn An',      '2004-03-15', N'Nam', N'001204000001', N'0912000001', N'an.nv@sv.edu.vn',     N'Công nghệ thông tin', N'CNTT-K18A', N'Hà Nội',        0),
( 2, N'SV2024002', N'Trần Đức Bình',      '2004-05-20', N'Nam', N'001204000002', N'0912000002', N'binh.td@sv.edu.vn',   N'Công nghệ thông tin', N'CNTT-K18A', N'Nam Định',      1),
( 3, N'SV2024003', N'Lê Hoàng Cường',     '2004-07-11', N'Nam', N'001204000003', N'0912000003', N'cuong.lh@sv.edu.vn',  N'Kỹ thuật phần mềm',   N'KTPM-K18B', N'Hải Phòng',     0),
( 4, N'SV2024004', N'Phạm Minh Dũng',     '2003-11-02', N'Nam', N'001203000004', N'0912000004', N'dung.pm@sv.edu.vn',   N'Hệ thống thông tin',  N'HTTT-K17A', N'Thanh Hóa',     1),
( 5, N'SV2024005', N'Hoàng Gia Huy',      '2004-01-28', N'Nam', N'001204000005', N'0912000005', N'huy.hg@sv.edu.vn',    N'Điện tử viễn thông',  N'DTVT-K18A', N'Nghệ An',       0),
( 6, N'SV2024006', N'Vũ Quốc Khánh',      '2004-09-02', N'Nam', N'001204000006', N'0912000006', N'khanh.vq@sv.edu.vn',  N'Khoa học máy tính',   N'KHMT-K18A', N'Thái Bình',     0),
( 7, N'SV2024007', N'Đặng Quang Long',    '2005-02-14', N'Nam', N'001205000007', N'0912000007', N'long.dq@sv.edu.vn',   N'Công nghệ thông tin', N'CNTT-K19A', N'Hà Tĩnh',       1),
( 8, N'SV2024008', N'Bùi Tuấn Minh',      '2004-06-19', N'Nam', N'001204000008', N'0912000008', N'minh.bt@sv.edu.vn',   N'Quản trị kinh doanh', N'QTKD-K18A', N'Quảng Ninh',    0),
( 9, N'SV2024009', N'Đỗ Thanh Nam',       '2003-08-25', N'Nam', N'001203000009', N'0912000009', N'nam.dt@sv.edu.vn',    N'Kế toán - Tài chính', N'KTTC-K17B', N'Hải Dương',     0),
(10, N'SV2024010', N'Ngô Xuân Phúc',      '2005-04-08', N'Nam', N'001205000010', N'0912000010', N'phuc.nx@sv.edu.vn',   N'Kỹ thuật phần mềm',   N'KTPM-K19A', N'Bắc Ninh',      0),
(11, N'SV2024011', N'Dương Anh Quân',     '2004-12-01', N'Nam', N'001204000011', N'0912000011', N'quan.da@sv.edu.vn',   N'Hệ thống thông tin',  N'HTTT-K18B', N'Phú Thọ',       0),
(12, N'SV2024012', N'Lý Văn Sơn',         '2003-10-17', N'Nam', N'001203000012', N'0912000012', N'son.lv@sv.edu.vn',    N'Cơ khí chế tạo',      N'CKCT-K17A', N'Lào Cai',       1),
(13, N'SV2024013', N'Nguyễn Thị Ngọc Ánh','2004-04-12', N'Nữ',  N'001304000013', N'0912000013', N'anh.ntn@sv.edu.vn',   N'Kế toán - Tài chính', N'KTTC-K18A', N'Hà Nội',        0),
(14, N'SV2024014', N'Trần Thị Bảo Châu',  '2004-08-09', N'Nữ',  N'001304000014', N'0912000014', N'chau.ttb@sv.edu.vn',  N'Quản trị kinh doanh', N'QTKD-K18B', N'Ninh Bình',     1),
(15, N'SV2024015', N'Lê Thị Thùy Dung',   '2005-01-22', N'Nữ',  N'001305000015', N'0912000015', N'dung.ltt@sv.edu.vn',  N'Ngôn ngữ Anh',        N'NNA-K19A',  N'Hưng Yên',      0),
(16, N'SV2024016', N'Phạm Thị Hương Giang','2004-09-30',N'Nữ',  N'001304000016', N'0912000016', N'giang.pth@sv.edu.vn', N'Công nghệ thông tin', N'CNTT-K18B', N'Vĩnh Phúc',     0),
(17, N'SV2024017', N'Hoàng Thị Mai Hoa',  '2003-12-05', N'Nữ',  N'001303000017', N'0912000017', N'hoa.htm@sv.edu.vn',   N'Hệ thống thông tin',  N'HTTT-K17A', N'Thái Nguyên',   1),
(18, N'SV2024018', N'Vũ Thị Khánh Linh',  '2004-06-14', N'Nữ',  N'001304000018', N'0912000018', N'linh.vtk@sv.edu.vn',  N'Kế toán - Tài chính', N'KTTC-K18B', N'Bắc Giang',     0),
(19, N'SV2024019', N'Đặng Thị Phương Mai','2005-03-27', N'Nữ',  N'001305000019', N'0912000019', N'mai.dtp@sv.edu.vn',   N'Ngôn ngữ Anh',        N'NNA-K19B',  N'Quảng Bình',    0),
(20, N'SV2024020', N'Bùi Thị Kim Ngân',   '2004-11-18', N'Nữ',  N'001304000020', N'0912000020', N'ngan.btk@sv.edu.vn',  N'Quản trị kinh doanh', N'QTKD-K18A', N'Hà Nam',        0),
(21, N'SV2024021', N'Đỗ Thị Hồng Nhung',  '2004-02-07', N'Nữ',  N'001304000021', N'0912000021', N'nhung.dth@sv.edu.vn', N'Kỹ thuật phần mềm',   N'KTPM-K18A', N'Hòa Bình',      0),
(22, N'SV2024022', N'Ngô Thị Thanh Thảo', '2003-07-29', N'Nữ',  N'001303000022', N'0912000022', N'thao.ntt@sv.edu.vn',  N'Kế toán - Tài chính', N'KTTC-K17A', N'Lạng Sơn',      0),
(23, N'SV2024023', N'Dương Thị Minh Thư', '2005-05-16', N'Nữ',  N'001305000023', N'0912000023', N'thu.dtm@sv.edu.vn',   N'Công nghệ thông tin', N'CNTT-K19B', N'Sơn La',        0),
(24, N'SV2024024', N'Lý Thị Hải Yến',     '2004-10-03', N'Nữ',  N'001304000024', N'0912000024', N'yen.lth@sv.edu.vn',   N'Ngôn ngữ Anh',        N'NNA-K18A',  N'Tuyên Quang',   0),
(25, N'SV2024025', N'Phan Văn Tiến',      '2005-08-21', N'Nam', N'001205000025', N'0912000025', N'tien.pv@sv.edu.vn',   N'Khoa học máy tính',   N'KHMT-K19A', N'Yên Bái',       0);
SET IDENTITY_INSERT SINH_VIEN OFF;
GO

-- 1.7. HOP_DONG (22 bản ghi)
-- TrangThai: 1=HieuLuc (14 HĐ, gồm 4 HĐ sắp hết hạn trong 30 ngày cho frm030),
--            2=HetHan (3 HĐ), 3=DaThanhLy (3 HĐ), 4=DaHuy (2 HĐ)
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

SET IDENTITY_INSERT HOP_DONG ON;
INSERT INTO HOP_DONG (Id, MaHopDong, SinhVienId, PhongId, NguoiLapId, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThang, TrangThai, GhiChu) VALUES
-- 14 Hợp đồng đang hiệu lực (TrangThai = 1)
-- Tòa A1 (Phòng 1: 2 SV, Phòng 2: 2 SV, Phòng 3: 2 SV, Phòng 4: 1 SV)
( 1, N'HD-2026-001',  1,  1, 2, DATEADD(MONTH, -5, @Today), DATEADD(MONTH,  5, @Today), 1800000.00, 1800000.00, 1, N'Hợp đồng năm học 2026-2027'),
( 2, N'HD-2026-002',  2,  1, 2, DATEADD(MONTH, -5, @Today), DATEADD(DAY,   12, @Today), 1800000.00, 1800000.00, 1, N'Sắp hết hạn - SV diện chính sách'),
( 3, N'HD-2026-003',  3,  2, 2, DATEADD(MONTH, -4, @Today), DATEADD(MONTH,  6, @Today), 1200000.00, 1200000.00, 1, N'Hợp đồng tiêu chuẩn 10 tháng'),
( 4, N'HD-2026-004',  4,  2, 2, DATEADD(MONTH, -6, @Today), DATEADD(DAY,   18, @Today), 1200000.00, 1200000.00, 1, N'Sắp hết hạn - SV diện chính sách'),
( 5, N'HD-2026-005',  5,  3, 2, DATEADD(MONTH, -3, @Today), DATEADD(MONTH,  7, @Today), 1200000.00, 1200000.00, 1, N'Hợp đồng học kỳ mới'),
( 6, N'HD-2026-006',  6,  3, 2, DATEADD(MONTH, -4, @Today), DATEADD(MONTH,  5, @Today), 1200000.00, 1200000.00, 1, N'Đã chuyển từ phòng A1-202 sang'),
( 7, N'HD-2026-007',  7,  4, 2, DATEADD(MONTH, -2, @Today), DATEADD(MONTH,  8, @Today),  850000.00,  850000.00, 1, N'SV diện chính sách - Khu Nam'),
-- Tòa B1 (Phòng 6: 2 SV, Phòng 7: 2 SV, Phòng 8: 1 SV)
( 8, N'HD-2026-008', 13,  6, 3, DATEADD(MONTH, -5, @Today), DATEADD(MONTH,  5, @Today), 1800000.00, 1800000.00, 1, N'Hợp đồng phòng VIP khu Nữ'),
( 9, N'HD-2026-009', 14,  6, 3, DATEADD(MONTH, -6, @Today), DATEADD(DAY,    9, @Today), 1800000.00, 1800000.00, 1, N'Sắp hết hạn trong 10 ngày'),
(10, N'HD-2026-010', 15,  7, 3, DATEADD(MONTH, -4, @Today), DATEADD(MONTH,  6, @Today), 1200000.00, 1200000.00, 1, N'Đã chuyển từ phòng B1-201 sang'),
(11, N'HD-2026-011', 16,  7, 3, DATEADD(MONTH, -3, @Today), DATEADD(MONTH,  7, @Today), 1200000.00, 1200000.00, 1, N'Hợp đồng tiêu chuẩn khu Nữ'),
(12, N'HD-2026-012', 17,  8, 3, DATEADD(MONTH, -5, @Today), DATEADD(DAY,   24, @Today),  850000.00,  850000.00, 1, N'Sắp hết hạn - SV diện chính sách'),
-- Tòa C1 (Phòng 11: 1 SV, Phòng 12: 1 SV)
(13, N'HD-2026-013',  8, 11, 2, DATEADD(MONTH, -3, @Today), DATEADD(MONTH,  9, @Today), 1800000.00, 1800000.00, 1, N'Hợp đồng tòa dịch vụ C1'),
(14, N'HD-2026-014', 18, 12, 3, DATEADD(MONTH, -2, @Today), DATEADD(MONTH, 10, @Today), 1200000.00, 1200000.00, 1, N'Đã chuyển từ phòng C1-201 sang'),

-- 3 Hợp đồng đã hết hạn (TrangThai = 2)
(15, N'HD-2025-015',  9,  2, 2, DATEADD(MONTH, -14, @Today), DATEADD(MONTH, -2, @Today), 1200000.00, 1200000.00, 2, N'Hết hạn kỳ trước, chờ gia hạn hoặc thanh lý'),
(16, N'HD-2025-016', 19,  7, 3, DATEADD(MONTH, -13, @Today), DATEADD(MONTH, -1, @Today), 1200000.00, 1200000.00, 2, N'Hết hạn tự nhiên theo thời hạn hợp đồng'),
(17, N'HD-2025-017', 10,  4, 2, DATEADD(MONTH, -12, @Today), DATEADD(DAY,  -15, @Today),  850000.00,  850000.00, 2, N'Hết hạn giữa tháng trước'),

-- 3 Hợp đồng đã thanh lý (TrangThai = 3)
(18, N'HD-2025-018', 11,  3, 2, DATEADD(MONTH, -15, @Today), DATEADD(MONTH, -3, @Today), 1200000.00, 1200000.00, 3, N'Đã hoàn cọc và bàn giao phòng đầy đủ'),
(19, N'HD-2025-019', 20,  8, 3, DATEADD(MONTH, -14, @Today), DATEADD(MONTH, -4, @Today),  850000.00,  850000.00, 3, N'Sinh viên tốt nghiệp, đã thanh lý hợp đồng'),
(20, N'HD-2025-020', 12,  5, 2, DATEADD(MONTH, -16, @Today), DATEADD(MONTH, -5, @Today),  600000.00,  600000.00, 3, N'Thanh lý trước khi phòng A1-301 bảo trì'),

-- 2 Hợp đồng đã hủy (TrangThai = 4)
(21, N'HD-2026-021', 21,  9, 3, DATEADD(MONTH, -2, @Today), DATEADD(MONTH,  8, @Today),  850000.00,  850000.00, 4, N'Sinh viên xin hủy trước ngày nhận phòng'),
(22, N'HD-2026-022', 22, 13, 3, DATEADD(MONTH, -1, @Today), DATEADD(MONTH,  9, @Today), 1200000.00, 1200000.00, 4, N'Hủy do thay đổi kế hoạch lưu trú');
SET IDENTITY_INSERT HOP_DONG OFF;
GO

-- 1.8. LICH_SU_CHUYEN_PHONG (5 bản ghi - PhongMoiId <> PhongCuId)
DECLARE @Now DATETIME2 = SYSDATETIME();

SET IDENTITY_INSERT LICH_SU_CHUYEN_PHONG ON;
INSERT INTO LICH_SU_CHUYEN_PHONG (Id, HopDongId, PhongCuId, PhongMoiId, NgayChuyen, LyDo, NguoiThucHienId) VALUES
(1,  2,  2,  1, DATEADD(DAY, -90, @Now), N'Sinh viên đăng ký nâng cấp lên phòng VIP 2 người',        2),
(2,  4,  4,  2, DATEADD(DAY, -75, @Now), N'Chuyển sang phòng tiêu chuẩn 4 người gần bạn cùng lớp',  2),
(3,  6,  4,  3, DATEADD(DAY, -60, @Now), N'Yêu cầu đổi phòng sang tầng 2 cho yên tĩnh ôn thi',      2),
(4, 10,  8,  7, DATEADD(DAY, -45, @Now), N'Chuyển xuống tầng 1 tiện đi lại do chấn thương chân',    3),
(5, 14, 13, 12, DATEADD(DAY, -25, @Now), N'Điều chuyển ghép phòng trống cùng mức giá tại tòa C1',   3);
SET IDENTITY_INSERT LICH_SU_CHUYEN_PHONG OFF;
GO

-- 1.9. VI_PHAM_KY_LUAT (8 bản ghi - HoaDonId = NULL để chạy độc lập trước phần TV2)
DECLARE @NowVp DATETIME2 = SYSDATETIME();

SET IDENTITY_INSERT VI_PHAM_KY_LUAT ON;
INSERT INTO VI_PHAM_KY_LUAT (Id, SinhVienId, HopDongId, NguoiGhiNhanId, LoaiViPham, MoTa, NgayViPham, MucPhat, DaChuyenHoaDon, HoaDonId) VALUES
(1,  1,  1, 2, N'Về muộn quá giờ quy định',  N'Về ký túc xá sau 23h30 không có giấy xin phép',              DATEADD(DAY, -40, @NowVp),  50000.00, 0, NULL),
(2,  3,  3, 2, N'Nấu ăn trong phòng',        N'Sử dụng bếp điện mini trong phòng A1-102 gây mất an toàn',   DATEADD(DAY, -32, @NowVp), 200000.00, 0, NULL),
(3,  5,  5, 2, N'Gây mất trật tự',           N'Mở nhạc lớn sau 22h30 ảnh hưởng các phòng lân cận',          DATEADD(DAY, -25, @NowVp), 100000.00, 0, NULL),
(4,  6,  6, 2, N'Làm hỏng tài sản chung',    N'Làm gãy tay nắm cửa phòng A1-201 cần thay mới',              DATEADD(DAY, -18, @NowVp), 350000.00, 0, NULL),
(5, 13,  8, 3, N'Không chấp hành vệ sinh',   N'Để rác thải sinh hoạt ngoài hành lang tầng 1 tòa B1',        DATEADD(DAY, -15, @NowVp),  50000.00, 0, NULL),
(6, 15, 10, 3, N'Đưa người ngoài vào phòng', N'Đưa khách vào phòng B1-102 không đăng ký tại phòng bảo vệ',  DATEADD(DAY, -10, @NowVp), 300000.00, 0, NULL),
(7,  8, 13, 2, N'Sử dụng thiết bị công suất lớn', N'Cắm ấm siêu tốc vượt định mức điện quy định tòa C1',    DATEADD(DAY,  -6, @NowVp), 150000.00, 0, NULL),
(8, 18, 14, 3, N'Nhắc nhở nội quy',          N'Quên tắt đèn và điều hòa khi rời phòng, nhắc nhở lần đầu',   DATEADD(DAY,  -2, @NowVp),      0.00, 0, NULL);
SET IDENTITY_INSERT VI_PHAM_KY_LUAT OFF;
GO

-- ============================================================================
-- PHẦN 2: DỮ LIỆU MẪU TÀI CHÍNH & DỊCH VỤ (TV2 - >= 55 BẢN GHI / 5 BẢNG)
-- TV2 bổ sung INSERT theo thứ tự khóa ngoại cho:
--   2.1. DICH_VU
--   2.2. CHI_SO_DIEN_NUOC (tham chiếu PHONG.Id 1..15, NGUOI_DUNG.Id 4..5)
--   2.3. HOA_DON          (tham chiếu HOP_DONG.Id 1..22, PHONG.Id, SINH_VIEN.Id)
--   2.4. CHI_TIET_HOA_DON (tham chiếu HOA_DON.Id, DICH_VU.Id)
--   2.5. PHIEU_THU        (tham chiếu HOA_DON.Id, NGUOI_DUNG.Id 4..5)
-- ============================================================================


-- 2.1. DICH_VU (6 bản ghi)
SET IDENTITY_INSERT DICH_VU ON;
INSERT INTO DICH_VU (Id, MaDichVu, TenDichVu, DonViTinh, DonGia, LaDichVuBatBuoc, DangApDung) VALUES
(1, N'DV-DIEN', N'Điện sinh hoạt',         N'kWh',   3500.00, 0, 1),
(2, N'DV-NUOC', N'Nước sinh hoạt',         N'm3',   15000.00, 0, 1),
(3, N'DV-WIFI', N'Internet Wi-Fi tốc độ cao', N'Tháng', 80000.00, 1, 1),
(4, N'DV-RAC',  N'Vệ sinh & thu gom rác',  N'Tháng', 30000.00, 1, 1),
(5, N'DV-XE',   N'Gửi xe máy tháng',       N'Tháng', 70000.00, 0, 1),
(6, N'DV-GIAT', N'Dịch vụ giặt sấy chung', N'Tháng', 50000.00, 0, 1);
SET IDENTITY_INSERT DICH_VU OFF;
GO

-- 2.2. CHI_SO_DIEN_NUOC (18 bản ghi: 6 phòng đang ở x 3 tháng liên tiếp)
DECLARE @M2 DATE = DATEADD(MONTH, -2, CAST(GETDATE() AS DATE));
DECLARE @M1 DATE = DATEADD(MONTH, -1, CAST(GETDATE() AS DATE));
DECLARE @M0 DATE = CAST(GETDATE() AS DATE);

SET IDENTITY_INSERT CHI_SO_DIEN_NUOC ON;
INSERT INTO CHI_SO_DIEN_NUOC (Id, PhongId, Thang, Nam, ChiSoDienCu, ChiSoDienMoi, ChiSoNuocCu, ChiSoNuocMoi, NgayChot, NguoiChotId, DaLapHoaDon) VALUES
-- Kỳ tháng -2 (Đã lập hóa đơn)
( 1,  1, MONTH(@M2), YEAR(@M2), 1000, 1060, 100, 108, DATEADD(DAY, -60, SYSDATETIME()), 4, 1),
( 2,  2, MONTH(@M2), YEAR(@M2),  800,  850,  80,  87, DATEADD(DAY, -60, SYSDATETIME()), 4, 1),
( 3,  3, MONTH(@M2), YEAR(@M2),  650,  705,  70,  76, DATEADD(DAY, -60, SYSDATETIME()), 4, 1),
( 4,  6, MONTH(@M2), YEAR(@M2),  920,  975,  90,  96, DATEADD(DAY, -60, SYSDATETIME()), 5, 1),
( 5,  7, MONTH(@M2), YEAR(@M2),  710,  755,  60,  66, DATEADD(DAY, -60, SYSDATETIME()), 5, 1),
( 6, 11, MONTH(@M2), YEAR(@M2),  500,  560,  40,  46, DATEADD(DAY, -60, SYSDATETIME()), 5, 1),
-- Kỳ tháng -1 (Đã lập hóa đơn)
( 7,  1, MONTH(@M1), YEAR(@M1), 1060, 1125, 108, 117, DATEADD(DAY, -30, SYSDATETIME()), 4, 1),
( 8,  2, MONTH(@M1), YEAR(@M1),  850,  905,  87,  95, DATEADD(DAY, -30, SYSDATETIME()), 4, 1),
( 9,  3, MONTH(@M1), YEAR(@M1),  705,  755,  76,  83, DATEADD(DAY, -30, SYSDATETIME()), 4, 1),
(10,  6, MONTH(@M1), YEAR(@M1),  975, 1030,  96, 104, DATEADD(DAY, -30, SYSDATETIME()), 5, 1),
(11,  7, MONTH(@M1), YEAR(@M1),  755,  800,  66,  72, DATEADD(DAY, -30, SYSDATETIME()), 5, 1),
(12, 11, MONTH(@M1), YEAR(@M1),  560,  620,  46,  53, DATEADD(DAY, -30, SYSDATETIME()), 5, 1),
-- Kỳ tháng hiện tại (một số đã lập HĐ, một số chưa lập HĐ để test frm022 & frm023)
(13,  1, MONTH(@M0), YEAR(@M0), 1125, 1190, 117, 125, DATEADD(DAY, -2, SYSDATETIME()), 4, 0),
(14,  2, MONTH(@M0), YEAR(@M0),  905,  960,  95, 102, DATEADD(DAY, -2, SYSDATETIME()), 4, 0),
(15,  3, MONTH(@M0), YEAR(@M0),  755,  810,  83,  90, DATEADD(DAY, -2, SYSDATETIME()), 4, 0),
(16,  6, MONTH(@M0), YEAR(@M0), 1030, 1085, 104, 111, DATEADD(DAY, -2, SYSDATETIME()), 5, 0),
(17,  7, MONTH(@M0), YEAR(@M0),  800,  850,  72,  78, DATEADD(DAY, -2, SYSDATETIME()), 5, 1),
(18, 11, MONTH(@M0), YEAR(@M0),  620,  680,  53,  60, DATEADD(DAY, -2, SYSDATETIME()), 5, 1);
SET IDENTITY_INSERT CHI_SO_DIEN_NUOC OFF;
GO

-- 2.3. HOA_DON (14 bản ghi - đủ cả 5 trạng thái: 3=DaThanhToan, 2=ThanhToanMotPhan, 4=QuaHan, 1=ChuaThanhToan, 5=DaHuy)
DECLARE @NowHd   DATETIME2 = SYSDATETIME();
DECLARE @TodayHd DATE      = CAST(GETDATE() AS DATE);
DECLARE @P2      DATE      = DATEADD(MONTH, -2, @TodayHd);
DECLARE @P1      DATE      = DATEADD(MONTH, -1, @TodayHd);

SET IDENTITY_INSERT HOA_DON ON;
INSERT INTO HOA_DON (Id, MaHoaDon, HopDongId, PhongId, SinhVienId, Thang, Nam, NgayLap, HanThanhToan, NguoiLapId, TrangThai, GhiChu) VALUES
-- 6 Hóa đơn đã thanh toán đủ (TrangThai = 3)
( 1, N'HD-SEED-001',  1,  1,  1, MONTH(@P2), YEAR(@P2), DATEADD(DAY, -58, @NowHd), DATEADD(DAY, -48, @TodayHd), 4, 3, N'Hóa đơn kỳ tháng trước nữa - đã thu đủ'),
( 2, N'HD-SEED-002',  2,  1,  2, MONTH(@P2), YEAR(@P2), DATEADD(DAY, -58, @NowHd), DATEADD(DAY, -48, @TodayHd), 4, 3, N'Áp dụng miễn giảm sinh viên diện chính sách'),
( 3, N'HD-SEED-003',  3,  2,  3, MONTH(@P2), YEAR(@P2), DATEADD(DAY, -57, @NowHd), DATEADD(DAY, -47, @TodayHd), 4, 3, N'Hóa đơn tiêu chuẩn khu Nam'),
( 4, N'HD-SEED-004',  8,  6, 13, MONTH(@P2), YEAR(@P2), DATEADD(DAY, -57, @NowHd), DATEADD(DAY, -47, @TodayHd), 5, 3, N'Hóa đơn phòng VIP khu Nữ'),
( 5, N'HD-SEED-005',  1,  1,  1, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -28, @NowHd), DATEADD(DAY, -18, @TodayHd), 4, 3, N'Gồm phí phạt vi phạm về muộn #1'),
( 6, N'HD-SEED-006', 10,  7, 15, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -28, @NowHd), DATEADD(DAY, -18, @TodayHd), 5, 3, N'Đã thanh toán chuyển khoản đầy đủ'),
-- 3 Hóa đơn thanh toán một phần (TrangThai = 2)
( 7, N'HD-SEED-007',  3,  2,  3, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -26, @NowHd), DATEADD(DAY,  -5, @TodayHd), 4, 2, N'Đã thu đợt 1, còn nợ kèm phí phạt VP #2'),
( 8, N'HD-SEED-008',  5,  3,  5, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -25, @NowHd), DATEADD(DAY,  -3, @TodayHd), 4, 2, N'Đã thu một phần, gồm phí phạt VP #3'),
( 9, N'HD-SEED-009', 13, 11,  8, MONTH(@TodayHd), YEAR(@TodayHd), DATEADD(DAY, -5, @NowHd), DATEADD(DAY, 10, @TodayHd), 5, 2, N'Đã thu 2 đợt, còn dư nợ nhỏ'),
-- 3 Hóa đơn quá hạn chưa thu (TrangThai = 4, HanThanhToan < @TodayHd)
(10, N'HD-SEED-010',  4,  2,  4, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -25, @NowHd), DATEADD(DAY, -15, @TodayHd), 4, 4, N'Quá hạn thanh toán 15 ngày - diện chính sách'),
(11, N'HD-SEED-011',  6,  3,  6, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -22, @NowHd), DATEADD(DAY, -12, @TodayHd), 4, 4, N'Quá hạn thanh toán kèm phí phạt VP #4'),
(12, N'HD-SEED-012',  9,  6, 14, MONTH(@P1), YEAR(@P1), DATEADD(DAY, -18, @NowHd), DATEADD(DAY,  -8, @TodayHd), 5, 4, N'Quá hạn thanh toán 8 ngày khu Nữ'),
-- 1 Hóa đơn chưa thanh toán trong hạn (TrangThai = 1)
(13, N'HD-SEED-013', 11,  7, 16, MONTH(@TodayHd), YEAR(@TodayHd), DATEADD(DAY, -2, @NowHd), DATEADD(DAY, 12, @TodayHd), 5, 1, N'Hóa đơn kỳ hiện tại chờ thanh toán'),
-- 1 Hóa đơn đã hủy (TrangThai = 5)
(14, N'HD-SEED-014', 14, 12, 18, MONTH(@TodayHd), YEAR(@TodayHd), DATEADD(DAY, -3, @NowHd), DATEADD(DAY, 10, @TodayHd), 5, 5, N'Hủy do lập nhầm kỳ, chưa phát sinh phiếu thu');
SET IDENTITY_INSERT HOA_DON OFF;
GO

-- 2.4. CHI_TIET_HOA_DON (38 bản ghi)
SET IDENTITY_INSERT CHI_TIET_HOA_DON ON;
INSERT INTO CHI_TIET_HOA_DON (Id, HoaDonId, DichVuId, LoaiKhoanThu, MoTa, SoLuong, DonGia) VALUES
-- HĐ 1 = 2,240,000
( 1,  1, NULL, N'TienPhong', N'Tiền phòng VIP tháng -2',          1.00, 1800000.00),
( 2,  1,    1, N'TienDien',  N'Tiền điện tiêu thụ (60 kWh)',      1.00,  210000.00),
( 3,  1,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (8 m3)',        1.00,  120000.00),
( 4,  1,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
( 5,  1,    4, N'DichVu',    N'Vệ sinh & thu gom rác',            1.00,   30000.00),
-- HĐ 2 = 1,604,000 (chính sách)
( 6,  2, NULL, N'TienPhong', N'Tiền phòng VIP (Giảm 30% CS)',     1.00, 1260000.00),
( 7,  2,    1, N'TienDien',  N'Tiền điện (Giảm 20% CS)',          1.00,  168000.00),
( 8,  2,    2, N'TienNuoc',  N'Tiền nước (Giảm 20% CS)',          1.00,   96000.00),
( 9,  2,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
-- HĐ 3 = 1,560,000
(10,  3, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn tháng -2',   1.00, 1200000.00),
(11,  3,    1, N'TienDien',  N'Tiền điện tiêu thụ (50 kWh)',      1.00,  175000.00),
(12,  3,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (7 m3)',        1.00,  105000.00),
(13,  3,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
-- HĐ 4 = 2,162,500
(14,  4, NULL, N'TienPhong', N'Tiền phòng VIP khu Nữ',            1.00, 1800000.00),
(15,  4,    1, N'TienDien',  N'Tiền điện tiêu thụ (55 kWh)',      1.00,  192500.00),
(16,  4,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (6 m3)',        1.00,   90000.00),
(17,  4,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
-- HĐ 5 = 2,292,500 (gồm phạt VP#1)
(18,  5, NULL, N'TienPhong', N'Tiền phòng VIP tháng -1',          1.00, 1800000.00),
(19,  5,    1, N'TienDien',  N'Tiền điện tiêu thụ (65 kWh)',      1.00,  227500.00),
(20,  5,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (9 m3)',        1.00,  135000.00),
(21,  5,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
(22,  5, NULL, N'PhiPhat',   N'Phạt vi phạm về muộn (VP #1)',     1.00,   50000.00),
-- HĐ 6 = 1,447,500
(23,  6, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn khu Nữ',     1.00, 1200000.00),
(24,  6,    1, N'TienDien',  N'Tiền điện tiêu thụ (45 kWh)',      1.00,  157500.00),
(25,  6,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (6 m3)',        1.00,   90000.00),
-- HĐ 7 = 1,592,500 (gồm phạt VP#2)
(26,  7, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn tháng -1',   1.00, 1200000.00),
(27,  7,    1, N'TienDien',  N'Tiền điện tiêu thụ (55 kWh)',      1.00,  192500.00),
(28,  7, NULL, N'PhiPhat',   N'Phạt nấu ăn trong phòng (VP #2)',  1.00,  200000.00),
-- HĐ 8 = 1,475,000 (gồm phạt VP#3)
(29,  8, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn tháng -1',   1.00, 1200000.00),
(30,  8,    1, N'TienDien',  N'Tiền điện tiêu thụ (50 kWh)',      1.00,  175000.00),
(31,  8, NULL, N'PhiPhat',   N'Phạt gây mất trật tự (VP #3)',     1.00,  100000.00),
-- HĐ 9 = 2,090,000
(32,  9, NULL, N'TienPhong', N'Tiền phòng VIP khu C1',            1.00, 1800000.00),
(33,  9,    1, N'TienDien',  N'Tiền điện tiêu thụ (60 kWh)',      1.00,  210000.00),
(34,  9,    3, N'DichVu',    N'Internet Wi-Fi tốc độ cao',        1.00,   80000.00),
-- HĐ 10 = 980,000 (quá hạn)
(35, 10, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn (Giảm 30%)', 1.00,  840000.00),
(36, 10,    1, N'TienDien',  N'Tiền điện diện chính sách',        1.00,  140000.00),
-- HĐ 11 = 1,550,000 (quá hạn, gồm phạt VP#4)
(37, 11, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn tháng -1',   1.00, 1200000.00),
(38, 11, NULL, N'PhiPhat',   N'Phạt làm hỏng tài sản (VP #4)',    1.00,  350000.00);
SET IDENTITY_INSERT CHI_TIET_HOA_DON OFF;
GO

-- Bổ sung chi tiết cho HĐ 12, 13, 14 (6 bản ghi)
INSERT INTO CHI_TIET_HOA_DON (HoaDonId, DichVuId, LoaiKhoanThu, MoTa, SoLuong, DonGia) VALUES
(12, NULL, N'TienPhong', N'Tiền phòng VIP (Giảm 30% CS)',       1.00, 1260000.00),
(12,    2, N'TienNuoc',  N'Tiền nước sinh hoạt',                1.00,  120000.00),
(13, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn kỳ hiện tại',  1.00, 1200000.00),
(13,    1, N'TienDien',  N'Tiền điện tiêu thụ (50 kWh)',        1.00,  175000.00),
(13,    2, N'TienNuoc',  N'Tiền nước tiêu thụ (6 m3)',          1.00,   90000.00),
(14, NULL, N'TienPhong', N'Tiền phòng tiêu chuẩn (HĐ đã hủy)',  1.00, 1200000.00);
GO

-- Cập nhật liên kết HoaDonId cho 4 vi phạm đã chuyển sang hóa đơn
UPDATE VI_PHAM_KY_LUAT SET DaChuyenHoaDon = 1, HoaDonId =  5 WHERE Id = 1;
UPDATE VI_PHAM_KY_LUAT SET DaChuyenHoaDon = 1, HoaDonId =  7 WHERE Id = 2;
UPDATE VI_PHAM_KY_LUAT SET DaChuyenHoaDon = 1, HoaDonId =  8 WHERE Id = 3;
UPDATE VI_PHAM_KY_LUAT SET DaChuyenHoaDon = 1, HoaDonId = 11 WHERE Id = 4;
GO

-- 2.5. PHIEU_THU (10 bản ghi - khớp chính xác tổng thu của HĐ 1..9)
DECLARE @NowPt DATETIME2 = SYSDATETIME();

SET IDENTITY_INSERT PHIEU_THU ON;
INSERT INTO PHIEU_THU (Id, MaPhieuThu, HoaDonId, NguoiThuId, NgayThu, SoTienThu, PhuongThucThanhToan, GhiChu) VALUES
( 1, N'PT-SEED-001', 1, 4, DATEADD(DAY, -55, @NowPt), 2240000.00, N'ChuyenKhoan', N'Thanh toán đủ HĐ-SEED-001'),
( 2, N'PT-SEED-002', 2, 4, DATEADD(DAY, -54, @NowPt), 1604000.00, N'TienMat',     N'Thanh toán đủ HĐ-SEED-002'),
( 3, N'PT-SEED-003', 3, 4, DATEADD(DAY, -53, @NowPt), 1560000.00, N'ChuyenKhoan', N'Thanh toán đủ HĐ-SEED-003'),
( 4, N'PT-SEED-004', 4, 5, DATEADD(DAY, -52, @NowPt), 2162500.00, N'ChuyenKhoan', N'Thanh toán đủ HĐ-SEED-004'),
( 5, N'PT-SEED-005', 5, 4, DATEADD(DAY, -24, @NowPt), 2292500.00, N'ChuyenKhoan', N'Thanh toán đủ HĐ-SEED-005'),
( 6, N'PT-SEED-006', 6, 5, DATEADD(DAY, -23, @NowPt), 1447500.00, N'ChuyenKhoan', N'Thanh toán đủ HĐ-SEED-006'),
( 7, N'PT-SEED-007', 7, 4, DATEADD(DAY, -20, @NowPt),  800000.00, N'TienMat',     N'Thu đợt 1 HĐ-SEED-007'),
( 8, N'PT-SEED-008', 8, 4, DATEADD(DAY, -19, @NowPt),  700000.00, N'TienMat',     N'Thu đợt 1 HĐ-SEED-008'),
( 9, N'PT-SEED-009', 9, 5, DATEADD(DAY,  -3, @NowPt), 1000000.00, N'ChuyenKhoan', N'Thu đợt 1 HĐ-SEED-009'),
(10, N'PT-SEED-010', 9, 5, DATEADD(DAY,  -1, @NowPt),  500000.00, N'TienMat',     N'Thu đợt 2 HĐ-SEED-009');
SET IDENTITY_INSERT PHIEU_THU OFF;
GO
