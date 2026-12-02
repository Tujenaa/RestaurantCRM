SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maKMSP] = @__maKmsp_0
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SET NOCOUNT ON;
INSERT INTO [HOA_DON] ([maHoaDon], [diaChiGiao], [maKMDonHang], [maKhachHang], [maNhanVien], [ngayDat], [ngayHoanTat], [soDienThoai], [tenKhachHang], [tienGiamVoucher], [tongThanhToan], [tongTienHang], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12);
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21, @p22),
(@p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31, @p32),
(@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41, @p42);
INSERT INTO [CHI_TIET_HOA_DON] ([maChiTiet], [donGiaGoc], [donGiaSauGiam], [giaVon], [maHoaDon], [maKMLoai], [maKMSP], [maMon], [soLuong], [tenMon], [thanhTien], [tienGiamMon])
VALUES (@p43, @p44, @p45, @p46, @p47, @p48, @p49, @p50, @p51, @p52, @p53, @p54),
(@p55, @p56, @p57, @p58, @p59, @p60, @p61, @p62, @p63, @p64, @p65, @p66);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p67, @p68, @p69, @p70, @p71);
INSERT INTO [THANH_TOAN] ([maThanhToan], [maHoaDon], [ngayThanhToan], [phuongThuc], [soTien], [trangThai])
VALUES (@p72, @p73, @p74, @p75, @p76, @p77);

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_DON_HANG] AS [k]
WHERE [k].[maKMDonHang] = @__maKm_0
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKMDonHang] = @__maKm_0 AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SET NOCOUNT ON;
INSERT INTO [HOA_DON] ([maHoaDon], [diaChiGiao], [maKMDonHang], [maKhachHang], [maNhanVien], [ngayDat], [ngayHoanTat], [soDienThoai], [tenKhachHang], [tienGiamVoucher], [tongThanhToan], [tongTienHang], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12);
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21, @p22),
(@p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31, @p32),
(@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41, @p42),
(@p43, @p44, @p45, @p46, @p47, @p48, @p49, @p50, @p51, @p52),
(@p53, @p54, @p55, @p56, @p57, @p58, @p59, @p60, @p61, @p62);
INSERT INTO [CHI_TIET_HOA_DON] ([maChiTiet], [donGiaGoc], [donGiaSauGiam], [giaVon], [maHoaDon], [maKMLoai], [maKMSP], [maMon], [soLuong], [tenMon], [thanhTien], [tienGiamMon])
VALUES (@p63, @p64, @p65, @p66, @p67, @p68, @p69, @p70, @p71, @p72, @p73, @p74);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p75, @p76, @p77, @p78, @p79);
INSERT INTO [THANH_TOAN] ([maThanhToan], [maHoaDon], [ngayThanhToan], [phuongThuc], [soTien], [trangThai])
VALUES (@p80, @p81, @p82, @p83, @p84, @p85);

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SET NOCOUNT ON;
INSERT INTO [HOA_DON] ([maHoaDon], [diaChiGiao], [maKMDonHang], [maKhachHang], [maNhanVien], [ngayDat], [ngayHoanTat], [soDienThoai], [tenKhachHang], [tienGiamVoucher], [tongThanhToan], [tongTienHang], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12);
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21, @p22),
(@p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31, @p32);
INSERT INTO [CHI_TIET_HOA_DON] ([maChiTiet], [donGiaGoc], [donGiaSauGiam], [giaVon], [maHoaDon], [maKMLoai], [maKMSP], [maMon], [soLuong], [tenMon], [thanhTien], [tienGiamMon])
VALUES (@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41, @p42, @p43, @p44);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p45, @p46, @p47, @p48, @p49);
INSERT INTO [THANH_TOAN] ([maThanhToan], [maHoaDon], [ngayThanhToan], [phuongThuc], [soTien], [trangThai])
VALUES (@p50, @p51, @p52, @p53, @p54, @p55);

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_LOAI] AS [k]
        WHERE [k].[maVoucher] = @__code_0 OR ([k].[maKMLoai] = @__code_0_1 AND [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] <> '')) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KM_THEO_SP] AS [k]
        WHERE [k].[maVoucher] = @__code_0 OR ([k].[maKMSP] = @__code_0_1 AND [k].[maVoucher] IS NOT NULL AND [k].[maVoucher] <> '')) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maKMSP] = @__maKmsp_0
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT TOP(1) [k].[maKMDonHang], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
FROM [KM_THEO_DON_HANG] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
WHERE [k].[maVoucher] = @__code_0 OR [k].[maKMDonHang] = @__code_0_1
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_DON_HANG] AS [k]
WHERE [k].[maKMDonHang] = @__maKm_0
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKMDonHang] = @__maKm_0 AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SET NOCOUNT ON;
INSERT INTO [HOA_DON] ([maHoaDon], [diaChiGiao], [maKMDonHang], [maKhachHang], [maNhanVien], [ngayDat], [ngayHoanTat], [soDienThoai], [tenKhachHang], [tienGiamVoucher], [tongThanhToan], [tongTienHang], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12);
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21, @p22),
(@p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31, @p32);
INSERT INTO [CHI_TIET_HOA_DON] ([maChiTiet], [donGiaGoc], [donGiaSauGiam], [giaVon], [maHoaDon], [maKMLoai], [maKMSP], [maMon], [soLuong], [tenMon], [thanhTien], [tienGiamMon])
VALUES (@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41, @p42, @p43, @p44);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p45, @p46, @p47, @p48, @p49);
INSERT INTO [THANH_TOAN] ([maThanhToan], [maHoaDon], [ngayThanhToan], [phuongThuc], [soTien], [trangThai])
VALUES (@p50, @p51, @p52, @p53, @p54, @p55);

