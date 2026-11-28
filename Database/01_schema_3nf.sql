-- ============================================================================
-- HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ - SCHEMA CSDL CHUẨN 3NF (SQL SERVER)
-- Hợp nhất đầy đủ các bảng cho phân hệ TV1 (Lưu trú & Nội trú) và TV2 (Tài chính & Dịch vụ)
-- ============================================================================

IF DB_ID(N'QuanLyKyTucXa') IS NULL
BEGIN
    CREATE DATABASE QuanLyKyTucXa;
END
GO

USE QuanLyKyTucXa;
GO

-- ============================================================================
-- 1. XÓA BẢNG CŨ THEO THỨ TỰ NGƯỢC KHÓA NGOẠI (HỖ TRỢ CHẠY LẠI AN TOÀN)
-- ============================================================================
DROP TABLE IF EXISTS VI_PHAM_KY_LUAT;
DROP TABLE IF EXISTS PHIEU_THU;
DROP TABLE IF EXISTS CHI_TIET_HOA_DON;
DROP TABLE IF EXISTS HOA_DON;
DROP TABLE IF EXISTS CHI_SO_DIEN_NUOC;
DROP TABLE IF EXISTS DICH_VU;
DROP TABLE IF EXISTS LICH_SU_CHUYEN_PHONG;
DROP TABLE IF EXISTS HOP_DONG;
DROP TABLE IF EXISTS SINH_VIEN;
DROP TABLE IF EXISTS PHONG;
DROP TABLE IF EXISTS LOAI_PHONG;
DROP TABLE IF EXISTS TOA_NHA;
DROP TABLE IF EXISTS NGUOI_DUNG;
DROP TABLE IF EXISTS VAI_TRO;
GO

-- ============================================================================
-- 2. NHÓM BẢNG HỆ THỐNG & LƯU TRÚ (TV1)
-- ============================================================================

-- 2.1. VAI_TRO (1=Admin, 2=QuanLyPhong, 3=KeToanDichVu)
CREATE TABLE VAI_TRO (
    Id          INT             NOT NULL PRIMARY KEY,
    MaVaiTro    NVARCHAR(30)    NOT NULL,
    TenVaiTro   NVARCHAR(100)   NOT NULL,
    LoaiVaiTro  INT             NOT NULL,
    MoTa        NVARCHAR(255)   NULL,
    NgayTao     DATETIME2       NOT NULL CONSTRAINT DF_VAI_TRO_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat DATETIME2       NULL,
    CONSTRAINT UQ_VAI_TRO_MaVaiTro UNIQUE (MaVaiTro),
    CONSTRAINT CK_VAI_TRO_LoaiVaiTro CHECK (LoaiVaiTro IN (1, 2, 3))
);
GO

-- 2.2. NGUOI_DUNG
CREATE TABLE NGUOI_DUNG (
    Id            INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TenDangNhap   NVARCHAR(50)    NOT NULL,
    MatKhauHash   NVARCHAR(256)   NOT NULL,
    HoTen         NVARCHAR(120)   NOT NULL,
    Email         NVARCHAR(120)   NULL,
    SoDienThoai   NVARCHAR(20)    NULL,
    VaiTroId      INT             NOT NULL,
    DangHoatDong  BIT             NOT NULL CONSTRAINT DF_NGUOI_DUNG_DangHoatDong DEFAULT (1),
    NgayTao       DATETIME2       NOT NULL CONSTRAINT DF_NGUOI_DUNG_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat   DATETIME2       NULL,
    CONSTRAINT UQ_NGUOI_DUNG_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_NGUOI_DUNG_VAI_TRO FOREIGN KEY (VaiTroId) REFERENCES VAI_TRO(Id)
);
GO

