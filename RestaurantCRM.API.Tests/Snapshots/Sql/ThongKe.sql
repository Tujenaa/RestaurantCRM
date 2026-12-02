SELECT COALESCE([h].[ngayHoanTat], [h].[ngayDat]) AS [Ngay], [h].[tongThanhToan] AS [TongThanhToan]
FROM [HOA_DON] AS [h]
WHERE COALESCE([h].[ngayHoanTat], [h].[ngayDat]) >= @__startDate_0 AND COALESCE([h].[ngayHoanTat], [h].[ngayDat]) < @__endDate_1 AND [h].[trangThai] IN (N'Completed', N'Hoàn thành')
;;
SELECT [c].[maMon] AS [MaMon], CASE
    WHEN [m].[maMon] IS NOT NULL THEN [m].[tenMon]
    ELSE N'Không xác định'
END AS [TenMon], [c].[soLuong] AS [SoLuong]
FROM [CHI_TIET_HOA_DON] AS [c]
LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
WHERE [h].[maHoaDon] IS NOT NULL AND [h].[trangThai] IN (N'Completed', N'Hoàn thành')
;;
SELECT [c].[maMon] AS [MaMon], CASE
    WHEN [m].[maMon] IS NOT NULL THEN [m].[tenMon]
    ELSE N'Không xác định'
END AS [TenMon], [c].[soLuong] AS [SoLuong]
FROM [CHI_TIET_HOA_DON] AS [c]
LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
WHERE [h].[maHoaDon] IS NOT NULL AND [h].[trangThai] IN (N'Completed', N'Hoàn thành')
;;
SELECT COUNT(*)
FROM [MON_AN] AS [m]
;;
SELECT COUNT(*)
FROM [NHA_CUNG_CAP] AS [n]
;;
SELECT COUNT(*)
FROM [PHIEU_NHAP_HANG] AS [p]
WHERE [p].[ngayNhap] >= @__startOfMonth_0
;;
SELECT COUNT(*)
FROM [NHAN_VIEN] AS [n]
;;
SELECT [h].[tongThanhToan]
FROM [HOA_DON] AS [h]
WHERE [h].[trangThai] IN (N'Completed', N'Hoàn thành') AND COALESCE([h].[ngayHoanTat], [h].[ngayDat]) >= @__startOfDay_0 AND COALESCE([h].[ngayHoanTat], [h].[ngayDat]) < @__endOfDay_1
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[trangThai] IN (N'Pending', N'Chờ xử lý')
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[trangThai] IN (N'Delivering', N'Đang giao', N'Preparing', N'Đang chuẩn bị')
;;
SELECT COUNT(*)
FROM [KHACH_HANG] AS [k]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DANH_GIA] AS [d]) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT AVG(CAST([d].[soSao] AS float))
FROM [DANH_GIA] AS [d]
;;
SELECT COUNT(*)
FROM [DANH_GIA] AS [d]
;;
SELECT COUNT(*)
FROM [DANH_GIA] AS [d]
WHERE [d].[ngayCapNhat] IS NOT NULL AND EXISTS (
    SELECT 1
    FROM [TRA_LOI_DANH_GIA] AS [t]
    WHERE [d].[maDanhGia] = [t].[maDanhGia]) AND [d].[ngayCapNhat] > (
    SELECT MAX([t0].[ngayGui])
    FROM [TRA_LOI_DANH_GIA] AS [t0]
    WHERE [d].[maDanhGia] = [t0].[maDanhGia])
