# REFACTOR_NOTES — Tách RestaurantCRM.API về kiến trúc 3 lớp

Refactor **thuần cấu trúc**: chỉ di chuyển/tách code từ `RestaurantCRM.API/Controllers` sang `RestaurantCRM.BusinessLogic`,
không đổi route, status code, chuỗi thông báo, JSON, truy vấn EF, thứ tự transaction.

## 1. Mốc trước refactor

- Nhánh `dev/tu`, fast-forward lên `main` tại commit **`411b3ae`** (code cũ dùng làm mốc).
- Build: API/BusinessLogic/DataAccess/Web build bằng `dotnet build` (SDK 9.0.321, target net8.0); App (.NET 4.7.2) build bằng MSBuild VS2022. 0 lỗi.
- Warning mốc của RestaurantCRM.API: **26 warning nullable** (CS8602×11, CS8620×5, CS8604×4, CS8601×2, CS8629×2, CS8600×1, CS8619×1). Refactor không được thêm warning mới.
- `docs/swagger_before.json`: swagger.json xuất từ code cũ (môi trường Development).

## 2. Cách kiểm chứng hành vi

> **Ghi chú:** Project `RestaurantCRM.API.Tests` và `docs/swagger_*.json` đã được gỡ sau khi hoàn tất kiểm chứng; có thể khôi phục từ lịch sử git (commit trước commit gỡ bỏ).

Project `RestaurantCRM.API.Tests` (xUnit + WebApplicationFactory):

- CSDL test **`RestaurantCRM_Test`** trên `.\SQLEXPRESS`, tạo lại trước **mỗi** luồng từ `Database/RestaurantCRM.sql` + `SampleData.sql`.
  File .sql gốc không bị sửa: nội dung được đọc vào bộ nhớ, đổi tên CSDL rồi chạy bằng `sqlcmd`; có chốt chặn từ chối chạy nếu script còn tham chiếu CSDL `RestaurantCRM` thật.
- Mỗi luồng ghi lại `status`, `content-type`, `body` của từng request **và** phần chênh lệch toàn bộ dữ liệu CSDL (mọi bảng, gồm `NGUYEN_LIEU.soLuongTon`, `LICH_SU_KHO`, `HOA_DON`, `THANH_TOAN`...) sau luồng.
- Snapshot ghi trên **code cũ** (`SNAPSHOT_RECORD=1`), sau đó mọi lần chạy phải khớp 100%.
- Chỉ chuẩn hóa giá trị ngẫu nhiên/theo thời gian: mã sinh từ Guid (`CT/LS/TL/DG/TT/KM/VCH/PTL/CTL…`), mã theo thời gian (`LSK…`, `KK…`, phần ngày của `HDyyMMdd-`/`PNyyMMdd-`), DateTime ≥ lúc bắt đầu chạy test, JWT, hash BCrypt, `traceId`, stack trace của trang lỗi 500.
  Mảng có phần tử mang khóa ngẫu nhiên (thứ tự theo khóa Guid, vốn không ổn định ngay trên code cũ) được sắp lại theo nội dung trước khi so.
- Bộ đếm tĩnh `CodeGenerator._lastHoaDonSeq/_lastHoaDonPrefix` được đưa về 0 (reflection, chỉ trong test) trước mỗi luồng để kết quả không phụ thuộc thứ tự chạy.
- Dữ liệu mẫu có ngày tuyệt đối (CTKM05 hiệu lực 01/10–31/12/2026): snapshot phụ thuộc ngày chạy, phải ghi và so trong cùng ngày (hoặc ghi lại trên code cũ `411b3ae`).
- **SQL**: `SqlCapture` nghe DiagnosticListener của EF Core, ghi nguyên văn mọi câu SQL theo thứ tự trong từng luồng (`Snapshots/Sql/*.sql`). Bản chuẩn được ghi trên **code cũ** (worktree tại commit baseline `170432e`, `SQL_RECORD=1`) và mọi lần chạy sau phải trùng từng ký tự — kiểm chứng trực tiếp ràng buộc “không đổi câu SQL do EF sinh ra” (878 câu SQL / 21 luồng).
- `SwaggerExport` xuất `docs/swagger_after.json` và so `paths` + `components` với `swagger_before.json`.

Chạy: `dotnet test RestaurantCRM.API.Tests` (cần SQL Server Express `.\SQLEXPRESS` và `sqlcmd`).

## 3. Danh sách endpoint (trước refactor)

Ủy quyền: `ChiNhanVienConvention` (trong `Helpers/JwtHelper.cs`) tự gắn policy “đã đăng nhập + vai trò NhanVien” cho mọi controller `Admin*` (trừ `AdminAuth`) và `ThongKe`. Không controller nào có `[AllowAnonymous]`.

