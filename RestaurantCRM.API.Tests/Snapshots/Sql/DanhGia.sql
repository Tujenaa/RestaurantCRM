SELECT [c].[maChiTietDanhGia], [c].[soSao], [c].[noiDung], [d].[ngayDanhGia], [d].[ngayCapNhat], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN [k].[hoTen]
    ELSE N'Khách ẩn danh'
END, [d].[maDanhGia], [k].[maKhachHang], [t0].[MaTraLoi], [t0].[NoiDung], [t0].[NgayGui], [t0].[NguoiTraLoi], [t0].[maNhanVien]
FROM [CHI_TIET_DANH_GIA] AS [c]
INNER JOIN [DANH_GIA] AS [d] ON [c].[maDanhGia] = [d].[maDanhGia]
LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
LEFT JOIN (
    SELECT [t].[maTraLoi] AS [MaTraLoi], [t].[noiDung] AS [NoiDung], [t].[ngayGui] AS [NgayGui], [n].[hoTen] AS [NguoiTraLoi], [n].[maNhanVien], [t].[maDanhGia]
    FROM [TRA_LOI_DANH_GIA] AS [t]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t].[maNhanVien] = [n].[maNhanVien]
) AS [t0] ON [d].[maDanhGia] = [t0].[maDanhGia]
WHERE [c].[maMon] = @__maMon_0 AND [d].[trangThai] = CAST(1 AS bit) AND ([c].[soSao] IS NOT NULL OR ([c].[noiDung] IS NOT NULL AND LTRIM(RTRIM([c].[noiDung])) <> N''))
ORDER BY [d].[ngayDanhGia] DESC, [c].[maChiTietDanhGia], [d].[maDanhGia], [k].[maKhachHang], [t0].[NgayGui], [t0].[MaTraLoi]
;;
SELECT [d].[maDanhGia], [d].[maMon], CASE
    WHEN [d].[maMon] IS NOT NULL AND [m].[maMon] IS NOT NULL THEN [m].[tenMon]
    WHEN [d].[maMon] IS NOT NULL THEN N'Món ăn Lẩu Phố'
    ELSE N'Đánh giá chung đơn hàng'
END, [d].[maHoaDon], [d].[soSao], [d].[noiDung], [d].[ngayDanhGia], [d].[ngayCapNhat], [d].[trangThai], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN [k].[hoTen]
    ELSE N'Khách hàng'
END, [m].[maMon], [k].[maKhachHang], [t0].[MaTraLoi], [t0].[NoiDung], [t0].[NgayGui], [t0].[NguoiTraLoi], [t0].[maNhanVien]
FROM [DANH_GIA] AS [d]
LEFT JOIN [MON_AN] AS [m] ON [d].[maMon] = [m].[maMon]
LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
LEFT JOIN (
    SELECT [t].[maTraLoi] AS [MaTraLoi], [t].[noiDung] AS [NoiDung], [t].[ngayGui] AS [NgayGui], [n].[hoTen] AS [NguoiTraLoi], [n].[maNhanVien], [t].[maDanhGia]
    FROM [TRA_LOI_DANH_GIA] AS [t]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t].[maNhanVien] = [n].[maNhanVien]
) AS [t0] ON [d].[maDanhGia] = [t0].[maDanhGia]
WHERE [d].[maKhachHang] = @__maKhachHang_0
ORDER BY [d].[ngayDanhGia] DESC, [d].[maDanhGia], [m].[maMon], [k].[maKhachHang], [t0].[NgayGui] DESC, [t0].[MaTraLoi]
;;
SELECT DISTINCT [d].[maHoaDon]
FROM [DANH_GIA] AS [d]
WHERE [d].[maKhachHang] = @__maKhachHang_0 AND [d].[maHoaDon] IS NOT NULL AND [d].[maHoaDon] NOT LIKE ''
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DANH_GIA] AS [d]
        WHERE [d].[maHoaDon] = @__maHoaDon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DANH_GIA] AS [d]
        WHERE [d].[maHoaDon] = @__maHoaDon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai0], [t0].[maChiTietDanhGia], [t0].[maDanhGia], [t0].[maMon], [t0].[noiDung], [t0].[soSao], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai], [t1].[maTraLoi], [t1].[maDanhGia], [t1].[maNhanVien], [t1].[ngayGui], [t1].[noiDung], [t1].[maNhanVien0], [t1].[hoTen], [t1].[maVaiTro], [t1].[matKhau], [t1].[tenDangNhap], [t1].[trangThai]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai] AS [trangThai0]
    FROM [DANH_GIA] AS [d]
    LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
    WHERE [d].[maHoaDon] = @__maHoaDon_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maDanhGia] = [t0].[maDanhGia]
