SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maDinhLuong], [t1].[maMon], [t1].[maNguyenLieu], [t1].[soLuongCan], [t1].[maNguyenLieu0], [t1].[donViTinh], [t1].[giaNhapGanNhat], [t1].[giaVonBinhQuan], [t1].[soLuongTon], [t1].[tenNguyenLieu], [t1].[tonToiThieu], [t1].[trangThai], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP] AS [maKMSP0], [t].[maMon] AS [maMon0], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
) AS [t0] ON [m].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t1] ON [m].[maMon] = [t1].[maMon]
WHERE [m].[trangThai] IN (N'Active', N'InStock') OR [m].[trangThai] NOT IN (N'Discontinued', N'Inactive', N'OutOfStock') OR [m].[trangThai] IS NULL
ORDER BY [m].[maMon], [l].[maLoaiMon], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t1].[maDinhLuong]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP], [c1].[maMon], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon], [h0].[maHoaDon] AS [maHoaDon0], [h0].[diaChiGiao], [h0].[maKMDonHang], [h0].[maKhachHang], [h0].[maNhanVien], [h0].[ngayDat], [h0].[ngayHoanTat], [h0].[soDienThoai], [h0].[tenKhachHang], [h0].[tienGiamVoucher], [h0].[tongThanhToan], [h0].[tongTienHang], [h0].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c1]
    LEFT JOIN [HOA_DON] AS [h0] ON [c1].[maHoaDon] = [h0].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maDinhLuong], [t1].[maMon], [t1].[maNguyenLieu], [t1].[soLuongCan], [t1].[maNguyenLieu0], [t1].[donViTinh], [t1].[giaNhapGanNhat], [t1].[giaVonBinhQuan], [t1].[soLuongTon], [t1].[tenNguyenLieu], [t1].[tonToiThieu], [t1].[trangThai], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP] AS [maKMSP0], [t].[maMon] AS [maMon0], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
) AS [t0] ON [m].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t1] ON [m].[maMon] = [t1].[maMon]
WHERE [m].[trangThai] IN (N'Active', N'InStock') OR [m].[trangThai] NOT IN (N'Discontinued', N'Inactive', N'OutOfStock') OR [m].[trangThai] IS NULL
ORDER BY [m].[maMon], [l].[maLoaiMon], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t1].[maDinhLuong]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP], [c1].[maMon], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon], [h0].[maHoaDon] AS [maHoaDon0], [h0].[diaChiGiao], [h0].[maKMDonHang], [h0].[maKhachHang], [h0].[maNhanVien], [h0].[ngayDat], [h0].[ngayHoanTat], [h0].[soDienThoai], [h0].[tenKhachHang], [h0].[tienGiamVoucher], [h0].[tongThanhToan], [h0].[tongTienHang], [h0].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c1]
    LEFT JOIN [HOA_DON] AS [h0] ON [c1].[maHoaDon] = [h0].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maDinhLuong], [t1].[maMon], [t1].[maNguyenLieu], [t1].[soLuongCan], [t1].[maNguyenLieu0], [t1].[donViTinh], [t1].[giaNhapGanNhat], [t1].[giaVonBinhQuan], [t1].[soLuongTon], [t1].[tenNguyenLieu], [t1].[tonToiThieu], [t1].[trangThai], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP] AS [maKMSP0], [t].[maMon] AS [maMon0], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
) AS [t0] ON [m].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t1] ON [m].[maMon] = [t1].[maMon]
WHERE ([m].[trangThai] IN (N'Active', N'InStock') OR [m].[trangThai] NOT IN (N'Discontinued', N'Inactive', N'OutOfStock') OR [m].[trangThai] IS NULL) AND ([m].[maLoaiMon] = @__maLoai_0 OR ([l].[maLoaiMon] IS NOT NULL AND [l].[tenLoaiMon] = @__maLoai_0_1))
ORDER BY [m].[maMon], [l].[maLoaiMon], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t1].[maDinhLuong]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP], [c1].[maMon], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon], [h0].[maHoaDon] AS [maHoaDon0], [h0].[diaChiGiao], [h0].[maKMDonHang], [h0].[maKhachHang], [h0].[maNhanVien], [h0].[ngayDat], [h0].[ngayHoanTat], [h0].[soDienThoai], [h0].[tenKhachHang], [h0].[tienGiamVoucher], [h0].[tongThanhToan], [h0].[tongTienHang], [h0].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c1]
    LEFT JOIN [HOA_DON] AS [h0] ON [c1].[maHoaDon] = [h0].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t1].[maDinhLuong], [t1].[maMon], [t1].[maNguyenLieu], [t1].[soLuongCan], [t1].[maNguyenLieu0], [t1].[donViTinh], [t1].[giaNhapGanNhat], [t1].[giaVonBinhQuan], [t1].[soLuongTon], [t1].[tenNguyenLieu], [t1].[tonToiThieu], [t1].[trangThai], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP] AS [maKMSP0], [t].[maMon] AS [maMon0], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t] ON [k].[maKMSP] = [t].[maKMSP]
) AS [t0] ON [m].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t1] ON [m].[maMon] = [t1].[maMon]
WHERE ([m].[maLoaiMon] = @__maLoai_0 OR ([l].[maLoaiMon] IS NOT NULL AND [l].[tenLoaiMon] = @__maLoai_0_1)) AND ([m].[trangThai] IN (N'Active', N'InStock') OR [m].[trangThai] NOT IN (N'Discontinued', N'Inactive', N'OutOfStock') OR [m].[trangThai] IS NULL)
ORDER BY [m].[maMon], [l].[maLoaiMon], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t1].[maDinhLuong]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP], [c1].[maMon], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon], [h0].[maHoaDon] AS [maHoaDon0], [h0].[diaChiGiao], [h0].[maKMDonHang], [h0].[maKhachHang], [h0].[maNhanVien], [h0].[ngayDat], [h0].[ngayHoanTat], [h0].[soDienThoai], [h0].[tenKhachHang], [h0].[tienGiamVoucher], [h0].[tongThanhToan], [h0].[tongTienHang], [h0].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c1]
    LEFT JOIN [HOA_DON] AS [h0] ON [c1].[maHoaDon] = [h0].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t].[maLoaiMon0], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t2].[maDinhLuong], [t2].[maMon], [t2].[maNguyenLieu], [t2].[soLuongCan], [t2].[maNguyenLieu0], [t2].[donViTinh], [t2].[giaNhapGanNhat], [t2].[giaVonBinhQuan], [t2].[soLuongTon], [t2].[tenNguyenLieu], [t2].[tonToiThieu], [t2].[trangThai], [t].[tenLoaiMon]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [MON_AN] AS [m]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai], [t1].[maKMSP] AS [maKMSP0], [t1].[maMon] AS [maMon0], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t1].[maHoaDon0], [t1].[diaChiGiao], [t1].[maKMDonHang], [t1].[maKhachHang], [t1].[maNhanVien], [t1].[ngayDat], [t1].[ngayHoanTat], [t1].[soDienThoai], [t1].[tenKhachHang], [t1].[tienGiamVoucher], [t1].[tongThanhToan], [t1].[tongTienHang], [t1].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t1] ON [k].[maKMSP] = [t1].[maKMSP]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t2] ON [t].[maMon] = [t2].[maMon]