| Controller | Method | Route | Ủy quyền |
|---|---|---|---|
| AdminAuthController | POST | `/api/AdminAuth/Login` | Ẩn danh |
| AdminBackupController | GET | `/api/AdminBackup` | ChiNhanVienConvention → NhanVien |
| AdminBackupController | POST | `/api/AdminBackup` | ChiNhanVienConvention → NhanVien |
| AdminBackupController | DELETE | `/api/AdminBackup/{fileName}` | ChiNhanVienConvention → NhanVien |
| AdminBackupController | GET | `/api/AdminBackup/download/{fileName}` | ChiNhanVienConvention → NhanVien |
| AdminBackupController | POST | `/api/AdminBackup/restore` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | GET | `/api/AdminDanhGia` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | POST | `/api/AdminDanhGia/{id}/Reply` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | DELETE | `/api/AdminDanhGia/{id}/Reply/{maTraLoi}` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | PUT | `/api/AdminDanhGia/{id}/Reply/{maTraLoi}` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | PUT | `/api/AdminDanhGia/{id}/TrangThai` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | PUT | `/api/AdminDanhGia/{id}/XuLy` | ChiNhanVienConvention → NhanVien |
| AdminDanhGiaController | GET | `/api/AdminDanhGia/PhanTichMon` | ChiNhanVienConvention → NhanVien |
| AdminHoaDonController | GET | `/api/AdminHoaDon` | ChiNhanVienConvention → NhanVien |
| AdminHoaDonController | GET | `/api/AdminHoaDon/{id}` | ChiNhanVienConvention → NhanVien |
| AdminHoaDonController | GET | `/api/AdminHoaDon/{id}/LichSuTrangThai` | ChiNhanVienConvention → NhanVien |
| AdminHoaDonController | PUT | `/api/AdminHoaDon/{id}/TrangThai` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | GET | `/api/AdminKhachHang` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | POST | `/api/AdminKhachHang` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | DELETE | `/api/AdminKhachHang/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | GET | `/api/AdminKhachHang/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | PUT | `/api/AdminKhachHang/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | PUT | `/api/AdminKhachHang/{id}/DoiMatKhau` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | GET | `/api/AdminKhachHang/{id}/SoThich` | ChiNhanVienConvention → NhanVien |
| AdminKhachHangController | PUT | `/api/AdminKhachHang/{id}/Status` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | POST | `/api/AdminKhaoSat` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | DELETE | `/api/AdminKhaoSat/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | PUT | `/api/AdminKhaoSat/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | POST | `/api/AdminKhaoSat/{id}/CauHoi` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | DELETE | `/api/AdminKhaoSat/{id}/CauHoi/{cauHoiId}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | PUT | `/api/AdminKhaoSat/{id}/CauHoi/{cauHoiId}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | PUT | `/api/AdminKhaoSat/{id}/CauHoi/{cauHoiId}/TuyChon/{tuyChonId}` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/{id}/DoiTuong` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | PUT | `/api/AdminKhaoSat/{id}/DoiTuong` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/{id}/NguoiDaTraLoi` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/{id}/results` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | PUT | `/api/AdminKhaoSat/{id}/status` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/SoThich` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | POST | `/api/AdminKhaoSat/SoThich` | ChiNhanVienConvention → NhanVien |
| AdminKhaoSatController | GET | `/api/AdminKhaoSat/SoThich/KhachHang` | ChiNhanVienConvention → NhanVien |
| AdminKhoController | GET | `/api/AdminKho` | ChiNhanVienConvention → NhanVien |
| AdminKhoController | GET | `/api/AdminKho/DoiSoat` | ChiNhanVienConvention → NhanVien |
| AdminKhoController | POST | `/api/AdminKho/KiemKe` | ChiNhanVienConvention → NhanVien |
| AdminKhoController | GET | `/api/AdminKho/TheKho/{maNguyenLieu}` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | GET | `/api/AdminKhuyenMai/AvailableDishes` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | GET | `/api/AdminKhuyenMai/ChuongTrinh` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | POST | `/api/AdminKhuyenMai/ChuongTrinh` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | DELETE | `/api/AdminKhuyenMai/ChuongTrinh/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | PUT | `/api/AdminKhuyenMai/ChuongTrinh/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | GET | `/api/AdminKhuyenMai/LoaiMon` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | GET | `/api/AdminKhuyenMai/Voucher` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | POST | `/api/AdminKhuyenMai/Voucher` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | DELETE | `/api/AdminKhuyenMai/Voucher/{id}` | ChiNhanVienConvention → NhanVien |
| AdminKhuyenMaiController | PUT | `/api/AdminKhuyenMai/Voucher/{id}` | ChiNhanVienConvention → NhanVien |
| AdminLoaiMonController | GET | `/api/AdminLoaiMon` | ChiNhanVienConvention → NhanVien |
| AdminLoaiMonController | POST | `/api/AdminLoaiMon` | ChiNhanVienConvention → NhanVien |
| AdminLoaiMonController | DELETE | `/api/AdminLoaiMon/{id}` | ChiNhanVienConvention → NhanVien |
| AdminLoaiMonController | PUT | `/api/AdminLoaiMon/{id}` | ChiNhanVienConvention → NhanVien |
| AdminMonAnController | GET | `/api/AdminMonAn` | ChiNhanVienConvention → NhanVien |
| AdminMonAnController | POST | `/api/AdminMonAn` | ChiNhanVienConvention → NhanVien |
| AdminMonAnController | DELETE | `/api/AdminMonAn/{id}` | ChiNhanVienConvention → NhanVien |
| AdminMonAnController | GET | `/api/AdminMonAn/{id}` | ChiNhanVienConvention → NhanVien |
| AdminMonAnController | PUT | `/api/AdminMonAn/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNguyenLieuController | GET | `/api/AdminNguyenLieu` | ChiNhanVienConvention → NhanVien |
| AdminNguyenLieuController | POST | `/api/AdminNguyenLieu` | ChiNhanVienConvention → NhanVien |
| AdminNguyenLieuController | DELETE | `/api/AdminNguyenLieu/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNguyenLieuController | GET | `/api/AdminNguyenLieu/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNguyenLieuController | PUT | `/api/AdminNguyenLieu/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNhaCungCapController | GET | `/api/AdminNhaCungCap` | ChiNhanVienConvention → NhanVien |
| AdminNhaCungCapController | POST | `/api/AdminNhaCungCap` | ChiNhanVienConvention → NhanVien |
| AdminNhaCungCapController | DELETE | `/api/AdminNhaCungCap/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNhaCungCapController | PUT | `/api/AdminNhaCungCap/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNhaCungCapController | PUT | `/api/AdminNhaCungCap/{id}/toggle-status` | ChiNhanVienConvention → NhanVien |
| AdminNhanVienController | GET | `/api/AdminNhanVien` | ChiNhanVienConvention → NhanVien |
| AdminNhanVienController | POST | `/api/AdminNhanVien` | ChiNhanVienConvention → NhanVien |
| AdminNhanVienController | DELETE | `/api/AdminNhanVien/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNhanVienController | PUT | `/api/AdminNhanVien/{id}` | ChiNhanVienConvention → NhanVien |
| AdminNhanVienController | PUT | `/api/AdminNhanVien/{id}/doi-mat-khau` | ChiNhanVienConvention → NhanVien |
| AdminPhieuNhapController | GET | `/api/AdminPhieuNhap` | ChiNhanVienConvention → NhanVien |
| AdminPhieuNhapController | POST | `/api/AdminPhieuNhap` | ChiNhanVienConvention → NhanVien |
| AdminPhieuNhapController | GET | `/api/AdminPhieuNhap/{id}` | ChiNhanVienConvention → NhanVien |
| AdminVaiTroController | GET | `/api/AdminVaiTro` | ChiNhanVienConvention → NhanVien |
| AdminVaiTroController | POST | `/api/AdminVaiTro` | ChiNhanVienConvention → NhanVien |
| AdminVaiTroController | DELETE | `/api/AdminVaiTro/{id}` | ChiNhanVienConvention → NhanVien |
| AdminVaiTroController | PUT | `/api/AdminVaiTro/{id}` | ChiNhanVienConvention → NhanVien |
| AdminVaiTroController | GET | `/api/AdminVaiTro/Permissions` | ChiNhanVienConvention → NhanVien |
| DanhGiaController | GET | `/api/DanhGia/DaDanhGia/{maKhachHang}` | Ẩn danh |
| DanhGiaController | POST | `/api/DanhGia/DonHang` | Ẩn danh |
| DanhGiaController | PUT | `/api/DanhGia/DonHang` | Ẩn danh |
| DanhGiaController | GET | `/api/DanhGia/DonHang/{maHoaDon}` | Ẩn danh |
| DanhGiaController | GET | `/api/DanhGia/KhachHang/{maKhachHang}` | Ẩn danh |
| DanhGiaController | GET | `/api/DanhGia/KiemTraDonHang/{maHoaDon}` | Ẩn danh |
| DanhGiaController | GET | `/api/DanhGia/MonAn/{maMon}` | Ẩn danh |
| HoaDonController | POST | `/api/HoaDon` | [Authorize(Roles = NhanVien,KhachHang)] |
| HoaDonController | GET | `/api/HoaDon/{id}` | [Authorize(Roles = NhanVien,KhachHang)] |
| HoaDonController | PUT | `/api/HoaDon/{id}/HuyDon` | [Authorize(Roles = KhachHang)] |
| HoaDonController | POST | `/api/HoaDon/KiemTraGioHang` | Ẩn danh |
| HoaDonController | GET | `/api/HoaDon/LichSu/{maKhachHang}` | [Authorize(Roles = NhanVien,KhachHang)] |
| HoaDonController | POST | `/api/HoaDon/TinhTienGioHang` | Ẩn danh |
| KhachHangController | POST | `/api/KhachHang/DangKy` | Ẩn danh |
| KhachHangController | POST | `/api/KhachHang/DangNhap` | Ẩn danh |
| KhachHangController | PUT | `/api/KhachHang/DiaChi/{id}` | Ẩn danh |
| KhachHangController | PUT | `/api/KhachHang/DoiMatKhau/{id}` | Ẩn danh |
| KhachHangController | GET | `/api/KhachHang/ThongTin/{id}` | Ẩn danh |
| KhachHangController | PUT | `/api/KhachHang/ThongTin/{id}` | Ẩn danh |
| KhaoSatController | GET | `/api/KhaoSat/{id}` | Ẩn danh |
| KhaoSatController | GET | `/api/KhaoSat/DanhSach` | Ẩn danh |
| KhaoSatController | GET | `/api/KhaoSat/LichSu` | Ẩn danh |
| KhaoSatController | GET | `/api/KhaoSat/SoThich` | Ẩn danh |
| KhaoSatController | PUT | `/api/KhaoSat/SoThich` | Ẩn danh |
| KhaoSatController | GET | `/api/KhaoSat/SoThich/MonYeuThich` | Ẩn danh |
| KhaoSatController | PUT | `/api/KhaoSat/SoThich/MonYeuThich/{maMon}` | Ẩn danh |
| KhaoSatController | POST | `/api/KhaoSat/TraLoi` | Ẩn danh |
| KhuyenMaiController | GET | `/api/KhuyenMai/KiemTraVoucher` | Ẩn danh |
| KhuyenMaiController | GET | `/api/KhuyenMai/Vouchers` | Ẩn danh |
| LoaiMonController | GET | `/api/LoaiMon` | Ẩn danh |
| MonAnController | GET | `/api/MonAn` | Ẩn danh |
| MonAnController | GET | `/api/MonAn/{id}` | Ẩn danh |
| MonAnController | GET | `/api/MonAn/TheoLoai/{maLoai}` | Ẩn danh |
| ThongKeController | GET | `/api/ThongKe/BaoCaoDoanhThuTheoQuy` | ChiNhanVienConvention → NhanVien |
| ThongKeController | GET | `/api/ThongKe/DashboardMetrics` | ChiNhanVienConvention → NhanVien |
| ThongKeController | GET | `/api/ThongKe/DoanhThuTheoThang` | ChiNhanVienConvention → NhanVien |
| ThongKeController | GET | `/api/ThongKe/MonBanChay` | ChiNhanVienConvention → NhanVien |
| ThongKeController | GET | `/api/ThongKe/PhanTichKhachHang` | ChiNhanVienConvention → NhanVien |

## 4. Quyết định thiết kế

_(cập nhật theo từng giai đoạn)_

- `RestaurantCRM.API.csproj` thêm `<InternalsVisibleTo Include="RestaurantCRM.API.Tests" />` để `WebApplicationFactory<Program>` dùng được `Program` (internal). Không ảnh hưởng runtime. **(Đã gỡ cùng project test** — project `RestaurantCRM.API.Tests` và `docs/swagger_*.json` đã được gỡ sau khi hoàn tất kiểm chứng; có thể khôi phục từ lịch sử git (commit trước commit gỡ bỏ).)
- **Package BusinessLogic** (cùng version đang resolve trong API/DataAccess, không đổi version package hiện có):
  `Microsoft.EntityFrameworkCore` 8.0.0 + `Microsoft.EntityFrameworkCore.Relational` 8.0.0 (để service giữ nguyên `Include/AsNoTracking/ExecuteUpdateAsync/ToListAsync`),
  `Microsoft.Data.SqlClient` 5.1.1 (`DbErrorHelper` đọc `SqlException.Number`), `BCrypt.Net-Next` 4.2.0 (`PasswordVerifier`).
