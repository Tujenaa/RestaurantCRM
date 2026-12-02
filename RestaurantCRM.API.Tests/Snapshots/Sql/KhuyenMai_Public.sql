SELECT [k].[maKMDonHang] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [c].[tenChuongTrinh] AS [TenChuongTrinh], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], N'TOAN_DON' AS [PhamViApDung], NULL AS [MaLoaiMon], [k].[soLuongToiThieu] AS [SoLuongToiThieu], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], [k].[maChuongTrinh] AS [MaChuongTrinh], N'Đang áp dụng' AS [TrangThai], CASE
    WHEN [k].[phanTramGiam] IS NOT NULL THEN N'Giảm ' + CAST([k].[phanTramGiam] AS nvarchar(max)) + N'%'
    ELSE N'Giảm ' + CAST(COALESCE([k].[tienGiam], 0.0E0) AS nvarchar(max)) + N' đ'
END AS [HinhThuc]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [c].[maChuongTrinh] IS NOT NULL AND [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\' AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKMDonHang] = [h].[maKMDonHang] AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
;;
SELECT [k].[maKMLoai] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [c].[tenChuongTrinh] AS [TenChuongTrinh], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], [k].[giaTriDonToiThieu] AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], N'THEO_LOAI' AS [PhamViApDung], [k].[maLoaiMon] AS [MaLoaiMon], [l].[tenLoaiMon] AS [TenLoaiMon], NULL AS [MaMon], [k].[soLuongToiThieu] AS [SoLuongToiThieu], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], [k].[maChuongTrinh] AS [MaChuongTrinh], N'Đang áp dụng' AS [TrangThai], CASE
    WHEN [k].[phanTramGiam] IS NOT NULL THEN N'Giảm ' + CAST([k].[phanTramGiam] AS nvarchar(max)) + N'%'
    ELSE N'Giảm ' + CAST(COALESCE([k].[tienGiam], 0.0E0) AS nvarchar(max)) + N' đ'
END AS [HinhThuc]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
;;
SELECT [k].[maKMSP] AS [MaKmvoucher], [k].[maVoucher] AS [MaVoucher], [c].[tenChuongTrinh] AS [TenChuongTrinh], [k].[phanTramGiam] AS [PhanTramGiam], [k].[tienGiam] AS [TienGiam], NULL AS [GiaTriDonToiThieu], [k].[giamToiDa] AS [GiamToiDa], N'THEO_MON' AS [PhamViApDung], NULL AS [MaLoaiMon], [k].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon], [k].[soLuongToiThieu] AS [SoLuongToiThieu], [c].[ngayBatDau] AS [NgayBatDau], [c].[ngayKetThuc] AS [NgayKetThuc], [k].[maChuongTrinh] AS [MaChuongTrinh], N'Đang áp dụng' AS [TrangThai], CASE
    WHEN [k].[phanTramGiam] IS NOT NULL THEN N'Giảm ' + CAST([k].[phanTramGiam] AS nvarchar(max)) + N'%'
    ELSE N'Giảm ' + CAST(COALESCE([k].[tienGiam], 0.0E0) AS nvarchar(max)) + N' đ'
END AS [HinhThuc]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [c].[maChuongTrinh] IS NOT NULL AND [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] NOT LIKE '' AND ([k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\' OR [k].[maVoucher] IS NULL) AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMSP] = [c0].[maKMSP] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMDonHang] = @__searchCode_0_1
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKMDonHang] = @__maKmDon_0 AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMDonHang] = @__searchCode_0_1
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKMDonHang] = @__maKmDon_0 AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMDonHang] = @__searchCode_0_1
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKMDonHang] = @__maKmDon_0 AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMDonHang] = @__searchCode_0_1
;;
SELECT TOP(1) [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMLoai] = @__searchCode_0_1
;;
SELECT TOP(1) [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMSP] = @__searchCode_0_1
;;
SELECT COALESCE(SUM(COALESCE([c].[soLuong], 0)), 0)
FROM [CHI_TIET_HOA_DON] AS [c]
LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
WHERE [c].[maKMSP] = @__maKmSp_0 AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMDonHang] = @__searchCode_0_1
;;
SELECT TOP(1) [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
INNER JOIN [LOAI_MON] AS [l] ON [k].[maLoaiMon] = [l].[maLoaiMon]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMLoai] = @__searchCode_0_1
;;
SELECT TOP(1) [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN [MON_AN] AS [m] ON [k].[maMon] = [m].[maMon]
WHERE [k].[maVoucher] = @__searchCode_0 OR [k].[maKMSP] = @__searchCode_0_1
