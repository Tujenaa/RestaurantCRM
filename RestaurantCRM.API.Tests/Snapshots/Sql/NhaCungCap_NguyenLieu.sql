SELECT [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
ORDER BY [n].[maNhaCungCap] DESC
;;
SELECT [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[trangThai] IN (N'', N'Active') OR [n].[trangThai] IS NULL
ORDER BY [n].[maNhaCungCap] DESC
;;
SELECT [n].[maNhaCungCap]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] LIKE 'NCC%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHA_CUNG_CAP] AS [n]
        WHERE [n].[maNhaCungCap] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [NHA_CUNG_CAP] ([maNhaCungCap], [diaChi], [email], [soDienThoai], [tenNhaCungCap], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHA_CUNG_CAP] SET [diaChi] = @p0, [soDienThoai] = @p1, [tenNhaCungCap] = @p2
OUTPUT 1
WHERE [maNhaCungCap] = @p3;

;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHA_CUNG_CAP] SET [diaChi] = @p0, [email] = @p1, [soDienThoai] = @p2, [tenNhaCungCap] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maNhaCungCap] = @p5;

;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_NHAP_HANG] AS [p]
        WHERE [p].[maNhaCungCap] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHA_CUNG_CAP] SET [diaChi] = @p0, [email] = @p1, [soDienThoai] = @p2, [tenNhaCungCap] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maNhaCungCap] = @p5;

;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_NHAP_HANG] AS [p]
        WHERE [p].[maNhaCungCap] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
DELETE FROM [NHA_CUNG_CAP]
OUTPUT 1
WHERE [maNhaCungCap] = @p0;

;;
SELECT TOP(1) [n].[maNhaCungCap], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__p_0
;;
SELECT [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
ORDER BY [n].[tenNguyenLieu]
;;
SELECT [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[trangThai] = @__trangThai_0
ORDER BY [n].[tenNguyenLieu]
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__id_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__id_0
;;
SELECT [n].[maNguyenLieu]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] LIKE 'NL%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NGUYEN_LIEU] AS [n]
        WHERE [n].[maNguyenLieu] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NGUYEN_LIEU] AS [n]
        WHERE [n].[maNguyenLieu] = @__maNl_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [NGUYEN_LIEU] ([maNguyenLieu], [donViTinh], [giaNhapGanNhat], [giaVonBinhQuan], [soLuongTon], [tenNguyenLieu], [tonToiThieu], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NGUYEN_LIEU] AS [n]
        WHERE [n].[maNguyenLieu] = @__maNl_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NGUYEN_LIEU] SET [tenNguyenLieu] = @p0, [tonToiThieu] = @p1
OUTPUT 1
WHERE [maNguyenLieu] = @p2;

;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NGUYEN_LIEU] SET [tenNguyenLieu] = @p0
OUTPUT 1
WHERE [maNguyenLieu] = @p1;

;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__p_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__p_0
;;
SELECT [t].[maNguyenLieu], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [c].[maChiTiet], [c].[donGiaNhap], [c].[maNguyenLieu], [c].[maPhieuNhap], [c].[soLuong], [c].[thanhTien]
FROM (
    SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [NGUYEN_LIEU] AS [n]
    WHERE [n].[maNguyenLieu] = @__id_0
) AS [t]
LEFT JOIN [DINH_LUONG] AS [d] ON [t].[maNguyenLieu] = [d].[maNguyenLieu]
LEFT JOIN [CHI_TIET_PHIEU_NHAP] AS [c] ON [t].[maNguyenLieu] = [c].[maNguyenLieu]
ORDER BY [t].[maNguyenLieu], [d].[maDinhLuong]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [LICH_SU_KHO] AS [l]
        WHERE [l].[maNguyenLieu] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NGUYEN_LIEU] SET [trangThai] = @p0
OUTPUT 1
WHERE [maNguyenLieu] = @p1;

;;
SELECT [t].[maNguyenLieu], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [c].[maChiTiet], [c].[donGiaNhap], [c].[maNguyenLieu], [c].[maPhieuNhap], [c].[soLuong], [c].[thanhTien]
FROM (
    SELECT TOP(1) [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [NGUYEN_LIEU] AS [n]
    WHERE [n].[maNguyenLieu] = @__id_0
) AS [t]
LEFT JOIN [DINH_LUONG] AS [d] ON [t].[maNguyenLieu] = [d].[maNguyenLieu]
LEFT JOIN [CHI_TIET_PHIEU_NHAP] AS [c] ON [t].[maNguyenLieu] = [c].[maNguyenLieu]
ORDER BY [t].[maNguyenLieu], [d].[maDinhLuong]