ORDER BY [t].[maMon], [t].[maLoaiMon0], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t2].[maDinhLuong]
;;
SELECT [k].[maKMLoai], [k].[giaTriDonToiThieu], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maLoaiMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maHoaDon0], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai]
FROM [KM_THEO_LOAI] AS [k]
LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
LEFT JOIN (
    SELECT [c1].[maChiTiet], [c1].[donGiaGoc], [c1].[donGiaSauGiam], [c1].[giaVon], [c1].[maHoaDon], [c1].[maKMLoai], [c1].[maKMSP], [c1].[maMon], [c1].[soLuong], [c1].[tenMon], [c1].[thanhTien], [c1].[tienGiamMon], [h0].[maHoaDon] AS [maHoaDon0], [h0].[diaChiGiao], [h0].[maKMDonHang], [h0].[maKhachHang], [h0].[maNhanVien], [h0].[ngayDat], [h0].[ngayHoanTat], [h0].[soDienThoai], [h0].[tenKhachHang], [h0].[tienGiamVoucher], [h0].[tongThanhToan], [h0].[tongTienHang], [h0].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c1]
    LEFT JOIN [HOA_DON] AS [h0] ON [c1].[maHoaDon] = [h0].[maHoaDon]
) AS [t] ON [k].[maKMLoai] = [t].[maKMLoai]
WHERE [c].[maChuongTrinh] IS NOT NULL AND ([k].[maVoucher] IS NULL OR [k].[maVoucher] NOT LIKE '\[DA\_HUY]\_%' ESCAPE '\') AND (([k].[phanTramGiam] IS NOT NULL AND [k].[phanTramGiam] > 0.0E0) OR ([k].[tienGiam] IS NOT NULL AND [k].[tienGiam] > 0.0E0)) AND ([k].[soLuongToiThieu] IS NULL OR [k].[soLuongToiThieu] <= 0 OR (
    SELECT COALESCE(SUM(COALESCE([c0].[soLuong], 0)), 0)
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    WHERE [k].[maKMLoai] = [c0].[maKMLoai] AND [h].[maHoaDon] IS NOT NULL AND ([h].[trangThai] <> N'Cancelled' OR [h].[trangThai] IS NULL)) < [k].[soLuongToiThieu]) AND ([c].[ngayBatDau] IS NULL OR [c].[ngayBatDau] <= @__today_0) AND ([c].[ngayKetThuc] IS NULL OR [c].[ngayKetThuc] >= @__today_0)
ORDER BY [k].[maKMLoai], [c].[maChuongTrinh], [t].[maChiTiet]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t].[maLoaiMon0], [t0].[maKMSP], [t0].[giamToiDa], [t0].[maChuongTrinh], [t0].[maMon], [t0].[maVoucher], [t0].[phanTramGiam], [t0].[soLuongToiThieu], [t0].[tienGiam], [t0].[maChuongTrinh0], [t0].[ngayBatDau], [t0].[ngayKetThuc], [t0].[tenChuongTrinh], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP0], [t0].[maMon0], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maHoaDon0], [t0].[diaChiGiao], [t0].[maKMDonHang], [t0].[maKhachHang], [t0].[maNhanVien], [t0].[ngayDat], [t0].[ngayHoanTat], [t0].[soDienThoai], [t0].[tenKhachHang], [t0].[tienGiamVoucher], [t0].[tongThanhToan], [t0].[tongTienHang], [t0].[trangThai], [t2].[maDinhLuong], [t2].[maMon], [t2].[maNguyenLieu], [t2].[soLuongCan], [t2].[maNguyenLieu0], [t2].[donViTinh], [t2].[giaNhapGanNhat], [t2].[giaVonBinhQuan], [t2].[soLuongTon], [t2].[tenNguyenLieu], [t2].[tonToiThieu], [t2].[trangThai], [t].[tenLoaiMon]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [MON_AN] AS [m]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai], [t1].[maKMSP] AS [maKMSP0], [t1].[maMon] AS [maMon0], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t1].[maHoaDon0], [t1].[diaChiGiao], [t1].[maKMDonHang], [t1].[maKhachHang], [t1].[maNhanVien], [t1].[ngayDat], [t1].[ngayHoanTat], [t1].[soDienThoai], [t1].[tenKhachHang], [t1].[tienGiamVoucher], [t1].[tongThanhToan], [t1].[tongTienHang], [t1].[trangThai]
    FROM [KM_THEO_SP] AS [k]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k].[maChuongTrinh] = [c].[maChuongTrinh]
    LEFT JOIN (
        SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [h].[maHoaDon] AS [maHoaDon0], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
        FROM [CHI_TIET_HOA_DON] AS [c0]
        LEFT JOIN [HOA_DON] AS [h] ON [c0].[maHoaDon] = [h].[maHoaDon]
    ) AS [t1] ON [k].[maKMSP] = [t1].[maKMSP]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t2] ON [t].[maMon] = [t2].[maMon]
