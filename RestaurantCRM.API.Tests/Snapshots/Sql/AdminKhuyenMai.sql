SELECT [c].[maChuongTrinh] AS [MaChuongTrinh], [c].[tenChuongTrinh] AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], CASE
    WHEN [c].[ngayKetThuc] IS NOT NULL AND @__today_0 > [c].[ngayKetThuc] THEN N'Đã kết thúc'
    WHEN [c].[ngayBatDau] IS NOT NULL AND @__today_0 < [c].[ngayBatDau] THEN N'Chưa diễn ra'
    ELSE N'Đang áp dụng'
END AS [TrangThai], (
    SELECT COUNT(*)
    FROM [KM_THEO_DON_HANG] AS [k]
    WHERE [c].[maChuongTrinh] = [k].[maChuongTrinh]) + (
    SELECT COUNT(*)
    FROM [KM_THEO_LOAI] AS [k0]
    WHERE [c].[maChuongTrinh] = [k0].[maChuongTrinh] AND [k0].[maVoucher] IS NOT NULL AND [k0].[maVoucher] NOT LIKE '') + (
    SELECT COUNT(*)
    FROM [KM_THEO_SP] AS [k1]
    WHERE [c].[maChuongTrinh] = [k1].[maChuongTrinh] AND [k1].[maVoucher] IS NOT NULL AND [k1].[maVoucher] NOT LIKE '') AS [SoLuongVoucher]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
ORDER BY [c].[ngayBatDau] DESC
;;
SELECT [k].[maKMDonHang] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKMDonHang] = [h].[maKMDonHang] AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
ORDER BY [k].[maKMDonHang] DESC
;;
SELECT [k].[maKMLoai] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], [k].[maLoaiMon] AS [MaLoaiMon], [l].[tenLoaiMon] AS [TenLoaiMon]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
ORDER BY [k].[maKMLoai] DESC
;;
SELECT [k].[maKMSP] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMSP] = [c0].[maKMSP] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giamToiDa] AS [GiamToiDa], [k].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] NOT LIKE ''
ORDER BY [k].[maKMSP] DESC
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[trangThai] NOT IN (N'Discontinued', N'Inactive') OR [m].[trangThai] IS NULL
ORDER BY [m].[tenMon], [m].[maMon], [t].[maDinhLuong]
;;
SELECT [l].[maLoaiMon] AS [MaLoaiMon], [l].[tenLoaiMon] AS [TenLoaiMon]
FROM [LOAI_MON] AS [l]
ORDER BY [l].[maLoaiMon]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [CHUONG_TRINH_KHUYEN_MAI] ([maChuongTrinh], [ngayBatDau], [ngayKetThuc], [tenChuongTrinh])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [CHUONG_TRINH_KHUYEN_MAI] SET [ngayKetThuc] = @p0, [tenChuongTrinh] = @p1
OUTPUT 1
WHERE [maChuongTrinh] = @p2;

;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [KM_THEO_DON_HANG] ([maKMDonHang], [giaTriDonToiThieu], [giamToiDa], [maChuongTrinh], [maVoucher], [phanTramGiam], [soLuongToiThieu], [tienGiam])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7);

;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [KM_THEO_LOAI] ([maKMLoai], [giaTriDonToiThieu], [giamToiDa], [maChuongTrinh], [maLoaiMon], [maVoucher], [phanTramGiam], [soLuongToiThieu], [tienGiam])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8);

;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t0].[maDinhLuong], [t0].[maMon], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__req_MaMon_0
) AS [t]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [t0].[maDinhLuong]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [KM_THEO_SP] ([maKMSP], [giamToiDa], [maChuongTrinh], [maMon], [maVoucher], [phanTramGiam], [soLuongToiThieu], [tienGiam])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7);