LEFT JOIN (
    SELECT [t2].[maTraLoi], [t2].[maDanhGia], [t2].[maNhanVien], [t2].[ngayGui], [t2].[noiDung], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
    FROM [TRA_LOI_DANH_GIA] AS [t2]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t2].[maNhanVien] = [n].[maNhanVien]
) AS [t1] ON [t].[maDanhGia] = [t1].[maDanhGia]
ORDER BY [t].[maDanhGia], [t].[maKhachHang0], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[maTraLoi]
;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai0], [t0].[maChiTietDanhGia], [t0].[maDanhGia], [t0].[maMon], [t0].[noiDung], [t0].[soSao], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai], [t1].[maTraLoi], [t1].[maDanhGia], [t1].[maNhanVien], [t1].[ngayGui], [t1].[noiDung], [t1].[maNhanVien0], [t1].[hoTen], [t1].[maVaiTro], [t1].[matKhau], [t1].[tenDangNhap], [t1].[trangThai]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai] AS [trangThai0]
    FROM [DANH_GIA] AS [d]
    LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
    WHERE [d].[maHoaDon] = @__maHoaDon_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maDanhGia] = [t0].[maDanhGia]
LEFT JOIN (
    SELECT [t2].[maTraLoi], [t2].[maDanhGia], [t2].[maNhanVien], [t2].[ngayGui], [t2].[noiDung], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
    FROM [TRA_LOI_DANH_GIA] AS [t2]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t2].[maNhanVien] = [n].[maNhanVien]
) AS [t1] ON [t].[maDanhGia] = [t1].[maDanhGia]
ORDER BY [t].[maDanhGia], [t].[maKhachHang0], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[maTraLoi]
;;
SELECT TOP(1) [h].[maKhachHang] AS [MaKhachHang], [h].[trangThai] AS [TrangThai]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] = @__request_MaHoaDon_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DANH_GIA] AS [d]
        WHERE [d].[maHoaDon] = @__request_MaHoaDon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT DISTINCT [c].[maMon]
FROM [CHI_TIET_HOA_DON] AS [c]
WHERE [c].[maHoaDon] = @__maHoaDon_0 AND [c].[maMon] IS NOT NULL AND [c].[soLuong] > 0
;;
SET NOCOUNT ON;
INSERT INTO [DANH_GIA] ([maDanhGia], [daXuLy], [maHoaDon], [maKhachHang], [maMon], [ngayCapNhat], [ngayDanhGia], [noiDung], [soSao], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9);
INSERT INTO [CHI_TIET_DANH_GIA] ([maChiTietDanhGia], [maDanhGia], [maMon], [noiDung], [soSao])
VALUES (@p10, @p11, @p12, @p13, @p14),
(@p15, @p16, @p17, @p18, @p19),
(@p20, @p21, @p22, @p23, @p24),
(@p25, @p26, @p27, @p28, @p29),
(@p30, @p31, @p32, @p33, @p34);

;;
SELECT TOP(1) [h].[maKhachHang] AS [MaKhachHang], [h].[trangThai] AS [TrangThai]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] = @__request_MaHoaDon_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [DANH_GIA] AS [d]
        WHERE [d].[maHoaDon] = @__request_MaHoaDon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [h].[maKhachHang] AS [MaKhachHang], [h].[trangThai] AS [TrangThai]
FROM [HOA_DON] AS [h]
WHERE [h].[maHoaDon] = @__request_MaHoaDon_0
;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
    FROM [DANH_GIA] AS [d]
    WHERE [d].[maHoaDon] = @__request_MaHoaDon_0
) AS [t]
LEFT JOIN [CHI_TIET_DANH_GIA] AS [c] ON [t].[maDanhGia] = [c].[maDanhGia]
ORDER BY [t].[maDanhGia]
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT DISTINCT [c].[maMon]
FROM [CHI_TIET_HOA_DON] AS [c]
WHERE [c].[maHoaDon] = @__maHoaDon_0 AND [c].[maMon] IS NOT NULL AND [c].[soLuong] > 0
;;
SET NOCOUNT ON;
UPDATE [CHI_TIET_DANH_GIA] SET [noiDung] = @p0, [soSao] = @p1
OUTPUT 1
WHERE [maChiTietDanhGia] = @p2;
UPDATE [DANH_GIA] SET [ngayCapNhat] = @p3, [noiDung] = @p4, [soSao] = @p5
OUTPUT 1
WHERE [maDanhGia] = @p6;