- **Namespace**: mọi service nghiệp vụ dùng chung namespace `RestaurantCRM.BusinessLogic.Services` (thư mục con theo module chỉ để tổ chức file).
  Không đặt namespace theo module (`…Services.HoaDon`, `…Services.KhachHang`…) vì tên namespace sẽ che mất tên entity `HoaDon`, `KhachHang`… cho toàn bộ code trong `…Services`.
- **DTO**: toàn bộ `RestaurantCRM.API/DTOs/*.cs` chuyển sang `RestaurantCRM.BusinessLogic/DTOs/`, namespace `RestaurantCRM.BusinessLogic.DTOs`; controller chỉ đổi `using`. Tên class giữ nguyên nên schema id của Swagger không đổi.
- **Helper chuyển sang `RestaurantCRM.BusinessLogic.Helpers`** (thân hàm nguyên văn, vẫn static): `DbErrorHelper`, `KhachHangMoiHelper`, `PasswordVerifier`, `KhachHangValidator`.
  `JwtHelper`, `VaiTroToken`, `ChiNhanVienConvention` ở lại API (phụ thuộc JWT/MVC).
- **`KhoService`, `SoThichService`, `AdminKhaoSatService`** (static, trước ở `API/Services`) chuyển nguyên văn sang `BusinessLogic/Services/{Kho,KhaoSat}/`; được chuyển thành service instance + interface ở module tương ứng.
- **Kết quả trung lập HTTP**: `BusinessLogic/Common/KetQua.cs` (`KetQuaLoai`, `KetQua<T>`, `KetQuaLoi`, factory `KetQua.Ok/BadRequest/NotFound/...`).
  `KetQua<T>` phân biệt 3 dạng thân lỗi vì `[ApiController]` xử lý khác nhau: chuỗi (`ThongBao`), đối tượng (`NoiDungLoi`), không body (`KhongCoBody` → `NotFound()`/`BadRequest()` sinh ProblemDetails).
  `API/Helpers/KetQuaExtensions.ToActionResult` ánh xạ ngược đúng lời gọi cũ (`Ok`, `StatusCode(201, x)`, `NoContent`, `BadRequest`, `NotFound`, `Conflict`, `Unauthorized`, `Forbid`, `StatusCode(500, x)`).
- **DI**: `RestaurantCRM.BusinessLogic.DependencyInjection.AddBusinessLogic()` đăng ký service (Scoped), gọi trong `Program.cs` ngay sau `AddDataAccess`. Dòng `AddScoped<IRestaurantService, RestaurantService>()` giữ nguyên.
- **Schema patch**: khối bổ sung cột `DANH_GIA.daXuLy` chuyển nguyên văn sang `DataAccess/SchemaPatches.EnsureSchemaPatches(IServiceProvider, ILogger)`, gọi tại đúng vị trí cũ với `app.Logger` (giữ category log, câu SQL, try/catch, message).

## 5. Bảng ánh xạ Controller → Service

Quy ước: thân hàm được cắt nguyên khối sang service; `return X(...)` → `return KetQua.X(...)`; controller gọi `this.ToActionResult(...)`.
Anonymous object trả JSON → record cùng tên/thứ tự/kiểu thuộc tính trong `BusinessLogic/DTOs/Responses`.

### 5.1 LoaiMon — `ILoaiMonService` / `LoaiMonService` (`Services/LoaiMon/LoaiMonService.cs`)

| Hàm cũ | Hàm mới |
|---|---|
| `LoaiMonController.GetLoaiMons` | `ILoaiMonService.DanhSachAsync` |
| `AdminLoaiMonController.GetLoaiMons` | `ILoaiMonService.DanhSachQuanTriAsync` |
| `AdminLoaiMonController.PostLoaiMon` | `ILoaiMonService.ThemAsync` |
| `AdminLoaiMonController.PutLoaiMon` | `ILoaiMonService.CapNhatAsync` |
| `AdminLoaiMonController.DeleteLoaiMon` | `ILoaiMonService.XoaAsync` (anonymous `{ Message }` → `XoaLoaiMonKetQua`) |
| `AdminLoaiMonController.LoaiMonExists` (private) | `LoaiMonService.LoaiMonExists` (private) |

### 5.2 MonAn — `IMonAnService` / `MonAnService`, `IAdminMonAnService` / `AdminMonAnService` (`Services/MonAn/`)

| Hàm cũ | Hàm mới |
|---|---|
| `MonAnController.GetMonAns` | `IMonAnService.DanhSachAsync(search, maLoai, sort)` (anonymous → `MonAnBanDto`) |
| `MonAnController.GetMonAnsByLoai` | `IMonAnService.TheoLoaiAsync` |
| `MonAnController.GetMonAn` | `IMonAnService.ChiTietAsync` (`NotFound()` không body giữ nguyên qua `KetQua.NotFound()`) |
| `MonAnController.GetActiveLoaiPromosAsync`, `CalculateDonGiaSauGiam`, `RemoveDiacritics` (private) | cùng tên, private trong `MonAnService` |
| `AdminMonAnController.GetMonAns` | `IAdminMonAnService.DanhSachAsync` (anonymous → `MonAnQuanTriDto`) |
| `AdminMonAnController.GetMonAn` | `IAdminMonAnService.ChiTietAsync` |
| `AdminMonAnController.PostMonAn` | `IAdminMonAnService.ThemAsync` → `KetQuaLoai.Created`; controller vẫn gọi `CreatedAtAction(nameof(GetMonAn), new { id }, body)` (cần thông tin route của MVC) |
| `AdminMonAnController.PutMonAn` | `IAdminMonAnService.CapNhatAsync` |
| `AdminMonAnController.DeleteMonAn` | `IAdminMonAnService.XoaAsync` |
| `AdminMonAnController.KiemTraDinhLuongAsync`, `ChuanHoaTrangThaiMon`, `TrungCongThucAsync` (private) | cùng tên, private trong `AdminMonAnService` |

Anonymous `{ Message }` dùng chung record `ThongBaoKetQua`.

### 5.3 NhaCungCap — `INhaCungCapService` / `NhaCungCapService` (`Services/NhaCungCap/`)

| Hàm cũ | Hàm mới |
|---|---|
| `AdminNhaCungCapController.GetAll` | `INhaCungCapService.DanhSachAsync(trangThai)` |
| `AdminNhaCungCapController.Create` | `INhaCungCapService.ThemAsync` (`StatusCode(201, x)` → `KetQua.Created`) |
| `AdminNhaCungCapController.Update` | `INhaCungCapService.CapNhatAsync` (`NotFound()` không body + `throw;` giữ nguyên) |
| `AdminNhaCungCapController.Delete` | `INhaCungCapService.XoaAsync` (anonymous → `XoaNhaCungCapKetQua`) |
| `AdminNhaCungCapController.ToggleStatus` | `INhaCungCapService.DoiTrangThaiAsync` (anonymous → `DoiTrangThaiNhaCungCapKetQua`) |
| `AdminNhaCungCapController.NhaCungCapExists` (private) | `NhaCungCapService.NhaCungCapExists` (private) |

### 5.4 NguyenLieu — `INguyenLieuService` / `NguyenLieuService` (`Services/NguyenLieu/`)

| Hàm cũ | Hàm mới |
|---|---|
| `AdminNguyenLieuController.GetNguyenLieus` | `INguyenLieuService.DanhSachAsync(trangThai)` |
| `AdminNguyenLieuController.GetNguyenLieu` | `INguyenLieuService.ChiTietAsync` (controller vẫn `return entity;` qua chuyển đổi ngầm của `ActionResult<NguyenLieu>`) |
| `AdminNguyenLieuController.PostNguyenLieu` | `INguyenLieuService.ThemAsync` → `Created`; controller giữ `CreatedAtAction(nameof(GetNguyenLieu), ...)`; nhánh `throw;` giữ nguyên |
| `AdminNguyenLieuController.PutNguyenLieu` | `INguyenLieuService.CapNhatAsync` |
| `AdminNguyenLieuController.DeleteNguyenLieu` | `INguyenLieuService.XoaAsync` (anonymous `{ Message }` → `ThongBaoKetQua`) |
| `AdminNguyenLieuController.TrangThaiHopLe` (static) | `NguyenLieuService.TrangThaiHopLe` (static) |

### 5.5 Kho / PhieuNhap — `IKhoService` / `KhoService`, `IPhieuNhapService` / `PhieuNhapService` (`Services/Kho/`)

`KhoService` (trước là static class trong `API/Services`) chuyển thành `partial class KhoService : IKhoService`:
- Hàm thuần **giữ `public static`**: `GiaVonNguyenLieu`, `GiaVonMon`, `TinhSoSuatKhaDung`, `TaoMaChungTu`, `TaoMaLichSu` (private).
- **`private static int _demMa` + `Interlocked.Increment` giữ nguyên static** (dùng chung toàn ứng dụng như cũ).
- Hàm truy cập CSDL thành instance, thân hàm nguyên văn, chỉ bỏ tham số `IRestaurantService s` (dùng trường `_service` — cùng instance scoped, nên cùng DbContext/transaction với service gọi):
  `TimMaNhanVienAsync`, `KhoaHoaDonAsync`, `KhoaVaDocAsync`, `GhiAsync`, `XuatChoHoaDonAsync`, `HoanTheoHoaDonAsync`, `NhapAsync`, `KiemKeAsync`. Thứ tự khóa theo mã tăng dần không đổi.