;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maVoucherUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t0].[maDinhLuong], [t0].[maMon], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__req_MaMon_0
) AS [t]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [t0].[maDinhLuong]
;;
SELECT [k].[maKMDonHang] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKMDonHang] = [h].[maKMDonHang] AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
ORDER BY [k].[maKMDonHang] DESC
;;
SELECT [k].[maKMLoai] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], [k].[maLoaiMon] AS [MaLoaiMon], [l].[tenLoaiMon] AS [TenLoaiMon]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
ORDER BY [k].[maKMLoai] DESC
;;
SELECT [k].[maKMSP] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMSP] = [c0].[maKMSP] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giamToiDa] AS [GiamToiDa], [k].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] NOT LIKE ''
ORDER BY [k].[maKMSP] DESC
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
FROM [KM_THEO_DON_HANG] AS [k]
WHERE [k].[maKMDonHang] = @__id_0 OR [k].[maVoucher] = @__id_0_1
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_DON_HANG] AS [k]
        WHERE [k].[maVoucher] = @__maUpper_0 AND [k].[maKMDonHang] <> @__vDon_MaKMDonHang_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__maUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__maUpper_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KM_THEO_DON_HANG] SET [giaTriDonToiThieu] = @p0, [maVoucher] = @p1, [soLuongToiThieu] = @p2, [tienGiam] = @p3
OUTPUT 1
WHERE [maKMDonHang] = @p4;

;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
FROM [KM_THEO_DON_HANG] AS [k]
WHERE [k].[maKMDonHang] = @__id_0 OR [k].[maVoucher] = @__id_0_1
;;
SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
WHERE [c].[maChuongTrinh] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KM_THEO_DON_HANG] SET [phanTramGiam] = @p0
OUTPUT 1
WHERE [maKMDonHang] = @p1;

;;
SELECT [t].[maKMDonHang], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_DON_HANG] AS [k]
    WHERE [k].[maKMDonHang] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN [HOA_DON] AS [h] ON [t].[maKMDonHang] = [h].[maKMDonHang]
ORDER BY [t].[maKMDonHang]
;;
SELECT [t].[maKMLoai], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maLoaiMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_LOAI] AS [k]
    WHERE [k].[maKMLoai] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMLoai] = [t0].[maKMLoai]
ORDER BY [t].[maKMLoai], [t0].[maChiTiet]
;;
SELECT [t].[maKMSP], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_SP] AS [k]
    WHERE [k].[maKMSP] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMSP] = [t0].[maKMSP]
ORDER BY [t].[maKMSP], [t0].[maChiTiet]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
DELETE FROM [KM_THEO_SP]
OUTPUT 1
WHERE [maKMSP] = @p0;

;;
SELECT [t].[maKMDonHang], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_DON_HANG] AS [k]
    WHERE [k].[maKMDonHang] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN [HOA_DON] AS [h] ON [t].[maKMDonHang] = [h].[maKMDonHang]
ORDER BY [t].[maKMDonHang]
;;
SELECT [t].[maKMLoai], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maLoaiMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_LOAI] AS [k]
    WHERE [k].[maKMLoai] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMLoai] = [t0].[maKMLoai]
ORDER BY [t].[maKMLoai], [t0].[maChiTiet]
;;
SELECT [t].[maKMSP], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_SP] AS [k]
    WHERE [k].[maKMSP] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMSP] = [t0].[maKMSP]
ORDER BY [t].[maKMSP], [t0].[maChiTiet]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KM_THEO_SP] SET [maVoucher] = @p0, [soLuongToiThieu] = @p1
OUTPUT 1
WHERE [maKMSP] = @p2;

;;
SELECT [t].[maKMDonHang], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_DON_HANG] AS [k]
    WHERE [k].[maKMDonHang] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN [HOA_DON] AS [h] ON [t].[maKMDonHang] = [h].[maKMDonHang]
ORDER BY [t].[maKMDonHang]
;;
SELECT [t].[maKMLoai], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maLoaiMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_LOAI] AS [k]
    WHERE [k].[maKMLoai] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMLoai] = [t0].[maKMLoai]
