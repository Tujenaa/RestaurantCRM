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
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t1].[maThanhToan], [t1].[maHoaDon], [t1].[ngayThanhToan], [t1].[phuongThuc], [t1].[soTien], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN [THANH_TOAN] AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t0].[maChiTiet], [t0].[maMon0]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t1].[maThanhToan], [t1].[maHoaDon], [t1].[ngayThanhToan], [t1].[phuongThuc], [t1].[soTien], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN [THANH_TOAN] AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t0].[maChiTiet], [t0].[maMon0]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t1].[maThanhToan], [t1].[maHoaDon], [t1].[ngayThanhToan], [t1].[phuongThuc], [t1].[soTien], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN [THANH_TOAN] AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t0].[maChiTiet], [t0].[maMon0]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t1].[maThanhToan], [t1].[maHoaDon], [t1].[ngayThanhToan], [t1].[phuongThuc], [t1].[soTien], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN [THANH_TOAN] AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t0].[maChiTiet], [t0].[maMon0]
;;
SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat], [h].[trangThai] AS [TrangThai], [h].[tongThanhToan] AS [TongThanhToan], (
    SELECT COALESCE(SUM([c].[soLuong]), 0)
    FROM [CHI_TIET_HOA_DON] AS [c]
    WHERE [h].[maHoaDon] = [c].[maHoaDon]) AS [SoMon]
FROM [HOA_DON] AS [h]
WHERE [h].[maKhachHang] = @__maKhachHang_0
ORDER BY [h].[ngayDat] DESC
;;
SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat], [h].[trangThai] AS [TrangThai], [h].[tongThanhToan] AS [TongThanhToan], (
    SELECT COALESCE(SUM([c].[soLuong]), 0)
    FROM [CHI_TIET_HOA_DON] AS [c]
    WHERE [h].[maHoaDon] = [c].[maHoaDon]) AS [SoMon]
FROM [HOA_DON] AS [h]
WHERE [h].[maKhachHang] = @__maKhachHang_0
ORDER BY [h].[ngayDat] DESC
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0 AND [h].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0 AND [h].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
UPDATE [h]
SET [h].[trangThai] = [h].[trangThai]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] = @__maHoaDon_0
;;
SELECT TOP(1) COALESCE([h].[trangThai], N'Pending')
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] = @__maHoaDon_0
;;
SELECT [l].[maNguyenLieu] AS [MaNguyenLieu], [l].[soLuong] AS [SoLuong]
FROM [LICH_SU_KHO] AS [l]
WHERE [l].[maChungTu] = @__maHoaDon_0 AND [l].[loai] IN ('XUAT_BAN', 'HOAN_HUY')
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
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11),
(@p12, @p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p22, @p23, @p24, @p25, @p26);
UPDATE [THANH_TOAN] SET [trangThai] = @p27
OUTPUT 1
WHERE [maThanhToan] = @p28;

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0 AND [h].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0 AND [h].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