;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
    FROM [DANH_GIA] AS [d]
    WHERE [d].[maHoaDon] = @__request_MaHoaDon_0
) AS [t]
LEFT JOIN [CHI_TIET_DANH_GIA] AS [c] ON [t].[maDanhGia] = [c].[maDanhGia]
ORDER BY [t].[maDanhGia]
;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai0], [t0].[maChiTietDanhGia], [t0].[maDanhGia], [t0].[maMon], [t0].[noiDung], [t0].[soSao], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai], [t1].[maTraLoi], [t1].[maDanhGia], [t1].[maNhanVien], [t1].[ngayGui], [t1].[noiDung], [t1].[maNhanVien0], [t1].[hoTen], [t1].[maVaiTro], [t1].[matKhau], [t1].[tenDangNhap], [t1].[trangThai]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai] AS [trangThai0]
    FROM [DANH_GIA] AS [d]
    LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
    WHERE [d].[maHoaDon] = @__maHoaDon_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maDanhGia] = [t0].[maDanhGia]
LEFT JOIN (
    SELECT [t2].[maTraLoi], [t2].[maDanhGia], [t2].[maNhanVien], [t2].[ngayGui], [t2].[noiDung], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
    FROM [TRA_LOI_DANH_GIA] AS [t2]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t2].[maNhanVien] = [n].[maNhanVien]
) AS [t1] ON [t].[maDanhGia] = [t1].[maDanhGia]
ORDER BY [t].[maDanhGia], [t].[maKhachHang0], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[maTraLoi]
;;
SELECT [d].[maDanhGia], [d].[maKhachHang], [d].[maHoaDon], [d].[maMon], [m].[tenMon], [d].[soSao], [d].[noiDung], [d].[ngayDanhGia], [d].[ngayCapNhat], [d].[trangThai], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN [k].[hoTen]
    ELSE N'Khách ẩn danh'
END, (
    SELECT COUNT(*)
    FROM [TRA_LOI_DANH_GIA] AS [t]
    WHERE [d].[maDanhGia] = [t].[maDanhGia]), [d].[daXuLy], CASE
    WHEN [d].[daXuLy] = CAST(1 AS bit) THEN N'Đã xử lý'
    ELSE N'Chưa xử lý'
END, [m].[maMon], [k].[maKhachHang], [t0].[MaMon], [t0].[TenMon], [t0].[SoSao], [t0].[NoiDung], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[MaTraLoi], [t1].[NoiDung], [t1].[NgayGui], [t1].[MaNhanVien], [t1].[NguoiTraLoi], [t1].[maNhanVien0]
FROM [DANH_GIA] AS [d]
LEFT JOIN [MON_AN] AS [m] ON [d].[maMon] = [m].[maMon]
LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
LEFT JOIN (
    SELECT [c].[maMon] AS [MaMon], [m0].[tenMon] AS [TenMon], [c].[soSao] AS [SoSao], [c].[noiDung] AS [NoiDung], [c].[maChiTietDanhGia], [m0].[maMon] AS [maMon0], CASE
        WHEN [c].[soSao] IS NULL THEN CAST(1 AS bit)
        ELSE CAST(0 AS bit)
    END AS [c], [c].[maDanhGia]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m0] ON [c].[maMon] = [m0].[maMon]
) AS [t0] ON [d].[maDanhGia] = [t0].[maDanhGia]
LEFT JOIN (
    SELECT [t2].[maTraLoi] AS [MaTraLoi], [t2].[noiDung] AS [NoiDung], [t2].[ngayGui] AS [NgayGui], [t2].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [NguoiTraLoi], [n].[maNhanVien] AS [maNhanVien0], [t2].[maDanhGia]
    FROM [TRA_LOI_DANH_GIA] AS [t2]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t2].[maNhanVien] = [n].[maNhanVien]
) AS [t1] ON [d].[maDanhGia] = [t1].[maDanhGia]
WHERE (([d].[noiDung] IS NOT NULL AND [d].[noiDung] NOT LIKE N'') OR [d].[maMon] IS NULL) AND [d].[trangThai] = CAST(1 AS bit)
ORDER BY [d].[ngayDanhGia] DESC, [d].[maDanhGia], [m].[maMon], [k].[maKhachHang], [t0].[c], [t0].[SoSao], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[NgayGui], [t1].[MaTraLoi]
;;
SELECT [d].[maDanhGia], [d].[maKhachHang], [d].[maHoaDon], [d].[maMon], [m].[tenMon], [d].[soSao], [d].[noiDung], [d].[ngayDanhGia], [d].[ngayCapNhat], [d].[trangThai], CASE
    WHEN [k].[maKhachHang] IS NOT NULL THEN [k].[hoTen]
    ELSE N'Khách ẩn danh'