| Hàm cũ | Hàm mới |
|---|---|
| `AdminKhoController.GetTonKho` | `IKhoService.DanhSachTonKhoAsync` (anonymous trong `Select` EF → `TonKhoDto`, MemberInit, cùng thứ tự cột) |
| `AdminKhoController.KiemKe` | `IKhoService.LapPhieuKiemKeAsync` (`List<object>` giữ nguyên, phần tử → `KiemKeDongKetQua`; body → `KiemKeKetQua`) |
| `AdminKhoController.TheKho` | `IKhoService.TheKhoAsync` (→ `TheKhoDto`, `TheKhoDongDto`) |
| `AdminKhoController.DoiSoat` | `IKhoService.DoiSoatAsync` (truy vấn giữ nguyên anonymous vì có `.Where` sau `.Select`; đổi sang `DoiSoatDongDto` sau `ToListAsync`) |
| `AdminKhoController.SoLuongToiDa` (const) | `KhoService.SoLuongToiDa` (const, file `KhoService.ManHinhKho.cs`) |
| `AdminPhieuNhapController.GetAll` | `IPhieuNhapService.DanhSachAsync` (→ `PhieuNhapDto`) |
| `AdminPhieuNhapController.GetById` | `IPhieuNhapService.ChiTietAsync` (→ `PhieuNhapChiTietDto`, `ChiTiet` vẫn là `IEnumerable` lười `OrderBy().Select()`) |
| `AdminPhieuNhapController.Create` | `IPhieuNhapService.LapPhieuAsync` → `Created`; controller giữ `CreatedAtAction(nameof(GetById), ...)` |

Tạm thời (đến module HoaDon): `HoaDonController`, `AdminHoaDonController` được inject `IKhoService` thay cho lời gọi static `KhoService.X(_service, ...)`.

### 5.6 KhachHang — `IKhachHangService` / `KhachHangService`, `IAdminKhachHangService` / `AdminKhachHangService` (`Services/KhachHang/`)

| Hàm cũ | Hàm mới |
|---|---|
| `KhachHangController.DangKy` | `IKhachHangService.DangKyAsync` (→ `KhachHangMoiKetQua`) |
| `KhachHangController.DangNhap` | `IKhachHangService.DangNhapAsync(request, taoToken)` — JWT vẫn tạo ở API: controller truyền delegate `kh => JwtHelper.TaoToken(...)`, service gọi đúng tại vị trí dòng tạo token cũ (→ `DangNhapKhachHangKetQua`) |
| `KhachHangController.ThongTin` | `IKhachHangService.ThongTinAsync` (→ `ThongTinKhachHangDto`) |
| `KhachHangController.CapNhatThongTin` / `CapNhatDiaChi` / `DoiMatKhau` | `CapNhatThongTinAsync` / `CapNhatDiaChiAsync` / `DoiMatKhauAsync` (body chuỗi giữ nguyên → `KetQua<string>`, vẫn trả text/plain) |
| `AdminKhachHangController.GetKhachHangs` | `IAdminKhachHangService.DanhSachAsync` (→ `KhachHangQuanTriDto` trong `Select` EF) |
| `AdminKhachHangController.GetKhachHang` | `IAdminKhachHangService.ChiTietAsync` (danh sách lồng trong projection EF → `LichSuDanhGiaKhachDto`, `LichSuKhaoSatKhachDto`, `LichSuHoaDonKhachDto`; vỏ ngoài projection giữ anonymous vì chỉ dùng nội bộ; kết quả → `KhachHangChiTietDto`, `MonUaThichKhachDto`) |
| `AdminKhachHangController.GetSoThich` | `IAdminKhachHangService.SoThichAsync` (2 anonymous → `SoThichKhachHangDto`, `SoThichCauHoiKhachDto`, `SoThichDapAnKhachDto`) |
| `AdminKhachHangController.CreateKhachHang` / `UpdateKhachHang` / `UpdateStatus` / `DeleteKhachHang` / `DoiMatKhau` | `ThemAsync` / `CapNhatAsync` / `CapNhatTrangThaiAsync` / `XoaAsync` / `DoiMatKhauAsync` |
| `AdminKhachHangController` hằng số + `ChuanHoa`, `KiemTraDuLieu` (private) | giữ nguyên trong `AdminKhachHangService` |

### 5.7 NhanVien / VaiTro / Auth — `INhanVienService`, `IVaiTroService`, `IAuthService` (`Services/NhanVien/`)

| Hàm cũ | Hàm mới |
|---|---|
| `AdminNhanVienController.GetNhanViens` | `INhanVienService.DanhSachAsync` |
| `AdminNhanVienController.CreateNhanVien` | `INhanVienService.ThemAsync` (→ `NhanVienMoiKetQua`; nhánh lỗi FK vẫn ném `DbUpdateException` → 500 như cũ) |
| `AdminNhanVienController.UpdateNhanVien` / `ChangePassword` / `DeleteNhanVien` | `CapNhatAsync` / `DoiMatKhauAsync` / `KhoaAsync` (MD5 giữ nguyên) |
| `AdminVaiTroController.GetAvailablePermissions` / `GetVaiTros` | `IVaiTroService.DanhMucQuyenAsync` / `DanhSachAsync` |
| `AdminVaiTroController.CreateVaiTro` / `UpdateVaiTro` / `DeleteVaiTro` | `IVaiTroService.ThemAsync` (→ `VaiTroMoiKetQua`) / `CapNhatAsync` / `XoaAsync` |
| `AdminAuthController.Login` | `IAuthService.DangNhapNhanVienAsync(request, taoToken)` — JWT tạo ở API qua delegate, gọi đúng vị trí thuộc tính `token` cũ (→ `DangNhapNhanVienKetQua`, `NhanVienDangNhapDto`) |

### 5.8 KhuyenMai — `IKhuyenMaiService` / `KhuyenMaiService`, `IAdminKhuyenMaiService` / `AdminKhuyenMaiService` (`Services/KhuyenMai/`)

| Hàm cũ | Hàm mới |
|---|---|
| `KhuyenMaiController.GetVouchers` | `IKhuyenMaiService.DanhSachVoucherAsync` (3 projection EF → cùng record `VoucherCongKhaiDto` rồi `Concat`) |
| `KhuyenMaiController.KiemTraVoucher` | `IKhuyenMaiService.KiemTraVoucherAsync` → `KetQua<object>`: `KiemTraVoucherLoi` (`{valid=false,message}`), `KiemTraVoucherHopLe` (toàn đơn / theo loại), `KiemTraVoucherMonHopLe` (theo món — **không** có `giaTriDonToiThieu`, đúng như JSON cũ). Nhánh mã rỗng vẫn là `BadRequest(object)` |
| `AdminKhuyenMaiController.GetAllChuongTrinh` | `IAdminKhuyenMaiService.DanhSachChuongTrinhAsync` (→ `ChuongTrinhKhuyenMaiDto`) |
| `AdminKhuyenMaiController.CreateChuongTrinh` / `UpdateChuongTrinh` | `ThemChuongTrinhAsync` / `CapNhatChuongTrinhAsync` (→ `DuLieuKetQua<ChuongTrinhKhuyenMai>`) |
| `AdminKhuyenMaiController.DeleteChuongTrinh` / `DeleteVoucher` | `XoaChuongTrinhAsync` / `XoaVoucherAsync` (→ `XoaMemKetQua`) |
| `AdminKhuyenMaiController.GetAllVouchers` | `DanhSachVoucherAsync` (projection EF thô giữ anonymous, bước ghép trong bộ nhớ → `VoucherQuanTriDto`) |
| `AdminKhuyenMaiController.CreateVoucher` / `UpdateVoucher` | `ThemVoucherAsync` / `CapNhatVoucherAsync` → `KetQua<object>` chứa `DuLieuKetQua<KmTheoSp / KmTheoLoai / KmTheoDonHang>` (kiểu khai báo của `data` giữ đúng kiểu entity) |
| `AdminKhuyenMaiController.GetAvailableDishes` / `GetLoaiMon` | `DanhSachMonApDungAsync` (→ `MonApDungKhuyenMaiDto`) / `DanhSachLoaiMonAsync` (→ `LoaiMonRutGonDto`) |

Ghi chú: `KiemTraVoucherHopLe.GiaTriGiamThucTe` là `double`; nhánh theo loại cũ gán hằng `0` kiểu `int` — JSON vẫn là `0`, snapshot khớp.
Warning giảm (CS8620 ×4 do `Concat` các anonymous lệch nullability biến mất vì dùng chung record).

### 5.9 HoaDon / AdminHoaDon — `IHoaDonService` / `HoaDonService`, `IAdminHoaDonService` / `AdminHoaDonService` (`Services/HoaDon/`)

