TRƯỜNG ĐẠI HỌC SÀI GÒN - KHOA CÔNG NGHỆ THÔNG TIN
Học phần: Công nghệ phần mềm
Giáo viên hướng dẫn: Phùng Thái Thiên Trang

Lớp: DCT123C1

Nhóm: 8
Đề tài: Hệ thống quản lý bán Lẩu

THÀNH VIÊN NHÓM
STT  MSSV         Họ tên                     Tỷ lệ tham gia	SĐT			Email
1    3123411014   Nguyễn Hoàng Vân Anh       100%		0909249083		vananhlinh9303@gmail.com
2    3123411196   Hoàng Kim Ngân             100%		0867836131		hoangkimngan2005@gmail.com
3    3123411336   Lê Đỗ Tâm Uyên             100%		0765946821		tamuyen2k5@gmail.com
4    3123411215   Trịnh Tâm Như              100%		0937826706		tnhuu154@gmail.com

KIẾN TRÚC
Solution gồm 6 project, tổ chức theo 3 lớp + thư viện dùng chung:
  - Presentation : RestaurantCRM.App (WinForms .NET 4.7.2 – phần mềm quản lý cho nhân viên)
                   RestaurantCRM.Web (ASP.NET Core MVC .NET 8 – trang đặt món cho khách hàng)
                   Controllers của RestaurantCRM.API (ASP.NET Core Web API .NET 8)
  - Business     : RestaurantCRM.BusinessLogic (.NET 8 – nghiệp vụ, DTO, entity, kết quả KetQua<T>)
  - Data         : RestaurantCRM.DataAccess (.NET 8 – EF Core, DbContext, repository theo nghiệp vụ, Unit of Work, sao lưu CSDL)
  - Shared       : RestaurantCRM.Shared (.NET Standard 2.0 – quy tắc tìm kiếm, hằng số trạng thái/quyền và helper thuần dùng chung)
  BusinessLogic chỉ chứa quy tắc nghiệp vụ, không tham chiếu EF Core / SqlClient: mọi truy vấn, khóa dòng, giao dịch,
  SQL thô và thao tác file sao lưu nằm trong DataAccess, gọi qua interface khai báo ở BusinessLogic/Abstractions.
  Repository chỉ truy vấn, không tự quyết quy tắc: trạng thái nào được tính (đơn tính doanh thu, đơn hủy trả suất
  khuyến mãi, trạng thái chương trình khuyến mãi...) khai báo ở RestaurantCRM.Shared (TrangThaiHoaDon, TrangThaiMon)
  và BusinessLogic/Common (TrangThaiKhuyenMai), do service truyền xuống.
  App và Web: Forms / Controllers không gọi HTTP trực tiếp; mọi lời gọi API đi qua lớp Services/ của từng project.

Chiều tham chiếu:
  RestaurantCRM.API         -> BusinessLogic, DataAccess (DataAccess chỉ dùng trong Program.cs: AddDataAccess, EnsureSchemaPatches)
  RestaurantCRM.DataAccess  -> BusinessLogic (cài đặt IUnitOfWork, I<Module>Repository, ISaoLuuCsdl khai báo trong BusinessLogic/Abstractions)
  RestaurantCRM.BusinessLogic -> RestaurantCRM.Shared
  RestaurantCRM.App, RestaurantCRM.Web -> RestaurantCRM.Shared; giao tiếp dữ liệu qua HTTP API (http://localhost:5275)
  RestaurantCRM.Shared: không tham chiếu project nào

Thư mục chính:
  RestaurantCRM.Shared/         TimKiemTiengViet, DonViTinhHelper, MaQuyen, TrangThaiHoaDon, TrangThaiMon, LocDuLieu
  RestaurantCRM.API/            Controllers/ (controller mỏng, gọi service), Helpers/ (JWT, ánh xạ KetQua -> HTTP), Program.cs
  RestaurantCRM.BusinessLogic/  Abstractions/ (IUnitOfWork, IAppTransaction, ISaoLuuCsdl, Repositories/I<Module>Repository)
                                Common/ (KetQua<T>, lỗi lưu dữ liệu), DTOs/ (+ Responses/, DuLieu/), Helpers/ (CodeGenerator, PasswordVerifier...)
                                Models/ (entity), Services/<Module>/ (service nghiệp vụ), DependencyInjection.cs
  RestaurantCRM.DataAccess/     Data/ (RestaurantCrmContext), Repositories/ (<Module>Repository), Helpers/ (DbErrorHelper),
                                EfUnitOfWork.cs, SqlServerSaoLuuCsdl.cs, SchemaPatches.cs, DependencyInjection.cs
  RestaurantCRM.App/            Forms/<Module>/, Controls/, Services/ (gọi API), Models/ (DTO), Helpers/, Config/ApiConfig.cs
  RestaurantCRM.Web/            Controllers/, Services/ (gọi API), Models/ (ViewModel, DTO), Helpers/,
                                Views/<Controller>/, Views/Shared/ (_Layout, _Header, _Footer, partial), wwwroot/
  Database/                     RestaurantCRM.sql (tạo CSDL), SampleData.sql (dữ liệu mẫu), script sao lưu

Cách chạy (theo thứ tự):
  1. Tạo CSDL trên SQL Server (.\SQLEXPRESS): chạy Database/RestaurantCRM.sql, sau đó Database/SampleData.sql.
     Chuỗi kết nối ở RestaurantCRM.API/appsettings.json (ConnectionStrings:DefaultConnection).
  2. Cấu hình khóa ký JWT (không lưu trong appsettings.json):
     - Môi trường Development (máy cá nhân): chạy 1 lần trong thư mục gốc solution:
       dotnet user-secrets set "Jwt:Key" "<chuoi-bi-mat-ngau-nhien-toi-thieu-32-ky-tu>" --project RestaurantCRM.API
     - Môi trường Production: đặt biến môi trường Jwt__Key (tối thiểu 32 ký tự).
  3. Chạy RestaurantCRM.API (profile "http", cổng 5275).
  4. Chạy RestaurantCRM.Web (profile "http", cổng 5134) và/hoặc RestaurantCRM.App.
     Địa chỉ API: Web lấy ở appsettings.json (Api:BaseUrl), App lấy ở Config/ApiConfig.cs
     (có thể đổi bằng biến môi trường RESTAURANTCRM_API_URL).
  Tài khoản mẫu (nhân viên và khách hàng) trong SampleData.sql dùng mật khẩu 123456.
