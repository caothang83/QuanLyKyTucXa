# CHECKLIST PHÂN CHIA CÔNG VIỆC — DỰ ÁN QUẢN LÝ KÝ TÚC XÁ (NHÓM 2 THÀNH VIÊN)

> **Nguyên tắc bắt buộc (theo `Checklist_BTL_HTTTQL_v2026.xlsx`):**
> - **Phân công dọc:** Mỗi thành viên sở hữu trọn vẹn từ Phân tích → CSDL → Domain → DAL → BLL → UI → Design Pattern → Unit/Integration Test cho phân hệ của mình.
> - **Cân bằng khối lượng:** Đóng góp mã logic **40–60% / thành viên** theo `git blame`; tổng **≥ 24 commits** rải **≥ 3 tuần** qua Branch/PR/Merge (có Review chéo).
> - **Giao tiếp liên phân hệ:** TV1 ↔ TV2 chỉ giao tiếp qua `Interface` (`IContractQueryService`, `IBillingQueryService`) và `Domain Events` (`ContractCreatedEvent`, `ViolationRecordedEvent`), **cấm** gọi cứng lớp Concrete hay bảng nội bộ của nhau.

---

## TỔNG QUAN CÂN BẰNG KHỐI LƯỢNG (50% – 50%)

| Chỉ tiêu Checklist (Nhóm 2 SV) | Yêu cầu tối thiểu | Thành viên 1 (TV1: Lưu trú & Nội trú) | Thành viên 2 (TV2: Tài chính, Dịch vụ & Báo cáo) |
| :--- | :---: | :---: | :---: |
| **Nhánh BFD cấp 2** | ≥ 6 nhánh (≥ 3/TV) | 3 nhánh (F1.1, F1.2-Lưu trú, F1.3 + F1.5) | 3 nhánh (F1.2-Dịch vụ, F1.4, F1.6) |
| **Use Case cốt lõi** | ≥ 8 UC (≥ 4/TV) | 4–5 UC (gồm 2 giao dịch phức hợp) | 4–5 UC (gồm 2 giao dịch phức hợp) |
| **Form nghiệp vụ** | ≥ 9 Form (≥ 4/TV) | 5 Form (`frm010`, `frm011`, `frm012`, `frm020`, `frm021`) + `frm000`, `frm030` | 4 Form (`frm013`, `frm022`, `frm023`, `frm031`) + `frm032` |
| **Form Master-Detail** | ≥ 4 Form (≥ 2/TV) | 3 Form (`frm011`, `frm020`, `frm021`) | 2 Form (`frm022`, `frm023`) |
| **Bảng CSDL 3NF** | ≥ 11 bảng | 8 bảng (Hệ thống + Lưu trú + Vi phạm) | 5 bảng (Dịch vụ + Điện nước + Hóa đơn + Phiếu thu) |
| **Design Pattern GoF** | ≥ 3 mẫu (≥ 1/TV) | **State** (Vòng đời HĐ) + **Observer (Publisher)** | **Strategy** (Tính giá/miễn giảm) + **Factory Method** (Xuất BC) + **Observer (Subscriber)** |
| **Báo cáo thống kê** | ≥ 5 BC (≥ 2/TV) | 2 báo cáo (`frm030`: Lấp đầy + DS SV sắp hết hạn) | 3 báo cáo (`frm031`: Doanh thu, Công nợ + `frm032`: Dashboard tổng hợp) |
| **Unit Tests (AAA)** | ≥ 18 ca (≥ 9/TV) | ≥ 9 Unit Tests (≥ 2 Mock `IBillingQueryService`) | ≥ 9 Unit Tests (≥ 2 Mock `IContractQueryService`) |
| **Integration Tests** | ≥ 8 ca (≥ 4/TV) | ≥ 4 ca (Luồng lập/thanh lý HĐ, Rollback, RBAC) | ≥ 4 ca (Luồng hóa đơn/vi phạm, Rollback, Đối chiếu BC) |

---

## GIAI ĐOẠN 1: KHỞI TẠO & ĐỒNG BỘ CHUNG (TUẦN 1 — CẢ 2 THÀNH VIÊN)