`HoaDonService` được tạo bằng cách sao chép nguyên file controller rồi chỉ thay cơ học: `return X(` → `return KetQua.X(`, chữ ký hàm, 4 chỗ đọc `User`, và anonymous → record (diff controller cũ ↔ service chỉ gồm đúng các dòng đó).
Thứ tự trong transaction tạo đơn giữ nguyên: `BeginTransaction` → `CodeGenerator.GenerateMaHoaDonAsync` → `KhoService.XuatChoHoaDonAsync` (khóa nguyên liệu theo mã tăng dần) → `LoadActiveTier1PromosAsync(lockRows: true)` (khóa KM theo mã tăng dần) → `ApplyVoucherAsync(lockRow: true)` → so `TongThanhToanDuKien` → `SaveChanges` → `Commit`/`Rollback`.

| Hàm cũ | Hàm mới |
|---|---|
| `HoaDonController.KiemTraGioHang` | `IHoaDonService.KiemTraGioHangAsync` (trả `CartCheckResult`) |
| `HoaDonController.TinhTienGioHang` | `IHoaDonService.TinhTienGioHangAsync` (trả `CartPreviewResult`) |
| `HoaDonController.CreateOrder` | `IHoaDonService.TaoDonAsync(request, maTuToken, laNhanVien)` — controller đọc `User.MaNguoiDung()`, `User.IsInRole(NhanVien)`; thứ tự kiểm tra (đơn rỗng → 400 trước, thiếu mã token → 401 sau) giữ nguyên trong service (→ `TaoDonKetQua`) |
| `HoaDonController.CancelOrder` | `IHoaDonService.HuyDonAsync(id, maKhachHang)` |
| `HoaDonController.GetLichSuHoaDon` | `IHoaDonService.LichSuAsync(maKhachHang, laNhanVien, maNguoiDung)` (`Forbid()` → `KetQua.Forbidden()`; → `DonHangLichSuDto`) |
| `HoaDonController.GetChiTietHoaDon` | `IHoaDonService.ChiTietAsync(id, laNhanVien, maNguoiDung)` (→ `DonHangChiTietDto`) |
| `PhanTichDon`, `PhanTichDonAsync`, `Tier1PromoContext`, `TinhMucGiamDonVi`, `LoadActiveTier1PromosAsync`, `ChonKhuyenMaiTang1TuDong`, `PhanBoDongMonTang1`, `KiemTraVoucherCoBanAsync`, `ApplyVoucherAsync`, `SoLuongToiDaMoiDong` (private) | nguyên văn, private trong `HoaDonService` |
| `AdminHoaDonController.GetAllHoaDons` / `GetChiTietHoaDon` / `GetLichSuTrangThai` | `IAdminHoaDonService.DanhSachAsync` / `ChiTietAsync` / `LichSuTrangThaiAsync` (→ `HoaDonQuanTriDto`, `HoaDonQuanTriChiTietDto`, `LichSuTrangThaiDto`) |
| `AdminHoaDonController.UpdateTrangThaiHoaDon` | `IAdminHoaDonService.CapNhatTrangThaiAsync` (transaction không try/catch giữ nguyên → exception vẫn thành 500) |
| `AdminHoaDonController.StatusOrder`, `NormalizeStatus` (private static) | nguyên văn trong `AdminHoaDonService` |

Logger: `ILogger<HoaDonController>` → `ILogger<HoaDonService>` (category đổi theo tên lớp), message template và tham số giữ nguyên.
Lời gọi tạm `IKhoService` trong 2 controller (ghi ở 5.5) đã bỏ: controller giờ chỉ phụ thuộc `IHoaDonService` / `IAdminHoaDonService`.
Warning giảm CS8619 ×1 (2 anonymous `KhachHang` lệch nullability → cùng record `KhachHangHoaDonDto`).

### 5.10 DanhGia — `IDanhGiaService` / `DanhGiaService`, `IAdminDanhGiaService` / `AdminDanhGiaService` (`Services/DanhGia/`)

| Hàm cũ | Hàm mới |
|---|---|
| `DanhGiaController.GetDanhGiaByMonAn` / `GetDanhGiaByKhachHang` | `IDanhGiaService.TheoMonAsync` / `TheoKhachHangAsync` (projection EF → `DanhGiaMonDto`, `DanhGiaKhachHangDto`, `HoiThoaiDanhGiaDto`; `HoiThoai` vẫn là `IEnumerable` như cũ) |
| `DanhGiaController.GetDonHangDaDanhGia` / `KiemTraDonHang` | `DonHangDaDanhGiaAsync` / `KiemTraDonHangAsync` (→ `KiemTraDanhGiaDonHangKetQua`) |
| `DanhGiaController.GetOrderReviewDetail` | `ChiTietDonHangAsync` (DTO `OrderReviewDetailDto` có sẵn) |
| `DanhGiaController.CreateOrderReviewBatch` / `UpdateOrderReviewBatch` | `GuiDanhGiaAsync` (→ `GuiDanhGiaKetQua`) / `CapNhatDanhGiaAsync` (→ `CapNhatDanhGiaKetQua`) |
| `DanhGiaController.GomMonChamRieng`, `TinhDiemMon`, `LayMonTrongDonAsync` (private) | nguyên văn trong `DanhGiaService` |
| `AdminDanhGiaController.GetPhanTichMon` / `GetAllDanhGia` | `IAdminDanhGiaService.PhanTichMonAsync` (→ `PhanTichMonDto`, `NhanXetMonDto`) / `DanhSachAsync` (→ `DanhGiaQuanTriDto`, `ChiTietMonDanhGiaDto`, `HoiThoaiQuanTriDto`) |
| `AdminDanhGiaController.CreateReply` / `UpdateReply` / `DeleteReply` | `TraLoiAsync` / `SuaTraLoiAsync` (→ `TraLoiDanhGiaKetQua`) / `XoaTraLoiAsync` |
| `AdminDanhGiaController.CapNhatXuLy` | `CapNhatXuLyAsync(id, request?.DaXuLy)` — lớp lồng `CapNhatXuLyRequest` **giữ trong controller** (là kiểu request công khai, Swagger không đổi); service nhận `bool?` và kiểm tra theo đúng thứ tự cũ (404 trước, thiếu dữ liệu → 400 sau) |
| `AdminDanhGiaController.UpdateTrangThai` | `CapNhatHienThiAsync` (→ `HienThiDanhGiaKetQua`) |
| `AdminDanhGiaController.KiemTraNoiDungTraLoi`, `KiemTraNhanVienTraLoiAsync`, hằng số (private) | nguyên văn trong `AdminDanhGiaService` |

### 5.11 KhaoSat / SoThich — `IKhaoSatService`, `ISoThichService`, `IAdminKhaoSatService` (`Services/KhaoSat/`)

`SoThichService` và `AdminKhaoSatService` (trước là static class) chuyển thành `partial class ... : ISoThichService / IAdminKhaoSatService`:
- File cũ (`SoThichService.cs`, `AdminKhaoSatService.cs`) **giữ nguyên mọi thành viên `public static`** (hằng số, `LayBoSoThichAsync(IRestaurantService)`, `DongBoMonVaoCauYeuThichAsync(IRestaurantService, MonAn)`, `XoaPhieuSoThichAsync`, `ChuanHoaLoai`, `SapXep`, `KiemTraCauHoi`…), thân hàm nguyên văn; nơi gọi cũ (`AdminMonAnService`, `AdminKhachHangService`) không phải sửa.
  Thay đổi duy nhất trong file cũ: `AggregateQuestionResults` đổi 2 anonymous sang `KetQuaCauHoiKhaoSatDto`, `ThongKeTuyChonDto`, `TraLoiTuLuanDto` (kiểu trả về vẫn `List<object>`).
- Phần endpoint (instance, dùng trường `_service`) nằm ở file mới `SoThichService.HoSo.cs`, `AdminKhaoSatService.QuanTri.cs`.