-- 2.3. TOA_NHA
CREATE TABLE TOA_NHA (
    Id               INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaToaNha         NVARCHAR(20)    NOT NULL,
    TenToaNha        NVARCHAR(100)   NOT NULL,
    SoTang           INT             NOT NULL,
    GioiTinhQuyDinh  NVARCHAR(20)    NOT NULL CONSTRAINT DF_TOA_NHA_GioiTinh DEFAULT (N'HonHop'),
    MoTa             NVARCHAR(255)   NULL,
    NgayTao          DATETIME2       NOT NULL CONSTRAINT DF_TOA_NHA_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat      DATETIME2       NULL,
    CONSTRAINT UQ_TOA_NHA_MaToaNha UNIQUE (MaToaNha),
    CONSTRAINT CK_TOA_NHA_SoTang CHECK (SoTang > 0),
    CONSTRAINT CK_TOA_NHA_GioiTinh CHECK (GioiTinhQuyDinh IN (N'Nam', N'Nu', N'HonHop'))
);
GO

-- 2.4. LOAI_PHONG
CREATE TABLE LOAI_PHONG (
    Id             INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaLoaiPhong    NVARCHAR(20)    NOT NULL,
    TenLoaiPhong   NVARCHAR(100)   NOT NULL,
    SucChuaToiDa   INT             NOT NULL,
    GiaThueThang   DECIMAL(18, 2)  NOT NULL,
    MoTa           NVARCHAR(255)   NULL,
    NgayTao        DATETIME2       NOT NULL CONSTRAINT DF_LOAI_PHONG_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat    DATETIME2       NULL,
    CONSTRAINT UQ_LOAI_PHONG_MaLoaiPhong UNIQUE (MaLoaiPhong),
    CONSTRAINT CK_LOAI_PHONG_SucChua CHECK (SucChuaToiDa > 0),
    CONSTRAINT CK_LOAI_PHONG_GiaThue CHECK (GiaThueThang >= 0)
);
GO

-- 2.5. PHONG (TrangThai: 1=ConTrong, 2=DaDay, 3=BaoTri)
CREATE TABLE PHONG (
    Id             INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhong        NVARCHAR(20)    NOT NULL,
    SoPhong        NVARCHAR(20)    NOT NULL,
    ToaNhaId       INT             NOT NULL,
    LoaiPhongId    INT             NOT NULL,
    Tang           INT             NOT NULL,
    SucChua        INT             NOT NULL,
    SoNguoiDangO   INT             NOT NULL CONSTRAINT DF_PHONG_SoNguoiDangO DEFAULT (0),
    GiaThueThang   DECIMAL(18, 2)  NOT NULL,
    TrangThai      INT             NOT NULL CONSTRAINT DF_PHONG_TrangThai DEFAULT (1),
    NgayTao        DATETIME2       NOT NULL CONSTRAINT DF_PHONG_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat    DATETIME2       NULL,
    CONSTRAINT UQ_PHONG_MaPhong UNIQUE (MaPhong),
    CONSTRAINT UQ_PHONG_ToaNha_SoPhong UNIQUE (ToaNhaId, SoPhong),
    CONSTRAINT FK_PHONG_TOA_NHA FOREIGN KEY (ToaNhaId) REFERENCES TOA_NHA(Id),
    CONSTRAINT FK_PHONG_LOAI_PHONG FOREIGN KEY (LoaiPhongId) REFERENCES LOAI_PHONG(Id),
    CONSTRAINT CK_PHONG_Tang CHECK (Tang > 0),
    CONSTRAINT CK_PHONG_SucChua CHECK (SucChua > 0),
    CONSTRAINT CK_PHONG_SoNguoiDangO CHECK (SoNguoiDangO >= 0 AND SoNguoiDangO <= SucChua),
    CONSTRAINT CK_PHONG_GiaThue CHECK (GiaThueThang >= 0),
    CONSTRAINT CK_PHONG_TrangThai CHECK (TrangThai IN (1, 2, 3))
);
GO