- [ ] **Chung:** Thiết lập Git repository, `.gitignore` chuẩn .NET, quy ước Branch (`feature/tv1-...`, `feature/tv2-...`) và quy trình Pull Request Review chéo.
- [ ] **Chung:** Khảo sát 4W+1H (Mindmap) và tổng hợp biểu mẫu thực tế (`docs/01_KhaoSat_4W1H_BieuMau.md`).
- [ ] **Chung:** Chốt BFD ≥ 6 nhánh, ERD hợp nhất (≥ 3 quan hệ `n–n` có thuộc tính), CSDL 3NF ≥ 13 bảng (`Database/01_schema_3nf.sql`).
- [ ] **Chung:** Chốt `QuanLyKyTucXa.Domain` (15 lớp Entity, Enums, cây `CustomException`, `IUnitOfWork`) và **Hợp đồng giao tiếp TV1↔TV2**:
  - `IContractQueryService` (TV1 cung cấp cho TV2).
  - `IBillingQueryService` (TV2 cung cấp cho TV1).
  - `ContractCreatedEvent`, `ViolationRecordedEvent` (`IDomainEventDispatcher`).
- [ ] **Chung:** Dựng `QuanLyKyTucXa.UI/Forms/frm001_main_shell.cs`, `Program.cs` (DI Composition Root), `appsettings.json` (1 file cấu hình ngoài duy nhất) và thống nhất UI/UX (font, màu, định dạng tiền `#,##0`, ngày `dd/MM/yyyy`).

---

## GIAI ĐOẠN 2: PHÂN CÔNG DỌC — THÀNH VIÊN 1 (PHÂN HỆ LƯU TRÚ & NỘI TRÚ)

### 2.1. Phân tích & Thiết kế (TV1)
- [ ] Đặc tả ≥ 4 Use Case cốt lõi: Quản lý phòng/giường, Lập hợp đồng lưu trú (phức hợp), Chuyển phòng/Thanh lý hợp đồng (liên phân hệ), Ghi nhận vi phạm kỷ luật (liên phân hệ).
- [ ] Vẽ ≥ 2 sơ đồ hành vi: **State Diagram** (vòng đời `HopDong`) & **Sequence Diagram** (Luồng lập/thanh lý hợp đồng xuyên phân hệ TV1→TV2).
- [ ] Hoàn thiện phần UML các lớp thuộc phân hệ Lưu trú & đồng bộ vào UML tổng.

### 2.2. CSDL & DAL (TV1)
- [ ] Viết script tạo bảng + ràng buộc PK/FK/Check cho 8 bảng: `NGUOI_DUNG`, `VAI_TRO`, `TOA_NHA`, `LOAI_PHONG`, `PHONG`, `SINH_VIEN`, `HOP_DONG`, `LICH_SU_CHUYEN_PHONG`, `VI_PHAM_KY_LUAT`.
- [ ] Cài đặt Parameterized SQL 100% cho 6 Repository: `NguoiDungRepository`, `ToaNhaRepository`, `PhongRepository`, `SinhVienRepository`, `HopDongRepository`, `ViPhamRepository`.
- [ ] Chuẩn bị ≥ 60 dòng Seed Data (tài khoản 3 vai trò hash mật khẩu, tòa nhà, phòng, sinh viên, hợp đồng đủ trạng thái Hiệu lực/Hết hạn/Đã hủy, vi phạm).

### 2.3. BLL & Design Pattern (TV1)
- [ ] Cài đặt `PasswordHasher`, `AuthorizationGuard` (chặn quyền RBAC ngay tầng Service) và `AuthService`.
- [ ] Cài đặt `RoomManagementService`, `StudentService`, `ViolationService`.
- [ ] Cài đặt `ContractService` (implement `IContractQueryService`):
  - Dùng **State Pattern** (`IContractState`: `ActiveContractState`, `ExpiredContractState`, `TerminatedContractState`) bảo vệ chuyển trạng thái hợp lệ.
  - Dùng `IUnitOfWork` đảm bảo **ACID Transaction** khi lập hợp đồng (cập nhật sĩ số phòng + phát `ContractCreatedEvent`).
  - Gọi `IBillingQueryService.HasUnpaidDebt()` trước khi cho phép thanh lý hợp đồng.
  - Phát `ViolationRecordedEvent` khi ghi nhận vi phạm có tiền phạt.

