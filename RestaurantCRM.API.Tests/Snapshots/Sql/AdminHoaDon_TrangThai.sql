SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat], [h].[maKhachHang] AS [MaKhachHang], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN [k].[hoTen]
    WHEN [h].[tenKhachHang] IS NOT NULL AND [h].[tenKhachHang] NOT LIKE N'' THEN [h].[tenKhachHang]
    ELSE N'Khách vãng lai'
END AS [TenKhachHang], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN COALESCE([k].[soDienThoai], '')
    ELSE COALESCE([h].[soDienThoai], '')
END AS [SoDienThoai], COALESCE([h].[diaChiGiao], N'') AS [DiaChiGiao], [h].[trangThai] AS [TrangThai], [h].[tongTienHang] AS [TongTienHang], [h].[tongThanhToan] AS [TongThanhToan], [h].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [TenNhanVien], COALESCE((
    SELECT TOP(1) [t].[phuongThuc]
    FROM [THANH_TOAN] AS [t]
    WHERE [h].[maHoaDon] = [t].[maHoaDon]
    ORDER BY [t].[ngayThanhToan] DESC), N'Tiền mặt (Tại quầy)') AS [PhuongThucThanhToan]
FROM [HOA_DON] AS [h]
LEFT JOIN [KHACH_HANG] AS [k] ON [h].[maKhachHang] = [k].[maKhachHang]
LEFT JOIN [NHAN_VIEN] AS [n] ON [h].[maNhanVien] = [n].[maNhanVien]
ORDER BY [h].[ngayDat] DESC
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai0], [t].[trangThai0], [t].[maNhanVien0], [t].[hoTen0], [t].[maVaiTro], [t].[matKhau0], [t].[tenDangNhap], [t].[trangThai1], [t].[maKMDonHang0], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t].[maChuongTrinh0], [t].[ngayBatDau], [t].[ngayKetThuc], [t].[tenChuongTrinh], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai], [t1].[maKMSP], [t1].[maMon], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon0], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai] AS [soDienThoai0], [k].[trangThai] AS [trangThai0], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen] AS [hoTen0], [n].[maVaiTro], [n].[matKhau] AS [matKhau0], [n].[tenDangNhap], [n].[trangThai] AS [trangThai1], [k0].[maKMDonHang] AS [maKMDonHang0], [k0].[giaTriDonToiThieu], [k0].[giamToiDa], [k0].[maChuongTrinh], [k0].[maVoucher], [k0].[phanTramGiam], [k0].[soLuongToiThieu], [k0].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
    FROM [HOA_DON] AS [h]
    LEFT JOIN [KHACH_HANG] AS [k] ON [h].[maKhachHang] = [k].[maKhachHang]
    LEFT JOIN [NHAN_VIEN] AS [n] ON [h].[maNhanVien] = [n].[maNhanVien]
    LEFT JOIN [KM_THEO_DON_HANG] AS [k0] ON [h].[maKMDonHang] = [k0].[maKMDonHang]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k0].[maChuongTrinh] = [c].[maChuongTrinh]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [MON_AN] AS [m] ON [c0].[maMon] = [m].[maMon]
) AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t].[maKhachHang0], [t].[maNhanVien0], [t].[maKMDonHang0], [t].[maChuongTrinh0], [t0].[maThanhToan], [t1].[maChiTiet]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai0], [t].[trangThai0], [t].[maNhanVien0], [t].[hoTen0], [t].[maVaiTro], [t].[matKhau0], [t].[tenDangNhap], [t].[trangThai1], [t].[maKMDonHang0], [t].[giaTriDonToiThieu], [t].[giamToiDa], [t].[maChuongTrinh], [t].[maVoucher], [t].[phanTramGiam], [t].[soLuongToiThieu], [t].[tienGiam], [t].[maChuongTrinh0], [t].[ngayBatDau], [t].[ngayKetThuc], [t].[tenChuongTrinh], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai], [t1].[maChiTiet], [t1].[donGiaGoc], [t1].[donGiaSauGiam], [t1].[giaVon], [t1].[maHoaDon], [t1].[maKMLoai], [t1].[maKMSP], [t1].[maMon], [t1].[soLuong], [t1].[tenMon], [t1].[thanhTien], [t1].[tienGiamMon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon0], [t1].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai] AS [soDienThoai0], [k].[trangThai] AS [trangThai0], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen] AS [hoTen0], [n].[maVaiTro], [n].[matKhau] AS [matKhau0], [n].[tenDangNhap], [n].[trangThai] AS [trangThai1], [k0].[maKMDonHang] AS [maKMDonHang0], [k0].[giaTriDonToiThieu], [k0].[giamToiDa], [k0].[maChuongTrinh], [k0].[maVoucher], [k0].[phanTramGiam], [k0].[soLuongToiThieu], [k0].[tienGiam], [c].[maChuongTrinh] AS [maChuongTrinh0], [c].[ngayBatDau], [c].[ngayKetThuc], [c].[tenChuongTrinh]
    FROM [HOA_DON] AS [h]
    LEFT JOIN [KHACH_HANG] AS [k] ON [h].[maKhachHang] = [k].[maKhachHang]
    LEFT JOIN [NHAN_VIEN] AS [n] ON [h].[maNhanVien] = [n].[maNhanVien]
    LEFT JOIN [KM_THEO_DON_HANG] AS [k0] ON [h].[maKMDonHang] = [k0].[maKMDonHang]
    LEFT JOIN [CHUONG_TRINH_KHUYEN_MAI] AS [c] ON [k0].[maChuongTrinh] = [c].[maChuongTrinh]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
