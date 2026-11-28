# HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ (QuanLyKyTucXa)

Ứng dụng Desktop quản lý ký túc xá sinh viên xây dựng trên **WinForms + .NET 8 + SQL Server**, áp dụng **Kiến trúc 3-Layer** kết hợp **Domain-Driven Decoupling** và các **Design Pattern GoF** (State, Strategy, Factory Method, Observer, Unit of Work).

---

## 1. Cấu trúc giải pháp (Solution Architecture)

```text
QuanLyKyTucXa/
├── Database/
│   ├── 01_schema_3nf.sql             # DDL chuẩn 3NF gồm 14 bảng & ràng buộc PK/FK/Check
│   ├── 02_seed_data_120plus.sql      # Dữ liệu mẫu liên thông (182 bản ghi / 14 bảng)
│   └── reset_db.ps1                  # Script PowerShell Clean-Room 1-Click
├── docs/                             # Hồ sơ phân tích, thiết kế UML/ERD & ma trận kiểm thử
├── src/
│   ├── QuanLyKyTucXa.Domain/         # 15 Entities, Enums, Exceptions, Query Interfaces & Events
│   ├── QuanLyKyTucXa.DAL/            # ADO.NET Parameterized SQL 100%, DbConnectionFactory, SqlUnitOfWork
│   ├── QuanLyKyTucXa.BLL/            # Services, RBAC Guard, State/Strategy/Factory/Observer Patterns
│   └── QuanLyKyTucXa.UI/             # WinForms UI (13 Forms), DI Composition Root, appsettings.json
└── tests/
    ├── QuanLyKyTucXa.UnitTests/      # 31 Unit Tests (xUnit, AAA, không phụ thuộc DB)
    └── QuanLyKyTucXa.IntegrationTests/ # 9 Integration Tests (ACID Rollback, RBAC, Cross-Module)
```

---

## 2. Phân công nhóm (2 Thành viên — Phân công dọc 50/50)

| Thành viên | GitHub | Phân hệ phụ trách | Design Pattern GoF |
| :--- | :--- | :--- | :--- |
| **Thành viên 1 (TV1)** | `caothang83` | **Lưu trú & Nội trú:** Đăng nhập & RBAC (`frm000`, `frm010`), Tòa nhà & Phòng (`frm011`), Sinh viên (`frm012`), Hợp đồng (`frm020`), Vi phạm (`frm021`), Báo cáo lấp đầy (`frm030`) | **State Pattern** (`HopDong`), **Observer (Publisher)** |
| **Thành viên 2 (TV2)** | `nam20072006` | **Tài chính, Dịch vụ & Báo cáo:** Dịch vụ & Biểu giá (`frm013`), Chốt điện nước (`frm022`), Hóa đơn & Thu tiền (`frm023`), Doanh thu & Công nợ (`frm031`), Dashboard tổng hợp (`frm032`) | **Strategy Pattern** (Tính cước/miễn giảm), **Factory Method** (Xuất Excel/PDF), **Observer (Subscriber)** |

---

## 3. Yêu cầu môi trường

- **OS:** Windows 10/11
- **SDK:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- **CSDL:** SQL Server Express (`localhost\SQLEXPRESS`) hoặc SQL Server LocalDB + `sqlcmd`

---

## 4. Hướng dẫn cài đặt & chạy nhanh (Clean-Room ≤ 3 phút)

### Bước 1: Khởi tạo CSDL & nạp dữ liệu mẫu (1-Click)
Mở PowerShell tại thư mục gốc dự án và chạy:

```powershell
powershell -ExecutionPolicy Bypass -File .\Database\reset_db.ps1
```

*(Nếu dùng SQL Server instance khác `localhost\SQLEXPRESS`, truyền tham số `-ServerInstance "<TenInstance>"` và cập nhật chuỗi kết nối tương ứng trong `src/QuanLyKyTucXa.UI/appsettings.json`.)*

Kết quả thành công sẽ tạo mới 14 bảng chuẩn 3NF và nạp **182 bản ghi mẫu**.

### Bước 2: Build & chạy toàn bộ bộ kiểm thử (40 Tests)

```powershell
# Build toàn bộ solution
dotnet build QuanLyKyTucXa.slnx

# Chạy chỉ Unit Tests (31 ca — chạy độc lập, không cần SQL Server)
dotnet test tests/QuanLyKyTucXa.UnitTests/QuanLyKyTucXa.UnitTests.csproj

# Chạy toàn bộ Unit Tests + Integration Tests (40 ca)
dotnet test QuanLyKyTucXa.slnx
```

### Bước 3: Khởi chạy ứng dụng WinForms

```powershell
dotnet run --project src/QuanLyKyTucXa.UI/QuanLyKyTucXa.UI.csproj
```

---

## 5. Tài khoản đăng nhập mẫu (3 Vai trò RBAC)

Mật khẩu chung cho tất cả tài khoản demo (được băm bằng **PBKDF2-SHA256 100,000 vòng**): **`123456`**

| Tên đăng nhập | Vai trò | Phạm vi quyền hạn |
| :--- | :--- | :--- |
| `admin` | **Quản trị hệ thống (`ADMIN`)** | Toàn quyền cấu hình, quản lý tài khoản và tất cả phân hệ |
| `quanly1` / `quanly2` | **Quản lý lưu trú (`QUAN_LY_PHONG`)** | Quản lý tòa nhà, phòng/giường, sinh viên, hợp đồng, vi phạm & báo cáo lưu trú |
| `ketoan1` / `ketoan2` | **Kế toán & dịch vụ (`KE_TOAN_DICH_VU`)** | Quản lý dịch vụ, chốt điện nước, hóa đơn, thu tiền, báo cáo doanh thu/công nợ & dashboard |

---

## 6. Tài liệu phân tích & thiết kế (`docs/`)

- `docs/01_KhaoSat_4W1H_BieuMau.md` — Khảo sát nghiệp vụ 4W+1H & biểu mẫu thực tế
- `docs/02_PhanTich_BFD_UC_DFD_ERD.md` — BFD, đặc tả Use Case, DFD & ERD
- `docs/03_ThietKe_UML_Sequence_State_3NF.md` — Kiến trúc UML, Sequence, State Diagram & chuẩn hóa 3NF
- `docs/04_MaTran_KiemThu.md` — Ma trận kiểm thử Unit/Integration & kịch bản Clean-Room
- `docs/CHECKLIST_PHAN_CONG_NHOM_2_TV.md` — Checklist phân công và theo dõi tiến độ nhóm