ORDER BY [t].[maKMLoai], [t0].[maChiTiet]
;;
SELECT [t].[maKMSP], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maMon], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam]
    FROM [KM_THEO_SP] AS [k]
    WHERE [k].[maKMSP] = @__id_0 OR [k].[maVoucher] = @__id_0_1
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
) AS [t0] ON [t].[maKMSP] = [t0].[maKMSP]
ORDER BY [t].[maKMSP], [t0].[maChiTiet]
;;
SELECT [t].[maChuongTrinh], [t].[ngayBatDau], [t].[ngayKetThuc], [t].[tenChuongTrinh], [t0].[maKMDonHang], [t0].[giaTriDonToiThieu], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maHoaDon], [t0].[diaChiGiao], [t0].[maKMDonHang0], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maKMLoai], [t1].[giaTriDonToiThieu], [t1].[giamToiDa], [t1].[maChuongTrinh], [t1].[maLoaiMon], [t1].[maVoucher], [t1].[phanTramGiam], [t1].[soLuongToiThieu], [t1].[tienGiam], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai0], [t1].[maKMSP], [t1].[maMon], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t2].[maKMSP], [t2].[giamToiDa], [t2].[maChuongTrinh], [t2].[maMon], [t2].[maVoucher], [t2].[phanTramGiam], [t2].[soLuongToiThieu], [t2].[tienGiam], [t2].[maChiTiet], [t2].[donGiaGoc], [t2].[donGiaSauGiam], [t2].[giaVon], [t2].[maHoaDon], [t2].[maKMLoai], [t2].[maKMSP0], [t2].[maMon0], [t2].[soLuong], [t2].[tenMon], [t2].[thanhTien], [t2].[tienGiamMon]
FROM (
    SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
    FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
    WHERE [c].[maChuongTrinh] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang] AS [maKMDonHang0], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [KM_THEO_DON_HANG] AS [k]
    LEFT JOIN [HOA_DON] AS [h] ON [k].[maKMDonHang] = [h].[maKMDonHang]
) AS [t0] ON [t].[maChuongTrinh] = [t0].[maChuongTrinh]
LEFT JOIN (
    SELECT [k0].[maKMLoai], [k0].[giaTriDonToiThieu], [k0].[giamToiDa], [k0].[maChuongTrinh], [k0].[maLoaiMon], [k0].[maVoucher], [k0].[phanTramGiam], [k0].[soLuongToiThieu], [k0].[tienGiam], [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai] AS [maKMLoai0], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon]
    FROM [KM_THEO_LOAI] AS [k0]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c0] ON [k0].[maKMLoai] = [c0].[maKMLoai]
) AS [t1] ON [t].[maChuongTrinh] = [t1].[maChuongTrinh]
LEFT JOIN (
    SELECT [k1].[maKMSP], [k1].[giamToiDa], [k1].[maChuongTrinh], [k1].[maMon], [k1].[maVoucher], [k1].[phanTramGiam], [k1].[soLuongToiThieu], [k1].[tienGiam], [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP] AS [maKMSP0], [c1].[maMon] AS [maMon0], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon]
    FROM [KM_THEO_SP] AS [k1]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c1] ON [k1].[maKMSP] = [c1].[maKMSP]
) AS [t2] ON [t].[maChuongTrinh] = [t2].[maChuongTrinh]
ORDER BY [t].[maChuongTrinh], [t0].[maKMDonHang], [t0].[maHoaDon], [t1].[maKMLoai], [t1].[maChiTiet], [t2].[maKMSP]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [CHUONG_TRINH_KHUYEN_MAI] SET [ngayKetThuc] = @p0, [tenChuongTrinh] = @p1
OUTPUT 1
WHERE [maChuongTrinh] = @p2;