ORDER BY [t].[maMon], [t].[maLoaiMon0], [t0].[maKMSP], [t0].[maChuongTrinh0], [t0].[maChiTiet], [t0].[maHoaDon0], [t2].[maDinhLuong]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [l].[tenLoaiMon], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
ORDER BY [m].[maMon] DESC, [l].[maLoaiMon], [t].[maDinhLuong]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t].[maLoaiMon0], [t].[tenLoaiMon], [t0].[maDinhLuong], [t0].[maMon], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [MON_AN] AS [m]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [t].[maLoaiMon0], [t0].[maDinhLuong]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t].[maLoaiMon0], [t].[tenLoaiMon], [t0].[maDinhLuong], [t0].[maMon], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [MON_AN] AS [m]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [t].[maLoaiMon0], [t0].[maDinhLuong]
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [MON_AN] AS [m]
        WHERE LOWER(LTRIM(RTRIM([m].[tenMon]))) = @__ToLower_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan]
FROM [MON_AN] AS [m]
LEFT JOIN [DINH_LUONG] AS [d] ON [m].[maMon] = [d].[maMon]
ORDER BY [m].[maMon]
;;
SELECT [m].[maMon]
FROM [MON_AN] AS [m]
WHERE [m].[maMon] LIKE 'MA%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [MON_AN] AS [m]
        WHERE [m].[maMon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [MON_AN] ([maMon], [donGia], [duongDanAnh], [maLoaiMon], [moTa], [tenMon], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);

;;
SELECT [d].[maDinhLuong]
FROM [DINH_LUONG] AS [d]
WHERE [d].[maDinhLuong] LIKE 'DL%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DINH_LUONG] AS [d]
        WHERE [d].[maDinhLuong] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [DINH_LUONG] ([maDinhLuong], [maMon], [maNguyenLieu], [soLuongCan])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT [d].[maDinhLuong]
FROM [DINH_LUONG] AS [d]
WHERE [d].[maDinhLuong] LIKE 'DL%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DINH_LUONG] AS [d]
        WHERE [d].[maDinhLuong] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [DINH_LUONG] ([maDinhLuong], [maMon], [maNguyenLieu], [soLuongCan])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t1].[maCauHoi], [t1].[chonNhieu], [t1].[loaiCauHoi], [t1].[maKhaoSat], [t1].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon], [t1].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[laSoThich] = CAST(1 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi] AS [maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN (
        SELECT [t2].[maTuyChon], [t2].[maCauHoi], [t2].[maMon], [t2].[noiDungTuyChon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
        FROM [TUY_CHON_CAU_HOI] AS [t2]
        LEFT JOIN [MON_AN] AS [m] ON [t2].[maMon] = [m].[maMon]
    ) AS [t0] ON [c].[maCauHoi] = [t0].[maCauHoi]
) AS [t1] ON [t].[maKhaoSat] = [t1].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t1].[maCauHoi], [t1].[maTuyChon]
;;
SELECT [t].[maTuyChon]
FROM [TUY_CHON_CAU_HOI] AS [t]
WHERE [t].[maTuyChon] LIKE 'TC%'
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [TUY_CHON_CAU_HOI] ([maTuyChon], [maCauHoi], [maMon], [noiDungTuyChon])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [MON_AN] AS [m]
        WHERE LOWER(LTRIM(RTRIM([m].[tenMon]))) = @__ToLower_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan]