| Hàm cũ | Hàm mới |
|---|---|
| `KhaoSatController.SubmitTraLoi` / `GetDanhSach` / `GetLichSu` / `GetById` | `IKhaoSatService.GuiTraLoiAsync` / `DanhSachAsync` / `LichSuAsync` / `ChiTietAsync` (→ `KhaoSatKhachDto`, `LichSuKhaoSatDto`, `KhaoSatKhachChiTietDto`; các `Select` lười giữ nguyên là `IEnumerable`) |
| `KhaoSatController.DuocThamGia`, `KiemTraCauTraLoi`, `DoDaiTuLuanToiDa` (private) | nguyên văn trong `KhaoSatService` |
| `KhaoSatController.GetSoThich` | `ISoThichService.HoSoAsync` → `object`: `SoThichChuaCoHoSoDto` (`{coHoSo:false}`) hoặc `SoThichHoSoDto` |
| `KhaoSatController.GetMonYeuThich` / `LuuSoThich` / `DatMonYeuThich` | `ISoThichService.MonYeuThichAsync` / `LuuAsync` / `DatMonYeuThichAsync` (transaction ghi đè phiếu giữ nguyên) |
| `AdminKhaoSatController.GetAll` / `GetById` / `Update` / `ChangeStatus` / `Delete` | `IAdminKhaoSatService.DanhSachAsync` / `ChiTietAsync` / `CapNhatAsync` / `DoiTrangThaiAsync` / `XoaAsync` |
| `AdminKhaoSatController.Create` | `IAdminKhaoSatService.TaoAsync` → `Created`; controller giữ `CreatedAtAction(nameof(GetById), ...)` |
| `AdminKhaoSatController.AddCauHoi` / `UpdateCauHoi` / `DeleteCauHoi` / `UpdateTuyChon` | `ThemCauHoiAsync` / `SuaCauHoiAsync` / `XoaCauHoiAsync` / `SuaTuyChonAsync` |
| `AdminKhaoSatController.GetBoSoThich` / `CreateBoSoThich` / `GetSoThichKhachHang` | `LayBoSoThichAsync` / `TaoBoSoThichAsync` / `SoThichKhachHangAsync` (đặt ở `AdminKhaoSatService` vì dùng chung `MaTiepTheoAsync`) |
| `AdminKhaoSatController.GetDoiTuong` / `GetNguoiDaTraLoi` / `SetDoiTuong` / `GetResults` | `DoiTuongAsync` / `NguoiDaTraLoiAsync` / `DatDoiTuongAsync` / `KetQuaAsync` |
| `AdminKhaoSatController.LyDoKhoaNoiDungAsync`, `KiemTraCauMonYeuThichAsync`, `SoTiepTheoAsync`, `MaTiepTheoAsync`, `ThongBaoDaDong`, `ThongBaoDaCoPhieu` (private) | nguyên văn trong `AdminKhaoSatService` |

Các hằng `public const` `Nhap/DangMo/DaDong/TracNghiem/TuLuan` trên `AdminKhaoSatController` được giữ (không phải endpoint, không ảnh hưởng Swagger).

### 5.12 ThongKe — `IThongKeService` / `ThongKeService` (`Services/ThongKe/`)

Sao chép nguyên file controller rồi thay cơ học (chữ ký hàm, `return Ok(x)` → `return x`, 3 anonymous → record); toàn bộ công thức, làm tròn (`Math.Round(..., 0/1/2)`), phân quý, phân bổ voucher giữ nguyên.

| Hàm cũ | Hàm mới |
|---|---|
| `ThongKeController.GetDoanhThuTheoThang` | `IThongKeService.DoanhThuTheoThangAsync(nam)` (→ `DoanhThuThangDto`) |
| `ThongKeController.GetMonBanChay` | `IThongKeService.MonBanChayAsync(top)` (→ `MonBanChayDto`; khóa `GroupBy` vẫn là anonymous để giữ so sánh theo giá trị) |
| `ThongKeController.GetDashboardMetrics` | `IThongKeService.DashboardMetricsAsync` (→ `DashboardMetricsDto`) |
| `ThongKeController.GetPhanTichKhachHang` / `GetBaoCaoDoanhThuTheoQuy` | `PhanTichKhachHangAsync` / `BaoCaoDoanhThuTheoQuyAsync(nam)` (DTO có sẵn) |
| `ThongKeController.NgayGhiNhan`, `TinhDoanhThuThucThuTheoDong` (private static) | nguyên văn trong `ThongKeService` |

### 5.13 Backup — `IBackupService` / `BackupService` (`Services/Backup/`)

| Hàm cũ | Hàm mới |
|---|---|
| `AdminBackupController` constructor (xác định + tạo thư mục sao lưu) | constructor `BackupService` (Scoped → vẫn chạy 1 lần mỗi request, khi controller được tạo) |
| `AdminBackupController.GetBackups` | `IBackupService.DanhSach` (đồng bộ như cũ) |
| `AdminBackupController.CreateBackup` | `IBackupService.TaoAsync` (→ `TaoSaoLuuKetQua`) |
| `AdminBackupController.RestoreBackup` | `IBackupService.PhucHoiAsync` |
| `AdminBackupController.DownloadBackup` | `IBackupService.TaiVe` → `TepSaoLuu`; controller vẫn trả `File(bytes, "application/octet-stream", fileName)` |
| `AdminBackupController.DeleteBackup` | `IBackupService.Xoa` |
| `GetConnectionString`, `GetDatabaseName`, `IsSafeBackupName`, `GetNoteForFile`, `FormatBytes`, `InvalidNameMessage` (private) | nguyên văn trong `BackupService` |

BusinessLogic thêm `Microsoft.Extensions.Configuration.Abstractions` 8.0.0 (đúng version đang resolve trong API) để `BackupService` đọc `IConfiguration` như controller cũ.

## 6. Chỗ giữ lại trong controller

Không có chỗ nào phải giữ nguyên nghiệp vụ trong controller vì “không tách được mà không đổi hành vi”.
Các phần sau **cố ý** để ở controller vì thuộc lớp trình bày (phụ thuộc MVC/HTTP/JWT), không phải nghiệp vụ:

| Chỗ | Lý do |
|---|---|
| `CreatedAtAction(...)` trong `AdminMonAn.PostMonAn`, `AdminNguyenLieu.PostNguyenLieu`, `AdminPhieuNhap.Create`, `AdminKhaoSat.Create` | Cần thông tin route của MVC để sinh header `Location`; service trả `KetQuaLoai.Created` + dữ liệu, controller dựng kết quả y như cũ |
| `File(bytes, "application/octet-stream", fileName)` trong `AdminBackup.DownloadBackup` | `FileContentResult` là kiểu MVC; service trả nội dung file |
| `JwtHelper.TaoToken(...)` trong `KhachHang.DangNhap`, `AdminAuth.Login` | JWT/khóa ký thuộc lớp API; truyền vào service dạng delegate, service gọi đúng vị trí cũ |
| `User.MaNguoiDung()`, `User.IsInRole(NhanVien)` trong `HoaDonController` | Claims của request; đọc ở controller rồi truyền giá trị vào service |
| `return entity;` (chuyển đổi ngầm `ActionResult<T>`) trong `LoaiMon`/`AdminLoaiMon.GetLoaiMons`, `AdminNguyenLieu.GetNguyenLieus/GetNguyenLieu` | Giữ đúng `ObjectResult` có `DeclaredType` như cũ |
| Lớp lồng `AdminDanhGiaController.CapNhatXuLyRequest` | Kiểu request công khai (có trong Swagger); service nhận `bool?` |
| Hằng `public const` trên `AdminKhaoSatController` | Giữ bề mặt public của controller như cũ (không phải endpoint) |

## 7. Bug/điểm đáng ngờ phát hiện nhưng CỐ Ý KHÔNG sửa

| # | Vị trí | Mô tả | Bằng chứng |
|---|---|---|---|
| 1 | `AdminNhanVienController.CreateNhanVien` | `MaVaiTro` không tồn tại → `DbUpdateException` (vi phạm FK) lọt ra thành HTTP 500, ở môi trường Development trả cả stack trace. | Snapshot `NhanVien_VaiTro_Auth` bước “nv them vai tro sai” |
| 2 | `AdminVaiTroController.CreateVaiTro` | Mã quyền không có trong bảng `QUYEN` → HTTP 500 (FK), không kiểm tra trước. | Snapshot `NhanVien_VaiTro_Auth` bước “vt them quyen sai” |
| 3 | `KhachHangController`, `DanhGiaController`, `KhaoSatController` | Không có `[Authorize]`; mã khách hàng lấy từ route/query/body (`ThongTin/{id}`, `DoiMatKhau/{id}`, `OrderReviewBatchRequest.MaKhachHang`, `SurveyAnswerRequest.MaKhachHang`, `SoThichLuuRequest.MaKhachHang`…) → ai cũng có thể đọc/sửa dữ liệu của khách khác. | Snapshot `KhachHang` bước “thong tin an danh” trả 200 |
| 4 | `AdminBackupController` (constructor) | Tạo thư mục backup (Directory.CreateDirectory) ngay trong constructor, tức chạy lại ở mỗi request tới controller này (nay nằm trong constructor của `BackupService`, cùng thời điểm). | Đọc code |
| 5 | `DanhGiaController`/`AdminDanhGiaController` | Danh sách `chiTietMon` không có `OrderBy`, thứ tự phụ thuộc khóa chính Guid nên thay đổi giữa các lần tạo. | Snapshot `DanhGia` không ổn định nếu không sắp lại |
| 6 | `AdminKhuyenMaiController.UpdateVoucher` | Mã voucher không tồn tại vẫn chạy kiểm tra dữ liệu trước, trả 400 thay vì 404. | Snapshot `AdminKhuyenMai` bước “voucher sua khong ton tai” |
| 7 | `AdminDanhGiaController.CreateReply/UpdateReply` | Người trả lời lấy từ `ReplyRequest.NguoiGuiId` (body) chứ không từ token: nhân viên A có thể trả lời dưới tên nhân viên B (miễn B là VT01/VT05). | Đọc code |
| 8 | `AdminHoaDon.UpdateTrangThaiHoaDon`, `AdminKho.KiemKe`, `AdminPhieuNhap.Create`, `AdminKhaoSat.Create`, `CreateBoSoThich` | Mã nhân viên thực hiện lấy từ body/query thay vì token → sổ kho, lịch sử trạng thái có thể ghi sai người. | Đọc code |
| 9 | `KhachHangController.DangNhap` | Tài khoản không tồn tại trả 404 “Tài khoản không tồn tại.”, sai mật khẩu trả 401 → dò được email/số điện thoại nào đã đăng ký. | Snapshot `KhachHang` |
| 10 | `AdminNhanVienController` | Mật khẩu nhân viên băm MD5 không salt (khách hàng dùng BCrypt). | Đọc code |
| 11 | `KhuyenMaiController.KiemTraVoucher` | JSON nhánh voucher theo món thiếu khóa `giaTriDonToiThieu` (2 nhánh kia có) — hợp đồng không thống nhất; đã giữ nguyên. | Snapshot `KhuyenMai_Public` |
| 12 | `HoaDonController.KiemTraVoucherCoBanAsync` / `ApplyVoucherAsync` | Hai hàm lặp lại cùng một chuỗi kiểm tra voucher (dễ lệch nhau khi sửa sau này). | Đọc code |
| 13 | `MonAnController.GetMonAn` | Không tìm thấy trả `NotFound()` không thông báo (ProblemDetails), khác các endpoint khác trả chuỗi tiếng Việt. | Snapshot `MonAn` |
| 14 | `AdminNhaCungCapController.Create/Update`, `AdminLoaiMonController.Post/Put` | Bind thẳng entity từ body (over-posting: client gửi được mọi cột, kể cả mã/trạng thái). | Đọc code |