-- 2.6. SINH_VIEN
CREATE TABLE SINH_VIEN (
    Id              INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaSinhVien      NVARCHAR(20)    NOT NULL,
    HoTen           NVARCHAR(120)   NOT NULL,
    NgaySinh        DATE            NOT NULL,
    GioiTinh        NVARCHAR(10)    NOT NULL,
    Cccd            NVARCHAR(20)    NOT NULL,
    SoDienThoai     NVARCHAR(20)    NULL,
    Email           NVARCHAR(120)   NULL,
    Khoa            NVARCHAR(100)   NULL,
    Lop             NVARCHAR(50)    NULL,
    QueQuan         NVARCHAR(200)   NULL,
    DienChinhSach   BIT             NOT NULL CONSTRAINT DF_SINH_VIEN_DienChinhSach DEFAULT (0),
    NgayTao         DATETIME2       NOT NULL CONSTRAINT DF_SINH_VIEN_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat     DATETIME2       NULL,
    CONSTRAINT UQ_SINH_VIEN_MaSinhVien UNIQUE (MaSinhVien),
    CONSTRAINT UQ_SINH_VIEN_Cccd UNIQUE (Cccd),
    CONSTRAINT CK_SINH_VIEN_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nu', N'Nữ'))
);
GO

-- 2.7. HOP_DONG (TrangThai: 1=HieuLuc, 2=HetHan, 3=DaThanhLy, 4=DaHuy)
CREATE TABLE HOP_DONG (
    Id             INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaHopDong      NVARCHAR(30)    NOT NULL,
    SinhVienId     INT             NOT NULL,
    PhongId        INT             NOT NULL,
    NguoiLapId     INT             NOT NULL,
    NgayBatDau     DATE            NOT NULL,
    NgayKetThuc    DATE            NOT NULL,
    TienCoc        DECIMAL(18, 2)  NOT NULL CONSTRAINT DF_HOP_DONG_TienCoc DEFAULT (0),
    GiaThueThang   DECIMAL(18, 2)  NOT NULL,
    TrangThai      INT             NOT NULL CONSTRAINT DF_HOP_DONG_TrangThai DEFAULT (1),
    GhiChu         NVARCHAR(500)   NULL,
    NgayTao        DATETIME2       NOT NULL CONSTRAINT DF_HOP_DONG_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat    DATETIME2       NULL,
    CONSTRAINT UQ_HOP_DONG_MaHopDong UNIQUE (MaHopDong),
    CONSTRAINT FK_HOP_DONG_SINH_VIEN FOREIGN KEY (SinhVienId) REFERENCES SINH_VIEN(Id),
    CONSTRAINT FK_HOP_DONG_PHONG FOREIGN KEY (PhongId) REFERENCES PHONG(Id),
    CONSTRAINT FK_HOP_DONG_NGUOI_DUNG FOREIGN KEY (NguoiLapId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT CK_HOP_DONG_Ngay CHECK (NgayKetThuc > NgayBatDau),
    CONSTRAINT CK_HOP_DONG_TienCoc CHECK (TienCoc >= 0),
    CONSTRAINT CK_HOP_DONG_GiaThue CHECK (GiaThueThang > 0),
    CONSTRAINT CK_HOP_DONG_TrangThai CHECK (TrangThai IN (1, 2, 3, 4))
);
GO

-- 2.8. LICH_SU_CHUYEN_PHONG
CREATE TABLE LICH_SU_CHUYEN_PHONG (
    Id               INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HopDongId        INT             NOT NULL,
    PhongCuId        INT             NOT NULL,
    PhongMoiId       INT             NOT NULL,
    NgayChuyen       DATETIME2       NOT NULL CONSTRAINT DF_LSCP_NgayChuyen DEFAULT (SYSDATETIME()),
    LyDo             NVARCHAR(300)   NOT NULL,
    NguoiThucHienId  INT             NOT NULL,
    NgayTao          DATETIME2       NOT NULL CONSTRAINT DF_LSCP_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat      DATETIME2       NULL,
    CONSTRAINT FK_LSCP_HOP_DONG FOREIGN KEY (HopDongId) REFERENCES HOP_DONG(Id),
    CONSTRAINT FK_LSCP_PHONG_CU FOREIGN KEY (PhongCuId) REFERENCES PHONG(Id),
    CONSTRAINT FK_LSCP_PHONG_MOI FOREIGN KEY (PhongMoiId) REFERENCES PHONG(Id),
    CONSTRAINT FK_LSCP_NGUOI_DUNG FOREIGN KEY (NguoiThucHienId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT CK_LSCP_PhongKhacNhau CHECK (PhongMoiId <> PhongCuId)
);
GO

-- ============================================================================
-- 3. NHÓM BẢNG DỊCH VỤ, ĐIỆN NƯỚC & TÀI CHÍNH (TV2)
-- ============================================================================

-- 3.1. DICH_VU
CREATE TABLE DICH_VU (
    Id               INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaDichVu         NVARCHAR(20)    NOT NULL,
    TenDichVu        NVARCHAR(120)   NOT NULL,
    DonViTinh        NVARCHAR(30)    NOT NULL,
    DonGia           DECIMAL(18, 2)  NOT NULL,
    LaDichVuBatBuoc  BIT             NOT NULL CONSTRAINT DF_DICH_VU_BatBuoc DEFAULT (0),
    DangApDung       BIT             NOT NULL CONSTRAINT DF_DICH_VU_DangApDung DEFAULT (1),
    NgayTao          DATETIME2       NOT NULL CONSTRAINT DF_DICH_VU_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat      DATETIME2       NULL,
    CONSTRAINT UQ_DICH_VU_MaDichVu UNIQUE (MaDichVu),
    CONSTRAINT CK_DICH_VU_DonGia CHECK (DonGia >= 0)
);
GO

-- 3.2. CHI_SO_DIEN_NUOC
CREATE TABLE CHI_SO_DIEN_NUOC (
    Id             INT         IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PhongId        INT         NOT NULL,
    Thang          INT         NOT NULL,
    Nam            INT         NOT NULL,
    ChiSoDienCu    INT         NOT NULL,
    ChiSoDienMoi   INT         NOT NULL,
    ChiSoNuocCu    INT         NOT NULL,
    ChiSoNuocMoi   INT         NOT NULL,
    NgayChot       DATETIME2   NOT NULL CONSTRAINT DF_CSDN_NgayChot DEFAULT (SYSDATETIME()),
    NguoiChotId    INT         NOT NULL,
    DaLapHoaDon    BIT         NOT NULL CONSTRAINT DF_CSDN_DaLapHoaDon DEFAULT (0),
    NgayTao        DATETIME2   NOT NULL CONSTRAINT DF_CSDN_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat    DATETIME2   NULL,
    CONSTRAINT UQ_CSDN_Phong_Ky UNIQUE (PhongId, Thang, Nam),
    CONSTRAINT FK_CSDN_PHONG FOREIGN KEY (PhongId) REFERENCES PHONG(Id),
    CONSTRAINT FK_CSDN_NGUOI_DUNG FOREIGN KEY (NguoiChotId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT CK_CSDN_Thang CHECK (Thang BETWEEN 1 AND 12),
    CONSTRAINT CK_CSDN_Nam CHECK (Nam >= 2000),
    CONSTRAINT CK_CSDN_Dien CHECK (ChiSoDienCu >= 0 AND ChiSoDienMoi >= ChiSoDienCu),
    CONSTRAINT CK_CSDN_Nuoc CHECK (ChiSoNuocCu >= 0 AND ChiSoNuocMoi >= ChiSoNuocCu)
);
GO

-- 3.3. HOA_DON (TrangThai: 1=ChuaThanhToan, 2=ThanhToanMotPhan, 3=DaThanhToan, 4=QuaHan, 5=DaHuy)
CREATE TABLE HOA_DON (
    Id            INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaHoaDon      NVARCHAR(30)    NOT NULL,
    HopDongId     INT             NOT NULL,
    PhongId       INT             NOT NULL,
    SinhVienId    INT             NOT NULL,
    Thang         INT             NOT NULL,
    Nam           INT             NOT NULL,
    NgayLap       DATETIME2       NOT NULL CONSTRAINT DF_HOA_DON_NgayLap DEFAULT (SYSDATETIME()),
    HanThanhToan  DATE            NOT NULL,
    NguoiLapId    INT             NOT NULL,
    TrangThai     INT             NOT NULL CONSTRAINT DF_HOA_DON_TrangThai DEFAULT (1),
    GhiChu        NVARCHAR(500)   NULL,
    NgayTao       DATETIME2       NOT NULL CONSTRAINT DF_HOA_DON_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat   DATETIME2       NULL,
    CONSTRAINT UQ_HOA_DON_MaHoaDon UNIQUE (MaHoaDon),
    CONSTRAINT FK_HOA_DON_HOP_DONG FOREIGN KEY (HopDongId) REFERENCES HOP_DONG(Id),
    CONSTRAINT FK_HOA_DON_PHONG FOREIGN KEY (PhongId) REFERENCES PHONG(Id),
    CONSTRAINT FK_HOA_DON_SINH_VIEN FOREIGN KEY (SinhVienId) REFERENCES SINH_VIEN(Id),
    CONSTRAINT FK_HOA_DON_NGUOI_DUNG FOREIGN KEY (NguoiLapId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT CK_HOA_DON_Thang CHECK (Thang BETWEEN 1 AND 12),
    CONSTRAINT CK_HOA_DON_Nam CHECK (Nam >= 2000),
    CONSTRAINT CK_HOA_DON_HanThanhToan CHECK (HanThanhToan >= CAST(NgayLap AS DATE)),
    CONSTRAINT CK_HOA_DON_TrangThai CHECK (TrangThai IN (1, 2, 3, 4, 5))
);
GO

-- 3.4. CHI_TIET_HOA_DON
CREATE TABLE CHI_TIET_HOA_DON (
    Id            INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    HoaDonId      INT             NOT NULL,
    DichVuId      INT             NULL,
    LoaiKhoanThu  NVARCHAR(50)    NOT NULL,
    MoTa          NVARCHAR(255)   NOT NULL,
    SoLuong       DECIMAL(18, 2)  NOT NULL,
    DonGia        DECIMAL(18, 2)  NOT NULL,
    NgayTao       DATETIME2       NOT NULL CONSTRAINT DF_CTHD_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat   DATETIME2       NULL,
    CONSTRAINT FK_CTHD_HOA_DON FOREIGN KEY (HoaDonId) REFERENCES HOA_DON(Id),
    CONSTRAINT FK_CTHD_DICH_VU FOREIGN KEY (DichVuId) REFERENCES DICH_VU(Id),
    CONSTRAINT CK_CTHD_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTHD_DonGia CHECK (DonGia >= 0)
);
GO

-- 3.5. PHIEU_THU
CREATE TABLE PHIEU_THU (
    Id                   INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhieuThu           NVARCHAR(30)    NOT NULL,
    HoaDonId             INT             NOT NULL,
    NguoiThuId           INT             NOT NULL,
    NgayThu              DATETIME2       NOT NULL CONSTRAINT DF_PHIEU_THU_NgayThu DEFAULT (SYSDATETIME()),
    SoTienThu            DECIMAL(18, 2)  NOT NULL,
    PhuongThucThanhToan  NVARCHAR(30)    NOT NULL CONSTRAINT DF_PHIEU_THU_PTTT DEFAULT (N'TienMat'),
    GhiChu               NVARCHAR(500)   NULL,
    NgayTao              DATETIME2       NOT NULL CONSTRAINT DF_PHIEU_THU_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat          DATETIME2       NULL,
    CONSTRAINT UQ_PHIEU_THU_MaPhieuThu UNIQUE (MaPhieuThu),
    CONSTRAINT FK_PHIEU_THU_HOA_DON FOREIGN KEY (HoaDonId) REFERENCES HOA_DON(Id),
    CONSTRAINT FK_PHIEU_THU_NGUOI_DUNG FOREIGN KEY (NguoiThuId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT CK_PHIEU_THU_SoTienThu CHECK (SoTienThu > 0)
);
GO

-- ============================================================================
-- 4. BẢNG VI PHẠM KỶ LUẬT (TV1 - ĐẶT SAU HOA_DON DO CÓ FK TỚI HOA_DON)
-- ============================================================================

CREATE TABLE VI_PHAM_KY_LUAT (
    Id              INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SinhVienId      INT             NOT NULL,
    HopDongId       INT             NOT NULL,
    NguoiGhiNhanId  INT             NOT NULL,
    LoaiViPham      NVARCHAR(100)   NOT NULL,
    MoTa            NVARCHAR(500)   NOT NULL,
    NgayViPham      DATETIME2       NOT NULL CONSTRAINT DF_VPKL_NgayViPham DEFAULT (SYSDATETIME()),
    MucPhat         DECIMAL(18, 2)  NOT NULL CONSTRAINT DF_VPKL_MucPhat DEFAULT (0),
    DaChuyenHoaDon  BIT             NOT NULL CONSTRAINT DF_VPKL_DaChuyenHoaDon DEFAULT (0),
    HoaDonId        INT             NULL,
    NgayTao         DATETIME2       NOT NULL CONSTRAINT DF_VPKL_NgayTao DEFAULT (SYSDATETIME()),
    NgayCapNhat     DATETIME2       NULL,
    CONSTRAINT FK_VPKL_SINH_VIEN FOREIGN KEY (SinhVienId) REFERENCES SINH_VIEN(Id),
    CONSTRAINT FK_VPKL_HOP_DONG FOREIGN KEY (HopDongId) REFERENCES HOP_DONG(Id),
    CONSTRAINT FK_VPKL_NGUOI_DUNG FOREIGN KEY (NguoiGhiNhanId) REFERENCES NGUOI_DUNG(Id),
    CONSTRAINT FK_VPKL_HOA_DON FOREIGN KEY (HoaDonId) REFERENCES HOA_DON(Id),
    CONSTRAINT CK_VPKL_MucPhat CHECK (MucPhat >= 0)
);
GO

-- ============================================================================
-- 5. CHỈ MỤC TỐI ƯU TRUY VẤN & BÁO CÁO
-- ============================================================================
CREATE INDEX IX_NGUOI_DUNG_VaiTroId ON NGUOI_DUNG(VaiTroId);
CREATE INDEX IX_PHONG_ToaNhaId_TrangThai ON PHONG(ToaNhaId, TrangThai);
CREATE INDEX IX_HOP_DONG_SinhVienId_TrangThai ON HOP_DONG(SinhVienId, TrangThai);
CREATE INDEX IX_HOP_DONG_PhongId_TrangThai ON HOP_DONG(PhongId, TrangThai);
CREATE INDEX IX_LSCP_HopDongId ON LICH_SU_CHUYEN_PHONG(HopDongId);
CREATE INDEX IX_CSDN_Nam_Thang ON CHI_SO_DIEN_NUOC(Nam, Thang);
CREATE INDEX IX_HOA_DON_HopDongId_TrangThai ON HOA_DON(HopDongId, TrangThai);
CREATE INDEX IX_HOA_DON_Nam_Thang ON HOA_DON(Nam, Thang);
CREATE INDEX IX_CTHD_HoaDonId ON CHI_TIET_HOA_DON(HoaDonId);
CREATE INDEX IX_PHIEU_THU_HoaDonId ON PHIEU_THU(HoaDonId);
CREATE INDEX IX_VPKL_SinhVienId_HopDongId ON VI_PHAM_KY_LUAT(SinhVienId, HopDongId);
GO