END, (
    SELECT COUNT(*)
    FROM [TRA_LOI_DANH_GIA] AS [t0]
    WHERE [d].[maDanhGia] = [t0].[maDanhGia]), [d].[daXuLy], CASE
    WHEN [d].[daXuLy] = CAST(1 AS bit) THEN N'Đã xử lý'
    ELSE N'Chưa xử lý'
END, [k].[maKhachHang], [m].[maMon], [t1].[MaMon], [t1].[TenMon], [t1].[SoSao], [t1].[NoiDung], [t1].[maChiTietDanhGia], [t1].[maMon0], [t2].[MaTraLoi], [t2].[NoiDung], [t2].[NgayGui], [t2].[MaNhanVien], [t2].[NguoiTraLoi], [t2].[maNhanVien0]
FROM [DANH_GIA] AS [d]
LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
LEFT JOIN [MON_AN] AS [m] ON [d].[maMon] = [m].[maMon]
LEFT JOIN (
    SELECT [c].[maMon] AS [MaMon], [m0].[tenMon] AS [TenMon], [c].[soSao] AS [SoSao], [c].[noiDung] AS [NoiDung], [c].[maChiTietDanhGia], [m0].[maMon] AS [maMon0], CASE
        WHEN [c].[soSao] IS NULL THEN CAST(1 AS bit)
        ELSE CAST(0 AS bit)
    END AS [c], [c].[maDanhGia]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m0] ON [c].[maMon] = [m0].[maMon]
) AS [t1] ON [d].[maDanhGia] = [t1].[maDanhGia]
LEFT JOIN (
    SELECT [t3].[maTraLoi] AS [MaTraLoi], [t3].[noiDung] AS [NoiDung], [t3].[ngayGui] AS [NgayGui], [t3].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [NguoiTraLoi], [n].[maNhanVien] AS [maNhanVien0], [t3].[maDanhGia]
    FROM [TRA_LOI_DANH_GIA] AS [t3]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t3].[maNhanVien] = [n].[maNhanVien]
) AS [t2] ON [d].[maDanhGia] = [t2].[maDanhGia]
WHERE (([d].[noiDung] IS NOT NULL AND [d].[noiDung] NOT LIKE N'') OR [d].[maMon] IS NULL) AND [d].[trangThai] = CAST(1 AS bit) AND NOT EXISTS (
    SELECT 1
    FROM [TRA_LOI_DANH_GIA] AS [t]
    WHERE [d].[maDanhGia] = [t].[maDanhGia]) AND [d].[soSao] = @__soSao_0 AND ([d].[maDanhGia] LIKE @__s_1_rewritten ESCAPE '\' OR ([d].[noiDung] IS NOT NULL AND [d].[noiDung] LIKE @__s_1_rewritten_1 ESCAPE N'\') OR ([k].[maKhachHang] IS NOT NULL AND [k].[hoTen] IS NOT NULL AND [k].[hoTen] LIKE @__s_1_rewritten_2 ESCAPE N'\') OR ([m].[maMon] IS NOT NULL AND [m].[tenMon] IS NOT NULL AND [m].[tenMon] LIKE @__s_1_rewritten_3 ESCAPE N'\'))
ORDER BY [d].[ngayDanhGia] DESC, [d].[maDanhGia], [k].[maKhachHang], [m].[maMon], [t1].[c], [t1].[SoSao], [t1].[maChiTietDanhGia], [t1].[maMon0], [t2].[NgayGui], [t2].[MaTraLoi]
;;
SELECT [c].[maDanhGia] AS [MaDanhGia], [c].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon], [c].[soSao] AS [SoSao], [d].[soSao] AS [SoSaoDon], [c].[noiDung] AS [NoiDung], [d].[ngayDanhGia] AS [NgayDanhGia], [d].[trangThai] AS [HienThi]
FROM [CHI_TIET_DANH_GIA] AS [c]
INNER JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
INNER JOIN [DANH_GIA] AS [d] ON [c].[maDanhGia] = [d].[maDanhGia]
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [TRA_LOI_DANH_GIA] AS [t]
        WHERE [t].[maDanhGia] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [n].[trangThai] AS [TrangThai], [n].[maVaiTro] AS [MaVaiTro]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__maNhanVien_0
