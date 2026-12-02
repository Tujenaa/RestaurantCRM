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