;;
SELECT COUNT(*)
FROM [KHAO_SAT] AS [k]
WHERE [k].[laSoThich] = CAST(0 AS bit) AND [k].[trangThai] = N'Open'
;;
SELECT [k].[maKhachHang] AS [MaKhachHang], [k].[ngaySinh] AS [NgaySinh], [k].[gioiTinh] AS [GioiTinh]
FROM [KHACH_HANG] AS [k]
;;
SELECT [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [t].[maChiTiet], [t].[donGiaGoc], [t].[donGiaSauGiam], [t].[giaVon], [t].[maHoaDon], [t].[maKMLoai], [t].[maKMSP], [t].[maMon], [t].[soLuong], [t].[tenMon], [t].[thanhTien], [t].[tienGiamMon], [t].[maMon0], [t].[donGia], [t].[duongDanAnh], [t].[maLoaiMon], [t].[moTa], [t].[tenMon0], [t].[trangThai], [t].[maLoaiMon0], [t].[tenLoaiMon]
FROM [HOA_DON] AS [h]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
) AS [t] ON [h].[maHoaDon] = [t].[maHoaDon]
WHERE [h].[trangThai] IN (N'Completed', N'Hoàn thành')
ORDER BY [h].[maHoaDon], [t].[maChiTiet], [t].[maMon0]
;;
SELECT DISTINCT DATEPART(year, COALESCE([h].[ngayHoanTat], [h].[ngayDat]))
FROM [HOA_DON] AS [h]
WHERE [h].[ngayHoanTat] IS NOT NULL OR [h].[ngayDat] IS NOT NULL
;;
SELECT [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t0].[maLoaiMon0], [t0].[tenLoaiMon], [t0].[maDinhLuong], [t0].[maMon1], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai0]
FROM [HOA_DON] AS [h]
LEFT JOIN [NHAN_VIEN] AS [n] ON [h].[maNhanVien] = [n].[maNhanVien]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon], [t].[maDinhLuong], [t].[maMon] AS [maMon1], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai] AS [trangThai0]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    LEFT JOIN (
        SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n0].[maNguyenLieu] AS [maNguyenLieu0], [n0].[donViTinh], [n0].[giaNhapGanNhat], [n0].[giaVonBinhQuan], [n0].[soLuongTon], [n0].[tenNguyenLieu], [n0].[tonToiThieu], [n0].[trangThai]
        FROM [DINH_LUONG] AS [d]
        INNER JOIN [NGUYEN_LIEU] AS [n0] ON [d].[maNguyenLieu] = [n0].[maNguyenLieu]
    ) AS [t] ON [m].[maMon] = [t].[maMon]
) AS [t0] ON [h].[maHoaDon] = [t0].[maHoaDon]
WHERE COALESCE([h].[ngayHoanTat], [h].[ngayDat]) >= @__startDate_0 AND COALESCE([h].[ngayHoanTat], [h].[ngayDat]) < @__endDate_1 AND [h].[trangThai] IN (N'Completed', N'Hoàn thành')
ORDER BY [h].[maHoaDon], [n].[maNhanVien], [v].[maVaiTro], [t0].[maChiTiet], [t0].[maMon0], [t0].[maLoaiMon0], [t0].[maDinhLuong]
;;
SELECT [l].[thoiGian] AS [ThoiGian], [l].[soLuong] AS [SoLuong], [l].[donGia] AS [DonGia]
FROM [LICH_SU_KHO] AS [l]
WHERE [l].[loai] = 'KIEM_KE' AND [l].[soLuong] < 0.0 AND [l].[thoiGian] >= @__startDate_0 AND [l].[thoiGian] < @__endDate_1
;;
SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat]
FROM [HOA_DON] AS [h]
WHERE [h].[trangThai] IN (N'Cancelled', N'Đã hủy') AND [h].[ngayDat] >= @__startDate_0 AND [h].[ngayDat] < @__endDate_1
;;
SELECT [l].[maChungTu] AS [MaChungTu], [l].[maNguyenLieu] AS [MaNguyenLieu], [l].[loai] AS [Loai], [l].[soLuong] AS [SoLuong], [l].[donGia] AS [DonGia], [l].[thoiGian] AS [ThoiGian]
FROM [LICH_SU_KHO] AS [l]
WHERE [l].[maChungTu] IS NOT NULL AND [l].[maChungTu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaDonHuy_0) WITH ([value] varchar(20) '$') AS [d]
) AND [l].[loai] IN ('XUAT_BAN', 'HOAN_HUY')
;;
SELECT [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
FROM [NHAN_VIEN] AS [n]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
;;
SELECT DISTINCT DATEPART(year, COALESCE([h].[ngayHoanTat], [h].[ngayDat]))
FROM [HOA_DON] AS [h]
WHERE [h].[ngayHoanTat] IS NOT NULL OR [h].[ngayDat] IS NOT NULL
;;
SELECT [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro], [t0].[maChiTiet], [t0].[donGiaGoc], [t0].[donGiaSauGiam], [t0].[giaVon], [t0].[maHoaDon], [t0].[maKMLoai], [t0].[maKMSP], [t0].[maMon], [t0].[soLuong], [t0].[tenMon], [t0].[thanhTien], [t0].[tienGiamMon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon0], [t0].[trangThai], [t0].[maLoaiMon0], [t0].[tenLoaiMon], [t0].[maDinhLuong], [t0].[maMon1], [t0].[maNguyenLieu], [t0].[soLuongCan], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai0]
FROM [HOA_DON] AS [h]
LEFT JOIN [NHAN_VIEN] AS [n] ON [h].[maNhanVien] = [n].[maNhanVien]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaGoc], [c].[donGiaSauGiam], [c].[giaVon], [c].[maHoaDon], [c].[maKMLoai], [c].[maKMSP], [c].[maMon], [c].[soLuong], [c].[tenMon], [c].[thanhTien], [c].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai], [l].[maLoaiMon] AS [maLoaiMon0], [l].[tenLoaiMon], [t].[maDinhLuong], [t].[maMon] AS [maMon1], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai] AS [trangThai0]
    FROM [CHI_TIET_HOA_DON] AS [c]
    LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
    LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
    LEFT JOIN (
        SELECT [d].[maDinhLuong], [d].[maMon], [d].[maNguyenLieu], [d].[soLuongCan], [n0].[maNguyenLieu] AS [maNguyenLieu0], [n0].[donViTinh], [n0].[giaNhapGanNhat], [n0].[giaVonBinhQuan], [n0].[soLuongTon], [n0].[tenNguyenLieu], [n0].[tonToiThieu], [n0].[trangThai]
        FROM [DINH_LUONG] AS [d]
        INNER JOIN [NGUYEN_LIEU] AS [n0] ON [d].[maNguyenLieu] = [n0].[maNguyenLieu]
    ) AS [t] ON [m].[maMon] = [t].[maMon]
) AS [t0] ON [h].[maHoaDon] = [t0].[maHoaDon]
WHERE COALESCE([h].[ngayHoanTat], [h].[ngayDat]) >= @__startDate_0 AND COALESCE([h].[ngayHoanTat], [h].[ngayDat]) < @__endDate_1 AND [h].[trangThai] IN (N'Completed', N'Hoàn thành')
ORDER BY [h].[maHoaDon], [n].[maNhanVien], [v].[maVaiTro], [t0].[maChiTiet], [t0].[maMon0], [t0].[maLoaiMon0], [t0].[maDinhLuong]
;;
SELECT [l].[thoiGian] AS [ThoiGian], [l].[soLuong] AS [SoLuong], [l].[donGia] AS [DonGia]
FROM [LICH_SU_KHO] AS [l]
WHERE [l].[loai] = 'KIEM_KE' AND [l].[soLuong] < 0.0 AND [l].[thoiGian] >= @__startDate_0 AND [l].[thoiGian] < @__endDate_1
;;
SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat]
FROM [HOA_DON] AS [h]
WHERE [h].[trangThai] IN (N'Cancelled', N'Đã hủy') AND [h].[ngayDat] >= @__startDate_0 AND [h].[ngayDat] < @__endDate_1
;;
SELECT [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
FROM [NHAN_VIEN] AS [n]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [MON_AN] AS [m]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
