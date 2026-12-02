SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[email] = @__email_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__sdt_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [k].[maKhachHang]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] LIKE 'KH%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[maKhachHang] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [KHACH_HANG] ([maKhachHang], [diaChi], [email], [gioiTinh], [hoTen], [matKhau], [ngaySinh], [soDienThoai], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__sdt_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[email] = @__request_EmailOrPhone_0 OR [k].[soDienThoai] = @__request_EmailOrPhone_0_1
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[email] = @__request_EmailOrPhone_0 OR [k].[soDienThoai] = @__request_EmailOrPhone_0_1
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[email] = @__request_EmailOrPhone_0 OR [k].[soDienThoai] = @__request_EmailOrPhone_0_1
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[email] = @__request_EmailOrPhone_0 OR [k].[soDienThoai] = @__request_EmailOrPhone_0_1
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__id_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__id_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__id_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[email] = @__email_0 AND [k].[maKhachHang] <> @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__soDienThoai_0 AND [k].[maKhachHang] <> @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [diaChi] = @p0, [hoTen] = @p1, [ngaySinh] = @p2
OUTPUT 1
WHERE [maKhachHang] = @p3;

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__soDienThoai_0 AND [k].[maKhachHang] <> @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [diaChi] = @p0
OUTPUT 1
WHERE [maKhachHang] = @p1;

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [matKhau] = @p0
OUTPUT 1
WHERE [maKhachHang] = @p1;

;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[email] = @__request_EmailOrPhone_0 OR [k].[soDienThoai] = @__request_EmailOrPhone_0_1