;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[maMon] IN (
    SELECT [m0].[value]
    FROM OPENJSON(@__maMons_0) WITH ([value] varchar(20) '$') AS [m0]
)
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT [h].[maHoaDon]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [HOA_DON] AS [h]
        WHERE [h].[maHoaDon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNguyenLieu], [n].[tenNguyenLieu], [n].[donViTinh], COALESCE([n].[soLuongTon], 0.0), [n].[giaVonBinhQuan], COALESCE([n].[giaNhapGanNhat], 0.0E0), [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
UPDATE [n]
SET [n].[soLuongTon] = @__tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [k].[maKMSP]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maMon] IS NOT NULL AND [k].[maMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaMon_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMSP]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_SP] AS [k]
WHERE [k].[maKMSP] = @__maKmsp_0
;;
SELECT [k].[maKMLoai]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maLoaiMon] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaLoai_0) WITH ([value] varchar(20) '$') AS [d]
) AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\')
ORDER BY [k].[maKMLoai]
;;
UPDATE [k]
SET [k].[soLuongToiThieu] = [k].[soLuongToiThieu]
FROM [KM_THEO_LOAI] AS [k]
WHERE [k].[maKMLoai] = @__maKmLoai_0
;;
SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_SP] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMSP], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SET NOCOUNT ON;
INSERT INTO [HOA_DON] ([maHoaDon], [diaChiGiao], [maKMDonHang], [maKhachHang], [maNhanVien], [ngayDat], [ngayHoanTat], [soDienThoai], [tenKhachHang], [tienGiamVoucher], [tongThanhToan], [tongTienHang], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12);
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21, @p22),
(@p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31, @p32),
(@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41, @p42),
(@p43, @p44, @p45, @p46, @p47, @p48, @p49, @p50, @p51, @p52);
INSERT INTO [CHI_TIET_HOA_DON] ([maChiTiet], [donGiaGoc], [donGiaSauGiam], [giaVon], [maHoaDon], [maKMLoai], [maKMSP], [maMon], [soLuong], [tenMon], [thanhTien], [tienGiamMon])
VALUES (@p53, @p54, @p55, @p56, @p57, @p58, @p59, @p60, @p61, @p62, @p63, @p64);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p65, @p66, @p67, @p68, @p69);
INSERT INTO [THANH_TOAN] ([maThanhToan], [maHoaDon], [ngayThanhToan], [phuongThuc], [soTien], [trangThai])
VALUES (@p70, @p71, @p72, @p73, @p74, @p75);