FROM [MON_AN] AS [m]
LEFT JOIN [DINH_LUONG] AS [d] ON [m].[maMon] = [d].[maMon]
ORDER BY [m].[maMon]
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN [DINH_LUONG] AS [d] ON [t].[maMon] = [d].[maMon]
ORDER BY [t].[maMon]
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [MON_AN] AS [m]
        WHERE [m].[maMon] <> @__id_0 AND LOWER(LTRIM(RTRIM([m].[tenMon]))) = @__ToLower_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan]
FROM [MON_AN] AS [m]
LEFT JOIN [DINH_LUONG] AS [d] ON [m].[maMon] = [d].[maMon]
WHERE [m].[maMon] <> @__boQuaMaMon_0
ORDER BY [m].[maMon]
;;
SET NOCOUNT ON;
DELETE FROM [DINH_LUONG]
OUTPUT 1
WHERE [maDinhLuong] = @p0;
DELETE FROM [DINH_LUONG]
OUTPUT 1
WHERE [maDinhLuong] = @p1;
UPDATE [MON_AN] SET [donGia] = @p2, [tenMon] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maMon] = @p5;

;;
SELECT [d].[maDinhLuong]
FROM [DINH_LUONG] AS [d]
WHERE [d].[maDinhLuong] LIKE 'DL%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DINH_LUONG] AS [d]
        WHERE [d].[maDinhLuong] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [DINH_LUONG] ([maDinhLuong], [maMon], [maNguyenLieu], [soLuongCan])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT [d].[maDinhLuong]