;;
SET NOCOUNT ON;
UPDATE [DANH_GIA] SET [daXuLy] = @p0
OUTPUT 1
WHERE [maDanhGia] = @p1;
INSERT INTO [TRA_LOI_DANH_GIA] ([maTraLoi], [maDanhGia], [maNhanVien], [ngayGui], [noiDung])
VALUES (@p2, @p3, @p4, @p5, @p6);

;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [TRA_LOI_DANH_GIA] AS [t]
        WHERE [t].[maDanhGia] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT [t].[maDanhGia], [t].[daXuLy], [t].[maHoaDon], [t].[maKhachHang], [t].[maMon], [t].[ngayCapNhat], [t].[ngayDanhGia], [t].[noiDung], [t].[soSao], [t].[trangThai], [t].[maKhachHang0], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai0], [t0].[maChiTietDanhGia], [t0].[maDanhGia], [t0].[maMon], [t0].[noiDung], [t0].[soSao], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai], [t1].[maTraLoi], [t1].[maDanhGia], [t1].[maNhanVien], [t1].[ngayGui], [t1].[noiDung], [t1].[maNhanVien0], [t1].[hoTen], [t1].[maVaiTro], [t1].[matKhau], [t1].[tenDangNhap], [t1].[trangThai]
FROM (
    SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [k].[maKhachHang] AS [maKhachHang0], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai] AS [trangThai0]
    FROM [DANH_GIA] AS [d]
    LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
    WHERE [d].[maHoaDon] = @__maHoaDon_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTietDanhGia], [c].[maDanhGia], [c].[maMon], [c].[noiDung], [c].[soSao], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [CHI_TIET_DANH_GIA] AS [c]
    INNER JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maDanhGia] = [t0].[maDanhGia]
LEFT JOIN (
    SELECT [t2].[maTraLoi], [t2].[maDanhGia], [t2].[maNhanVien], [t2].[ngayGui], [t2].[noiDung], [n].[maNhanVien] AS [maNhanVien0], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
    FROM [TRA_LOI_DANH_GIA] AS [t2]
    INNER JOIN [NHAN_VIEN] AS [n] ON [t2].[maNhanVien] = [n].[maNhanVien]
) AS [t1] ON [t].[maDanhGia] = [t1].[maDanhGia]
ORDER BY [t].[maDanhGia], [t].[maKhachHang0], [t0].[maChiTietDanhGia], [t0].[maMon0], [t1].[maTraLoi]
;;
SELECT TOP(1) [t].[maTraLoi], [t].[maDanhGia], [t].[maNhanVien], [t].[ngayGui], [t].[noiDung]
FROM [TRA_LOI_DANH_GIA] AS [t]
WHERE [t].[maTraLoi] = @__maTraLoi_0 AND [t].[maDanhGia] = @__id_1
;;
SELECT TOP(1) [n].[trangThai] AS [TrangThai], [n].[maVaiTro] AS [MaVaiTro]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__maNhanVien_0
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [TRA_LOI_DANH_GIA] SET [ngayGui] = @p0, [noiDung] = @p1
OUTPUT 1
WHERE [maTraLoi] = @p2;

;;
SELECT TOP(1) [t].[maTraLoi], [t].[maDanhGia], [t].[maNhanVien], [t].[ngayGui], [t].[noiDung]
FROM [TRA_LOI_DANH_GIA] AS [t]
WHERE [t].[maTraLoi] = @__maTraLoi_0 AND [t].[maDanhGia] = @__id_1
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [DANH_GIA] SET [trangThai] = @p0
OUTPUT 1
WHERE [maDanhGia] = @p1;

;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SELECT TOP(1) [t].[maTraLoi], [t].[maDanhGia], [t].[maNhanVien], [t].[ngayGui], [t].[noiDung]
FROM [TRA_LOI_DANH_GIA] AS [t]
WHERE [t].[maTraLoi] = @__maTraLoi_0 AND [t].[maDanhGia] = @__id_1
;;
SELECT TOP(1) [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai]
FROM [DANH_GIA] AS [d]
WHERE [d].[maDanhGia] = @__p_0
;;
SET NOCOUNT ON;
UPDATE [DANH_GIA] SET [daXuLy] = @p0
OUTPUT 1
WHERE [maDanhGia] = @p1;
DELETE FROM [TRA_LOI_DANH_GIA]
OUTPUT 1
WHERE [maTraLoi] = @p2;

;;
SELECT TOP(1) [t].[maTraLoi], [t].[maDanhGia], [t].[maNhanVien], [t].[ngayGui], [t].[noiDung]
FROM [TRA_LOI_DANH_GIA] AS [t]
WHERE [t].[maTraLoi] = @__maTraLoi_0 AND [t].[maDanhGia] = @__id_1