## 8. Kết quả sau refactor

### 8.1 Kiến trúc

```
RestaurantCRM.API                 (Presentation)
├── Controllers/                  23 controller mỏng: nhận request, đọc User/route/body, gọi 1 service, ánh xạ KetQua → IActionResult
├── Helpers/JwtHelper.cs          JWT, VaiTroToken, ChiNhanVienConvention (giữ nguyên)
├── Helpers/KetQuaExtensions.cs   KetQua<T> → Ok / StatusCode(201) / NoContent / BadRequest / NotFound / Conflict / Unauthorized / Forbid / 500
└── Program.cs                    AddScoped<IRestaurantService>, AddDataAccess, AddBusinessLogic, EnsureSchemaPatches (vị trí cũ)

RestaurantCRM.BusinessLogic       (Business Logic)
├── Common/KetQua.cs              KetQuaLoai, KetQua<T>, KetQuaLoi — kết quả trung lập HTTP
├── DTOs/                         DTO request/response (chuyển từ API) + DTOs/Responses/* (record thay anonymous)
├── Helpers/                      DbErrorHelper, KhachHangMoiHelper, KhachHangValidator, PasswordVerifier
├── Services/<Module>/            23 service nghiệp vụ + interface (xem 8.2), CodeGenerator, IRestaurantService
├── Models/, Abstractions/        Entity, IRepository (không đổi)
└── DependencyInjection.cs        AddBusinessLogic(): AddScoped cho từng service

RestaurantCRM.DataAccess          (Data Access)
├── Data/RestaurantCrmContext.cs  (không đổi)
├── Repositories/EfRepository.cs  (không đổi)
├── DependencyInjection.cs        AddDataAccess (không đổi)
└── SchemaPatches.cs              EnsureSchemaPatches: khối SQL bổ sung DANH_GIA.daXuLy (chuyển nguyên văn từ Program.cs)

RestaurantCRM.App / RestaurantCRM.Web / Database   — không thay đổi
RestaurantCRM.API.Tests           xUnit + WebApplicationFactory, snapshot response + dữ liệu + SQL
```

### 8.2 Danh sách service (`AddBusinessLogic`, tất cả Scoped)

| Module | Service (interface) | Controller phục vụ |
|---|---|---|
| LoaiMon | `ILoaiMonService` | LoaiMon, AdminLoaiMon |
| MonAn | `IMonAnService`, `IAdminMonAnService` | MonAn, AdminMonAn |
| NhaCungCap | `INhaCungCapService` | AdminNhaCungCap |
| NguyenLieu | `INguyenLieuService` | AdminNguyenLieu |
| Kho | `IKhoService` (sổ kho + màn hình kho), `IPhieuNhapService` | AdminKho, AdminPhieuNhap (sổ kho dùng chung cho HoaDon, AdminHoaDon) |
| KhachHang | `IKhachHangService`, `IAdminKhachHangService` | KhachHang, AdminKhachHang |
| NhanVien | `INhanVienService`, `IVaiTroService`, `IAuthService` | AdminNhanVien, AdminVaiTro, AdminAuth |
| KhuyenMai | `IKhuyenMaiService`, `IAdminKhuyenMaiService` | KhuyenMai, AdminKhuyenMai |
| HoaDon | `IHoaDonService`, `IAdminHoaDonService` | HoaDon, AdminHoaDon |
| DanhGia | `IDanhGiaService`, `IAdminDanhGiaService` | DanhGia, AdminDanhGia |
| KhaoSat | `IKhaoSatService`, `ISoThichService`, `IAdminKhaoSatService` | KhaoSat, AdminKhaoSat |
| ThongKe | `IThongKeService` | ThongKe |
| Backup | `IBackupService` | AdminBackup |

Biến static dùng chung toàn ứng dụng giữ nguyên static: `KhoService._demMa` (+ `Interlocked`), `CodeGenerator._hoaDonCodeLock/_lastHoaDonPrefix/_lastHoaDonSeq`.

### 8.3 Kết quả kiểm chứng

> **Ghi chú:** Project `RestaurantCRM.API.Tests` và `docs/swagger_*.json` đã được gỡ sau khi hoàn tất kiểm chứng; có thể khôi phục từ lịch sử git (commit trước commit gỡ bỏ).

| Hạng mục | Kết quả |
|---|---|
| Build | `dotnet build` DataAccess / BusinessLogic / API / Web / API.Tests: 0 lỗi. App (.NET 4.7.2) build bằng MSBuild VS2022: 0 lỗi (2 warning CS1998 có sẵn, không đổi). |
| Warning | API (trước): 26 warning nullable. Sau: 21 (toàn bộ nằm trong code nghiệp vụ đã chuyển sang BusinessLogic, cùng loại); giảm 5 (CS8620 ×4, CS8619 ×1) vì các anonymous lệch nullability nay dùng chung record. Không có warning mới. |
| Swagger | `docs/swagger_after.json` **trùng từng byte** với `docs/swagger_before.json` (93 path, 126 operation, 79 schema). Không có khác biệt. |
| Snapshot test | 22/22 test khớp 100% với snapshot ghi trên code cũ `411b3ae`: status code, content-type, body JSON, chênh lệch dữ liệu toàn bộ bảng (gồm `NGUYEN_LIEU.soLuongTon`, `LICH_SU_KHO`, `HOA_DON`, `THANH_TOAN`, `CHI_TIET_HOA_DON`…) và nguyên văn 878 câu SQL EF sinh ra. Chạy kiểm tra sau mỗi module (13 lần) đều xanh. |
| Phạm vi thay đổi | `git diff --stat 411b3ae -- RestaurantCRM.App RestaurantCRM.Web Database` rỗng. Không đổi migration/entity/appsettings/launchSettings/target framework/version package hiện có. |
| Controller | Không còn `Query<`, `using Microsoft.EntityFrameworkCore`, `IRestaurantService` hay LINQ trong `RestaurantCRM.API/Controllers`. |

Các luồng được chụp: KiemTraGioHang (giỏ rỗng, mã sai, SL 0/1000, ngừng bán, hết NL, dùng chung NL), TinhTienGioHang (có/không voucher, KM theo món/loại, hết suất, voucher sai/hết hạn/chưa đạt tối thiểu, mã tầng 1), tạo đơn nhân viên & khách, thiếu nguyên liệu, voucher sai/hết hạn/hết lượt, lệch `TongThanhToanDuKien` (409), không token (401), khách bị khóa; hủy đơn của khách; cập nhật trạng thái đi tới/đi lùi/hủy có & không hoàn kho; nhập kho, kiểm kê; CRUD khuyến mãi & voucher; gửi/sửa đánh giá, trả lời/ẩn/xử lý; trả lời khảo sát, hồ sơ sở thích; thống kê theo tháng/quý/dashboard; danh mục món, loại món, nhà cung cấp, nguyên liệu, khách hàng, nhân viên, vai trò; backup (chỉ các nhánh không ghi file).

## 9. Sắp xếp lại cấu trúc thư mục (sau refactor)

Chỉ di chuyển/đổi tên file, namespace, `using`, `<Compile Include>`, đường dẫn view. Không đổi logic, API, SQL, giao diện. Sơ đồ 8.1 ở trên là trạng thái ngay sau refactor; vị trí mới như sau.