FROM [DINH_LUONG] AS [d]
WHERE [d].[maDinhLuong] LIKE 'DL%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DINH_LUONG] AS [d]
        WHERE [d].[maDinhLuong] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [DINH_LUONG] ([maDinhLuong], [maMon], [maNguyenLieu], [soLuongCan])
VALUES (@p0, @p1, @p2, @p3);

;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t1].[maCauHoi], [t1].[chonNhieu], [t1].[loaiCauHoi], [t1].[maKhaoSat], [t1].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon], [t1].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[laSoThich] = CAST(1 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi] AS [maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN (
        SELECT [t2].[maTuyChon], [t2].[maCauHoi], [t2].[maMon], [t2].[noiDungTuyChon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
        FROM [TUY_CHON_CAU_HOI] AS [t2]
        LEFT JOIN [MON_AN] AS [m] ON [t2].[maMon] = [m].[maMon]
    ) AS [t0] ON [c].[maCauHoi] = [t0].[maCauHoi]
) AS [t1] ON [t].[maKhaoSat] = [t1].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t1].[maCauHoi], [t1].[maTuyChon]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [TUY_CHON_CAU_HOI] SET [maCauHoi] = @p0, [maMon] = @p1, [noiDungTuyChon] = @p2
OUTPUT 1
WHERE [maTuyChon] = @p3;