LEFT JOIN (
    SELECT [c0].[maChiTiet], [c0].[donGiaGoc], [c0].[donGiaSauGiam], [c0].[giaVon], [c0].[maHoaDon], [c0].[maKMLoai], [c0].[maKMSP], [c0].[maMon], [c0].[soLuong], [c0].[tenMon], [c0].[thanhTien], [c0].[tienGiamMon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon] AS [tenMon0], [m].[trangThai]
    FROM [CHI_TIET_HOA_DON] AS [c0]
    LEFT JOIN [MON_AN] AS [m] ON [c0].[maMon] = [m].[maMon]
) AS [t1] ON [t].[maHoaDon] = [t1].[maHoaDon]
ORDER BY [t].[maHoaDon], [t].[maKhachHang0], [t].[maNhanVien0], [t].[maKMDonHang0], [t].[maChuongTrinh0], [t0].[maThanhToan], [t1].[maChiTiet]
;;
SELECT [l].[maLichSu] AS [MaLichSu], [l].[trangThai] AS [TrangThai], [l].[thoiGian] AS [ThoiGian], [l].[ghiChu] AS [GhiChu]
FROM [LICH_SU_TRANG_THAI] AS [l]
WHERE [l].[maHoaDon] = @__id_0
ORDER BY [l].[thoiGian] DESC
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p2, @p3, @p4, @p5, @p6);

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p2, @p3, @p4, @p5, @p6);

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p2, @p3, @p4, @p5, @p6);

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [ngayHoanTat] = @p0, [trangThai] = @p1
OUTPUT 1
WHERE [maHoaDon] = @p2;
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p3, @p4, @p5, @p6, @p7);
UPDATE [THANH_TOAN] SET [ngayThanhToan] = @p8, [trangThai] = @p9
OUTPUT 1
WHERE [maThanhToan] = @p10;

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__p_0
;;
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11),
(@p12, @p13, @p14, @p15, @p16, @p17, @p18, @p19, @p20, @p21),
(@p22, @p23, @p24, @p25, @p26, @p27, @p28, @p29, @p30, @p31),
(@p32, @p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40, @p41),
(@p42, @p43, @p44, @p45, @p46, @p47, @p48, @p49, @p50, @p51),
(@p52, @p53, @p54, @p55, @p56, @p57, @p58, @p59, @p60, @p61);
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p62, @p63, @p64, @p65, @p66);
UPDATE [THANH_TOAN] SET [trangThai] = @p67
OUTPUT 1
WHERE [maThanhToan] = @p68;

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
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
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__p_0
;;
SET NOCOUNT ON;
UPDATE [HOA_DON] SET [trangThai] = @p0
OUTPUT 1
WHERE [maHoaDon] = @p1;
INSERT INTO [LICH_SU_TRANG_THAI] ([maLichSu], [ghiChu], [maHoaDon], [thoiGian], [trangThai])
VALUES (@p2, @p3, @p4, @p5, @p6);
UPDATE [THANH_TOAN] SET [trangThai] = @p7
OUTPUT 1
WHERE [maThanhToan] = @p8;

;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [t].[maHoaDon], [t].[diaChiGiao], [t].[maKMDonHang], [t].[maKhachHang], [t].[maNhanVien], [t].[ngayDat], [t].[ngayHoanTat], [t].[soDienThoai], [t].[tenKhachHang], [t].[tienGiamVoucher], [t].[tongThanhToan], [t].[tongTienHang], [t].[trangThai], [t0].[maThanhToan], [t0].[maHoaDon], [t0].[ngayThanhToan], [t0].[phuongThuc], [t0].[soTien], [t0].[trangThai]
FROM (
    SELECT TOP(1) [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai]
    FROM [HOA_DON] AS [h]
    WHERE [h].[maHoaDon] = @__id_0
) AS [t]
LEFT JOIN [THANH_TOAN] AS [t0] ON [t].[maHoaDon] = [t0].[maHoaDon]
ORDER BY [t].[maHoaDon]
;;
SELECT [l].[maLichSu] AS [MaLichSu], [l].[trangThai] AS [TrangThai], [l].[thoiGian] AS [ThoiGian], [l].[ghiChu] AS [GhiChu]
FROM [LICH_SU_TRANG_THAI] AS [l]
WHERE [l].[maHoaDon] = @__id_0
ORDER BY [l].[thoiGian] DESC