| Bước | Thay đổi |
|---|---|
| 0 – .gitignore | Mẫu `Backup*/` (dành cho thư mục backup của Visual Studio) đã chặn luôn `BusinessLogic/Services/Backup/` nên `BackupService.cs` chưa từng được commit (clone về build lỗi). Đã đổi thành `/Backup*/` (chỉ ở gốc repo), thêm `Database/Backups/`, và commit file (`8330b02`, `98217c9`). Rà lại: không còn file mã nguồn nào bị bỏ qua; clone sạch build 0 lỗi. |
| 1 – BusinessLogic | `Services/IRestaurantService.cs` → `Abstractions/IRestaurantService.cs` (namespace `RestaurantCRM.BusinessLogic.Abstractions`). `Services/CodeGenerator.cs` → `Helpers/CodeGenerator.cs` (namespace `RestaurantCRM.BusinessLogic.Helpers`). Thêm `using` tương ứng; các lời gọi viết đầy đủ `RestaurantCRM.BusinessLogic.Services.CodeGenerator.X` đổi thành `...Helpers.CodeGenerator.X`. Service nghiệp vụ giữ namespace `RestaurantCRM.BusinessLogic.Services` (mục 4). |
| 2 – App | `DTOs/{KhachHang,KhaoSat,PhanHoi}` → `Models/{KhachHang,KhaoSat,PhanHoi}` (namespace `RestaurantCRM.AdminApp.Models.<Thư mục>`); `DTOs/PhanHoi/PhanHoi.cs` → `Models/PhanHoi/PhanHoiDto.cs`. Tên file theo class chính: `Services/PhanHoi.cs` → `PhanHoiService.cs`, `Helpers/TokenHelper.cs` → `UserSession.cs`, `Controls/UcCurrentMembersTable.cs` → `UcTopList.cs`, `UcGrowthChart.cs` → `UcLineChart.cs`, `UcRightPanel.cs` → `UcActivityFeed.cs`, `Pagekit.cs` → `PageKit.cs`, và các dialog `KhachHangDialog`, `KhachHangChiTietDialog`, `CauHoiKhaoSatDialog`, `KhaoSatDialog`, `KhaoSatXemTruocDialog`, `TuyChonCauHoiDialog` (trước viết thường lẫn lộn). Giữ tên các file gom nhiều class không có class trùng tên: `BaoCaoUi.cs`, `DetailKit.cs`, `Dialogkit.cs`, `Skins/ContainerSkins.cs`, `Models/KhuyenMaiDto.cs`, `Models/NhanVienVaiTroModels.cs`, `Models/SoKhoDto.cs`. |
| 3 – Web | `Shared/_Layout`, `_Header`, `_Footer`, `_ValidationScriptsPartial` → `Views/Shared/`; `Shared/_ViewImports.cshtml` giống hệt `Views/_ViewImports.cshtml` nên bỏ. Đường dẫn `"/Shared/X.cshtml"` → `"~/Views/Shared/X.cshtml"` (19 `Layout`, 5 `<partial>`). `DTOs/KhaoSatDto.cs` → `Models/KhaoSatDto.cs` (namespace `RestaurantCRM.Web.Models`). |

Kiểm chứng:
- Build DataAccess / BusinessLogic / API / Web: 0 lỗi, warning giữ nguyên (21 / 21 / 21 / 0).
- App build bằng MSBuild: 0 lỗi, 2 × CS1998 như cũ.
- HTML của 7 trang Web (`/`, `/Menu`, `/Menu/ChiTiet/MA002`, `/GioHang`, `/TaiKhoan/DangNhap`, và `/DonHang`, `/PhanHoi` khi đã đăng nhập khách mẫu) giống hệt trước/sau, chỉ khác giá trị `__RequestVerificationToken`.

## 10. Tách truy cập dữ liệu khỏi BusinessLogic (repository theo nghiệp vụ, Unit of Work)

Trước đây `IRepository` trả `IQueryable<T>` nên toàn bộ truy vấn EF (`Include`, `ToListAsync`, `ExecuteUpdateAsync`…) nằm trong BusinessLogic; `IRestaurantService` chỉ chuyển tiếp 1-1. Nay:

- **BusinessLogic** không còn tham chiếu EF Core / SqlClient / Configuration (csproj chỉ còn BCrypt + DI/Logging Abstractions). Không còn `IQueryable`, `Expression<>`, `Query<T>()`.
- **Abstractions/**: `IUnitOfWork` (`LuuAsync`, `BatDauGiaoDichAsync`, `LaLoiLuuDuLieu`), `IAppTransaction`, `ISaoLuuCsdl`, `Repositories/`: `IMaChungTuRepository`, `ILoaiMonRepository`, `INhaCungCapRepository`, `INguyenLieuRepository`, `INhanVienRepository`, `IVaiTroRepository`, `IKhachHangRepository`, `IKhaoSatRepository`, `IMonAnRepository`, `IDanhGiaRepository`, `IKhoRepository`, `IPhieuNhapRepository`, `IKhuyenMaiRepository`, `IHoaDonRepository`, `IThongKeRepository`. Phương thức đặt tên theo nghiệp vụ, trả entity / List / DTO đã đọc xong.
- **DataAccess**: `EfUnitOfWork`, `Repositories/<Module>Repository`, `SqlServerSaoLuuCsdl` (SqlConnection, BACKUP/RESTORE, file .bak/.txt), `Helpers/DbErrorHelper`, `KhaoSatQueryExtensions`. Đăng ký trong `AddDataAccess`. Các repository dùng chung DbContext Scoped nên vẫn chung giao dịch.
- **Khóa dòng** chuyển xuống DAL: `IKhoRepository.KhoaVaDocTonAsync` / `CapNhatTonAsync`, `IHoaDonRepository.KhoaVaDocTrangThaiAsync`, `IKhuyenMaiRepository.KhoaQuyKmSpAsync` / `KhoaQuyKmLoaiAsync` / `KhoaVoucherDonAsync`. Thứ tự mã tăng dần, kiểm tra đủ tồn, tồn không âm, giá vốn bình quân vẫn ở BLL.
- **Lỗi CSDL**: `LuuAsync` dịch vi phạm khóa chính/UNIQUE → `TrungKhoaException`, xung đột cập nhật → `XungDotCapNhatException` (cùng lớp gốc `LoiLuuDuLieuException`, InnerException là lỗi gốc). Lỗi CSDL khác giữ nguyên kiểu như trước. Chỗ trước viết `throw;` sau khi bắt lỗi nay gọi `NemLaiLoiGoc()` để ném lại đúng lỗi gốc.
- Xóa `IRestaurantService`, `RestaurantService`, `IRepository`, `EfRepository` và dòng đăng ký trong `API/Program.cs`. `CodeGenerator` nhận `IMaChungTuRepository`, thuật toán và bộ đếm static giữ nguyên.
- `Microsoft.Data.SqlClient` 5.1.9 (bản vá GHSA-98g6-xh36-x2p7) chuyển sang DataAccess.csproj để vẫn ghi đè bản 5.1.1 kéo theo từ EF Core.

Quy ước khi chuyển truy vấn (để câu SQL không đổi):
- Biểu thức LINQ chép nguyên văn (thứ tự `Include/Where/OrderBy/Select`, chỗ có/không `AsNoTracking`), mỗi lần gọi CSDL cũ là đúng 1 lần gọi trong DAL, cùng thứ tự.
- EF đặt tên tham số SQL theo biến lambda bắt được (`@__id_0`, `@__request_MaMon_0`, `@__Format_0`, `@__8__locals1_tonGhi`…), nên tham số phương thức repository giữ đúng tên biến cũ; chỗ lambda đọc `request.X` thì truyền nguyên `request`.
- Projection anonymous type: hoặc đổi sang record cùng tên/thứ tự thuộc tính (`DTOs/DuLieu/`), hoặc giữ anonymous trong DAL rồi đổi sang record/tuple sau khi đọc.

Chỗ lệch nhẹ so với thiết kế ban đầu:
- `IThongKeRepository` trả `List<HoaDon>` / `List<MonAn>` cho các báo cáo cần tính trong bộ nhớ (giá vốn, quý, phân bổ voucher là nghiệp vụ, giữ ở BLL); các truy vấn chiếu thẳng thì trả record.
- `IUnitOfWork` có thêm `LaLoiLuuDuLieu(Exception)` vì `NguyenLieuService` bắt mọi lỗi lưu (không chỉ trùng khóa) mà BLL không còn biết kiểu `DbUpdateException`.
- Lỗi trùng khóa / xung đột cập nhật không ai bắt (trả 500) nay mang kiểu `TrungKhoaException` / `XungDotCapNhatException` trên trang lỗi Development; status code và Production không đổi.

Kiểm chứng: bộ kịch bản API (24 luồng, gồm đọc mọi endpoint GET và sao lưu/tải/phục hồi/xóa trên CSDL thử) ghi trên bản trước refactor rồi chạy lại trên bản mới: 24/24 khớp hoàn toàn status, JSON, thay đổi dữ liệu mọi bảng và nguyên văn 1043 câu SQL. Build 0 lỗi, tổng số warning không đổi (21, cùng các cảnh báo nullable, nay nằm một phần ở DataAccess). API chạy với CSDL thật, gọi GET mọi controller đều 200, không lỗi DI.