;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN [DINH_LUONG] AS [d] ON [t].[maMon] = [d].[maMon]
ORDER BY [t].[maMon]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [t].[maLoaiMon0], [t].[tenLoaiMon], [t0].[maDinhLuong], [t0].[maMon], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [MON_AN] AS [m]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [t].[maLoaiMon0], [t0].[maDinhLuong]
;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [d0].[maDinhLuong], [d0].[maMon], [d0].[maNguyenLieu], [d0].[soLuongCan], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maCauTraLoi], [t0].[maCauHoi0], [t0].[maPhieuTraLoi], [t0].[maTuyChon0], [t0].[noiDungTuDien]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN [CHI_TIET_HOA_DON] AS [c] ON [t].[maMon] = [c].[maMon]
LEFT JOIN [DANH_GIA] AS [d] ON [t].[maMon] = [d].[maMon]
LEFT JOIN [KM_THEO_SP] AS [k] ON [t].[maMon] = [k].[maMon]
LEFT JOIN [DINH_LUONG] AS [d0] ON [t].[maMon] = [d0].[maMon]
LEFT JOIN (
    SELECT [t1].[maTuyChon], [t1].[maCauHoi], [t1].[maMon], [t1].[noiDungTuyChon], [c0].[maCauTraLoi], [c0].[maCauHoi] AS [maCauHoi0], [c0].[maPhieuTraLoi], [c0].[maTuyChon] AS [maTuyChon0], [c0].[noiDungTuDien]
    FROM [TUY_CHON_CAU_HOI] AS [t1]
    LEFT JOIN [CAU_TRA_LOI] AS [c0] ON [t1].[maTuyChon] = [c0].[maTuyChon]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [c].[maChiTiet], [d].[maDanhGia], [k].[maKMSP], [d0].[maDinhLuong], [t0].[maTuyChon]
;;
SET NOCOUNT ON;
DELETE FROM [DINH_LUONG]
OUTPUT 1
WHERE [maDinhLuong] = @p0;
DELETE FROM [DINH_LUONG]
OUTPUT 1
WHERE [maDinhLuong] = @p1;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p2;
DELETE FROM [MON_AN]
OUTPUT 1
WHERE [maMon] = @p3;

;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [d0].[maDinhLuong], [d0].[maMon], [d0].[maNguyenLieu], [d0].[soLuongCan], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maCauTraLoi], [t0].[maCauHoi0], [t0].[maPhieuTraLoi], [t0].[maTuyChon0], [t0].[noiDungTuDien]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN [CHI_TIET_HOA_DON] AS [c] ON [t].[maMon] = [c].[maMon]
LEFT JOIN [DANH_GIA] AS [d] ON [t].[maMon] = [d].[maMon]
LEFT JOIN [KM_THEO_SP] AS [k] ON [t].[maMon] = [k].[maMon]
LEFT JOIN [DINH_LUONG] AS [d0] ON [t].[maMon] = [d0].[maMon]
LEFT JOIN (
    SELECT [t1].[maTuyChon], [t1].[maCauHoi], [t1].[maMon], [t1].[noiDungTuyChon], [c0].[maCauTraLoi], [c0].[maCauHoi] AS [maCauHoi0], [c0].[maPhieuTraLoi], [c0].[maTuyChon] AS [maTuyChon0], [c0].[noiDungTuDien]
    FROM [TUY_CHON_CAU_HOI] AS [t1]
    LEFT JOIN [CAU_TRA_LOI] AS [c0] ON [t1].[maTuyChon] = [c0].[maTuyChon]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [c].[maChiTiet], [d].[maDanhGia], [k].[maKMSP], [d0].[maDinhLuong], [t0].[maTuyChon]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [MON_AN] SET [donGia] = @p0, [duongDanAnh] = @p1, [maLoaiMon] = @p2, [moTa] = @p3, [tenMon] = @p4, [trangThai] = @p5
OUTPUT 1
WHERE [maMon] = @p6;

;;
SELECT [t].[maMon], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon], [t].[trangThai], [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKMSP], [k].[giamToiDa], [k].[maChuongTrinh], [k].[maMon], [k].[maVoucher], [k].[phanTramGiam], [k].[soLuongToiThieu], [k].[tienGiam], [d0].[maDinhLuong], [d0].[maMon], [d0].[maNguyenLieu], [d0].[soLuongCan], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maCauTraLoi], [t0].[maCauHoi0], [t0].[maPhieuTraLoi], [t0].[maTuyChon0], [t0].[noiDungTuDien]
FROM (
    SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [MON_AN] AS [m]
    WHERE [m].[maMon] = @__id_0
) AS [t]
LEFT JOIN [CHI_TIET_HOA_DON] AS [c] ON [t].[maMon] = [c].[maMon]
LEFT JOIN [DANH_GIA] AS [d] ON [t].[maMon] = [d].[maMon]
LEFT JOIN [KM_THEO_SP] AS [k] ON [t].[maMon] = [k].[maMon]
LEFT JOIN [DINH_LUONG] AS [d0] ON [t].[maMon] = [d0].[maMon]
LEFT JOIN (
    SELECT [t1].[maTuyChon], [t1].[maCauHoi], [t1].[maMon], [t1].[noiDungTuyChon], [c0].[maCauTraLoi], [c0].[maCauHoi] AS [maCauHoi0], [c0].[maPhieuTraLoi], [c0].[maTuyChon] AS [maTuyChon0], [c0].[noiDungTuDien]
    FROM [TUY_CHON_CAU_HOI] AS [t1]
    LEFT JOIN [CAU_TRA_LOI] AS [c0] ON [t1].[maTuyChon] = [c0].[maTuyChon]
) AS [t0] ON [t].[maMon] = [t0].[maMon]
ORDER BY [t].[maMon], [c].[maChiTiet], [d].[maDanhGia], [k].[maKMSP], [d0].[maDinhLuong], [t0].[maTuyChon]