### 2.4. Giao diện WinForms & Báo cáo (TV1)
- [ ] `frm000_dang_nhap.cs`: Đăng nhập hash, phân quyền menu theo 3 vai trò.
- [ ] `frm010_dm_nguoi_dung.cs`: Quản lý tài khoản & vai trò (chỉ Admin).
- [ ] `frm011_dm_toa_nha_phong.cs` (**Master-Detail**): Tòa nhà → Danh sách phòng/giường, lọc đa tiêu chí.
- [ ] `frm012_dm_sinh_vien.cs`: Quản lý hồ sơ sinh viên, tìm kiếm/lọc đa tiêu chí.
- [ ] `frm020_nv_hop_dong.cs` (**Master-Detail**): Lập hợp đồng, gia hạn, chuyển phòng, thanh lý (Validation 2 lớp).
- [ ] `frm021_nv_vi_pham_su_co.cs` (**Master-Detail**): Ghi nhận vi phạm/sự cố & mức phạt.
- [ ] `frm030_bc_luu_tru_lap_day.cs`: 2 báo cáo (Biểu đồ tỷ lệ lấp đầy theo tòa nhà + Danh sách SV lưu trú / sắp hết hạn HĐ) + gọi `IReportExporter` xuất Excel/PDF.

### 2.5. Kiểm thử (TV1)
- [ ] Viết **≥ 9 Unit Tests (AAA)** trong `tests/QuanLyKyTucXa.UnitTests/TV1/` (`ContractServiceTests`, `ContractStateTests`, `RoomManagementServiceTests`, `ViolationServiceTests`), trong đó **≥ 2 ca Mock `IBillingQueryService`** (chạy PASS không cần DB và không cần code thật TV2).
- [ ] Viết **≥ 4 Integration Tests**: Luồng lập/thanh lý HĐ liên phân hệ, Rollback khi lỗi giữa chừng, kiểm tra RBAC 3 vai trò.

---

## GIAI ĐOẠN 3: PHÂN CÔNG DỌC — THÀNH VIÊN 2 (PHÂN HỆ TÀI CHÍNH, DỊCH VỤ & BÁO CÁO)

### 3.1. Phân tích & Thiết kế (TV2)
- [ ] Đặc tả ≥ 4 Use Case cốt lõi: Quản lý dịch vụ & biểu giá, Chốt chỉ số điện nước theo kỳ (phức hợp), Lập hóa đơn tổng hợp & Thu tiền (phức hợp + liên phân hệ), Báo cáo doanh thu/công nợ & Dashboard tổng hợp.
- [ ] Vẽ ≥ 2 sơ đồ hành vi: **Sequence Diagram** (Luồng lập hóa đơn tự động từ sự kiện/chỉ số điện nước) & **State Diagram** (vòng đời `HoaDon`: Chưa thu → Thu một phần → Đã thanh toán / Quá hạn / Đã hủy).
- [ ] Hoàn thiện phần UML các lớp thuộc phân hệ Tài chính & đồng bộ vào UML tổng.

### 3.2. CSDL & DAL (TV2)
- [ ] Viết script tạo bảng + ràng buộc PK/FK (gồm ≥ 2 FK nối sang `HOP_DONG`, `PHONG`, `SINH_VIEN` của TV1) cho 5 bảng: `DICH_VU`, `CHI_SO_DIEN_NUOC`, `HOA_DON`, `CHI_TIET_HOA_DON`, `PHIEU_THU`.
- [ ] Cài đặt `DbConnectionFactory`, `SqlUnitOfWork` (dùng chung) và Parameterized SQL 100% cho 4 Repository: `DichVuRepository`, `ChiSoDienNuocRepository`, `HoaDonRepository`, `PhieuThuRepository`.
- [ ] Chuẩn bị ≥ 60 dòng Seed Data liên thông với dữ liệu TV1 (dịch vụ, chỉ số điện nước 3 tháng liên tiếp, hóa đơn & chi tiết hóa đơn đủ trạng thái Đã thu/Quá hạn/Công nợ, phiếu thu).

### 3.3. BLL & Design Pattern (TV2)
- [ ] Cài đặt `ServiceCatalogService`, `UtilityMeterService`, `ReportService`.
- [ ] Cài đặt `BillingService` (implement `IBillingQueryService`):
  - Dùng **Strategy Pattern** (`IPricingStrategy`: `StandardTieredPricingStrategy`, `PolicyDiscountPricingStrategy`) để tính tiền điện nước bậc thang & chính sách miễn giảm *(chuẩn bị sẵn cho Live OCP)*.
  - Dùng **Observer Handlers** (`ContractCreatedInvoiceHandler`, `ViolationRecordedFeeHandler`) lắng nghe sự kiện từ TV1 để tự động sinh hóa đơn cọc/phí phạt.
  - Dùng `IUnitOfWork` đảm bảo **ACID Transaction** khi lập hóa đơn + chi tiết hóa đơn và khi thu tiền (tạo `PHIEU_THU` + cập nhật trạng thái `HOA_DON`).