;;
SELECT [t].[maChuongTrinh], [t].[ngayBatDau], [t].[ngayKetThuc], [t].[tenChuongTrinh], [t0].[maKMDonHang], [t0].[giaTriDonToiThieu], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maHoaDon], [t0].[diaChiGiao], [t0].[maKMDonHang0], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maKMLoai], [t1].[giaTriDonToiThieu], [t1].[giamToiDa], [t1].[maChuongTrinh], [t1].[maLoaiMon], [t1].[maVoucher], [t1].[phanTramGiam], [t1].[soLuongToiThieu], [t1].[tienGiam], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai0], [t1].[maKMSP], [t1].[maMon], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t2].[maKMSP], [t2].[giamToiDa], [t2].[maChuongTrinh], [t2].[maMon], [t2].[maVoucher], [t2].[phanTramGiam], [t2].[soLuongToiThieu], [t2].[tienGiam], [t2].[maChiTiet], [t2].[donGiaGoc], [t2].[donGiaSauGiam], [t2].[giaVon], [t2].[maHoaDon], [t2].[maKMLoai], [t2].[maKMSP0], [t2].[maMon0], [t2].[soLuong], [t2].[tenMon], [t2].[thanhTien], [t2].[tienGiamMon]
FROM (
    SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
    FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
    WHERE [c].[maChuongTrinh] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang] AS [maKMDonHang0], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [KM_THEO_DON_HANG] AS [k]
    LEFT JOIN [HOA_DON] AS [h] ON [k].[maKMDonHang] = [h].[maKMDonHang]
) AS [t0] ON [t].[maChuongTrinh] = [t0].[maChuongTrinh]
LEFT JOIN (
    SELECT [k0].[maKMLoai], [k0].[giaTriDonToiThieu], [k0].[giamToiDa], [k0].[maChuongTrinh], [k0].[maLoaiMon], [k0].[maVoucher], [k0].[phanTramGiam], [k0].[soLuongToiThieu], [k0].[tienGiam], [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai] AS [maKMLoai0], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon]
    FROM [KM_THEO_LOAI] AS [k0]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c0] ON [k0].[maKMLoai] = [c0].[maKMLoai]
) AS [t1] ON [t].[maChuongTrinh] = [t1].[maChuongTrinh]
LEFT JOIN (
    SELECT [k1].[maKMSP], [k1].[giamToiDa], [k1].[maChuongTrinh], [k1].[maMon], [k1].[maVoucher], [k1].[phanTramGiam], [k1].[soLuongToiThieu], [k1].[tienGiam], [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP] AS [maKMSP0], [c1].[maMon] AS [maMon0], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon]
    FROM [KM_THEO_SP] AS [k1]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c1] ON [k1].[maKMSP] = [c1].[maKMSP]
) AS [t2] ON [t].[maChuongTrinh] = [t2].[maChuongTrinh]
ORDER BY [t].[maChuongTrinh], [t0].[maKMDonHang], [t0].[maHoaDon], [t1].[maKMLoai], [t1].[maChiTiet], [t2].[maKMSP]
;;
SET NOCOUNT ON;
DELETE FROM [KM_THEO_DON_HANG]
OUTPUT 1
WHERE [maKMDonHang] = @p0;
DELETE FROM [KM_THEO_LOAI]
OUTPUT 1
WHERE [maKMLoai] = @p1;
DELETE FROM [CHUONG_TRINH_KHUYEN_MAI]
OUTPUT 1
WHERE [maChuongTrinh] = @p2;