- [ ] Cài đặt **Factory Method Pattern** (`IReportExporter`, `ReportExporterFactory`, `ExcelReportExporter`, `PdfReportExporter`) xuất tệp sạch font Việt *(chuẩn bị sẵn cho Live OCP: thêm `CsvReportExporter`)*.

### 3.4. Giao diện WinForms & Báo cáo (TV2)
- [ ] `frm013_dm_dich_vu_bieu_gia.cs`: Quản lý danh mục dịch vụ & đơn giá.
- [ ] `frm022_nv_chot_dien_nuoc.cs` (**Master-Detail**): Chọn tòa nhà/kỳ tháng → Nhập chỉ số cũ/mới, tự tính tiêu thụ & thành tiền.
- [ ] `frm023_nv_hoa_don_thu_tien.cs` (**Master-Detail**): Lập hóa đơn tổng hợp (tiền phòng + điện nước + dịch vụ + phạt), tự tính tổng động, lập phiếu thu & theo dõi công nợ.
- [ ] `frm031_bc_doanh_thu_cong_no.cs`: 2 báo cáo (Doanh thu theo tháng/kỳ có biểu đồ + Công nợ & hóa đơn quá hạn) + xuất Excel/PDF.
- [ ] `frm032_bc_dashboard_tong_hop.cs`: **Dashboard tổng hợp liên phân hệ** (đối chiếu sĩ số lưu trú từ `IContractQueryService` của TV1 ↔ Doanh thu & Công nợ của TV2).

### 3.5. Kiểm thử (TV2)
- [ ] Viết **≥ 9 Unit Tests (AAA)** trong `tests/QuanLyKyTucXa.UnitTests/TV2/` (`BillingServiceTests`, `PricingStrategyTests`, `UtilityMeterServiceTests`, `ReportExporterFactoryTests`), trong đó **≥ 2 ca Mock `IContractQueryService`** (chạy PASS không cần DB và không cần code thật TV1).
- [ ] Viết **≥ 4 Integration Tests**: Luồng sinh hóa đơn/phạt từ TV1, Rollback khi lỗi ghi `CHI_TIET_HOA_DON`/`PHIEU_THU`, đối chiếu số liệu 2 báo cáo khớp 100% bảng tính tay trên Seed Data.

---

## GIAI ĐOẠN 4: TÍCH HỢP, CLEAN-ROOM & CHUẨN BỊ VẤN ĐÁP CHÉO (TUẦN CUỐI — CẢ 2 TV)

- [ ] **Gộp Seed Data & Script 1-Click:** Ghép `Database/02_seed_data_120plus.sql` (≥ 120 bản ghi liên thông) và test `Database/reset_db.ps1` chạy 1 lần sạch lỗi.
- [ ] **Chạy toàn bộ Test Suite:** Xác nhận ≥ 26 tests PASS 100% (tắt DB thật vẫn chạy PASS ≥ 18 Unit Tests).
- [ ] **Kiểm tra Clean-Room:** Clone repo sang thư mục mới, build & run theo `README.md` trong ≤ 3 phút.
- [ ] **Hồ sơ bàn giao:** Hoàn thiện `README.md` (hướng dẫn DB, Seed, tài khoản 3 vai trò, lệnh Test), Slide báo cáo, Video Demo 3–5 phút, điền bảng Tự kê khai khối lượng.
- [ ] **Tập Vấn đáp chéo & Live OCP (tắt AI):**
  - TV1 giải thích được `IPricingStrategy`, `ReportExporterFactory` và bảng `HOA_DON`/`CHI_TIET_HOA_DON` của TV2.
  - TV2 giải thích được `IContractState`, `ContractCreatedEvent` và bảng `HOP_DONG`/`VI_PHAM_KY_LUAT` của TV1.
  - Mỗi thành viên tự tập thêm 1 Concrete class mới (VD: `HolidayDiscountStrategy` hoặc `CsvReportExporter`) trong **2–3 phút** mà **0 dòng sửa đổi** ở Service/Context cũ.