;;
SELECT [t].[maChuongTrinh], [t].[ngayBatDau], [t].[ngayKetThuc], [t].[tenChuongTrinh], [t0].[maKMDonHang], [t0].[giaTriDonToiThieu], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maHoaDon], [t0].[diaChiGiao], [t0].[maKMDonHang0], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maKMLoai], [t1].[giaTriDonToiThieu], [t1].[giamToiDa], [t1].[maChuongTrinh], [t1].[maLoaiMon], [t1].[maVoucher], [t1].[phanTramGiam], [t1].[soLuongToiThieu], [t1].[tienGiam], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai0], [t1].[maKMSP], [t1].[maMon], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t2].[maKMSP], [t2].[giamToiDa], [t2].[maChuongTrinh], [t2].[maMon], [t2].[maVoucher], [t2].[phanTramGiam], [t2].[soLuongToiThieu], [t2].[tienGiam], [t2].[maChiTiet], [t2].[donGiaGoc], [t2].[donGiaSauGiam], [t2].[giaVon], [t2].[maHoaDon], [t2].[maKMLoai], [t2].[maKMSP0], [t2].[maMon0], [t2].[soLuong], [t2].[tenMon], [t2].[thanhTien], [t2].[tienGiamMon]
FROM (
    SELECT TOP(1) [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
    FROM [CHUONG_TRINH_KHUYEN_MAI] AS [c]
    WHERE [c].[maChuongTrinh] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang] AS [maKMDonHang0], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [KM_THEO_DON_HANG] AS [k]
    LEFT JOIN [HOA_DON] AS [h] ON [k].[maKMDonHang] = [h].[maKMDonHang]
) AS [t0] ON [t].[maChuongTrinh] = [t0].[maChuongTrinh]
LEFT JOIN (
    SELECT [k0].[maKMLoai], [k0].[giaTriDonToiThieu], [k0].[giamToiDa], [k0].[maChuongTrinh], [k0].[maLoaiMon], [k0].[maVoucher], [k0].[phanTramGiam], [k0].[soLuongToiThieu], [k0].[tienGiam], [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai] AS [maKMLoai0], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon]
    FROM [KM_THEO_LOAI] AS [k0]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c0] ON [k0].[maKMLoai] = [c0].[maKMLoai]
) AS [t1] ON [t].[maChuongTrinh] = [t1].[maChuongTrinh]
LEFT JOIN (
    SELECT [k1].[maKMSP], [k1].[giamToiDa], [k1].[maChuongTrinh], [k1].[maMon], [k1].[maVoucher], [k1].[phanTramGiam], [k1].[soLuongToiThieu], [k1].[tienGiam], [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP] AS [maKMSP0], [c1].[maMon] AS [maMon0], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon]
    FROM [KM_THEO_SP] AS [k1]
    LEFT JOIN [CHI_TIET_HOA_DON] AS [c1] ON [k1].[maKMSP] = [c1].[maKMSP]
) AS [t2] ON [t].[maChuongTrinh] = [t2].[maChuongTrinh]
ORDER BY [t].[maChuongTrinh], [t0].[maKMDonHang], [t0].[maHoaDon], [t1].[maKMLoai], [t1].[maChiTiet], [t2].[maKMSP]
;;
SELECT [k].[maKMDonHang] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKMDonHang] = [h].[maKMDonHang] AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
ORDER BY [k].[maKMDonHang] DESC
;;
SELECT [k].[maKMLoai] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], [k].[maLoaiMon] AS [MaLoaiMon], [l].[tenLoaiMon] AS [TenLoaiMon]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
ORDER BY [k].[maKMLoai] DESC
;;
SELECT [k].[maKMSP] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [k].[maChuongTrinh] AS [MaChuongTrinh], CASE
    WHEN [c].[maChuongTrinh] IS NOT NULL THEN [c].[tenChuongTrinh]
    ELSE N''
END AS [TenChuongTrinh], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMSP] = [c0].[maKMSP] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) AS [SoLuongDaDung], [k].[soLuongToiThieu] AS [SoLuongToiDa], CASE
    WHEN [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] LIKE '\[DA\_HUY]\_%' ESCAPE '\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END AS [IsDeleted], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giamToiDa] AS [GiamToiDa], [k].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] NOT LIKE ''
ORDER BY [k].[maKMSP] DESC
