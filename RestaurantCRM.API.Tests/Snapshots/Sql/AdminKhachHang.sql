SELECT [k].[maKhachHang] AS [MaKhachHang], [k].[hoTen] AS [HoTen], [k].[soDienThoai] AS [SoDienThoai], [k].[email] AS [Email], [k].[ngaySinh] AS [NgaySinh], [k].[gioiTinh] AS [GioiTinh], [k].[diaChi] AS [DiaChi], [k].[trangThai] AS [TrangThai], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKhachHang] = [h].[maKhachHang]) AS [SoDonHang], COALESCE((
    SELECT COALESCE(SUM([h0].[tongThanhToan]), 0.0E0)
    FROM [HOA_DON] AS [h0]
    WHERE [k].[maKhachHang] = [h0].[maKhachHang] AND [h0].[trangThai] = N'Completed'), 0.0E0) AS [TongChiTieu]
FROM [KHACH_HANG] AS [k]
ORDER BY [k].[maKhachHang] DESC
;;
SELECT [k].[maKhachHang] AS [MaKhachHang], [k].[hoTen] AS [HoTen], [k].[soDienThoai] AS [SoDienThoai], [k].[email] AS [Email], [k].[ngaySinh] AS [NgaySinh], [k].[gioiTinh] AS [GioiTinh], [k].[diaChi] AS [DiaChi], [k].[trangThai] AS [TrangThai], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKhachHang] = [h].[maKhachHang]) AS [SoDonHang], COALESCE((
    SELECT COALESCE(SUM([h0].[tongThanhToan]), 0.0E0)
    FROM [HOA_DON] AS [h0]
    WHERE [k].[maKhachHang] = [h0].[maKhachHang] AND [h0].[trangThai] = N'Completed'), 0.0E0) AS [TongChiTieu]
FROM [KHACH_HANG] AS [k]
WHERE ([k].[maKhachHang] LIKE @__s_0_rewritten ESCAPE '\' OR ([k].[hoTen] IS NOT NULL AND [k].[hoTen] LIKE @__s_0_rewritten_1 ESCAPE N'\') OR ([k].[soDienThoai] IS NOT NULL AND [k].[soDienThoai] LIKE @__s_0_rewritten_2 ESCAPE '\') OR ([k].[email] IS NOT NULL AND [k].[email] LIKE @__s_0_rewritten_1 ESCAPE N'\')) AND [k].[trangThai] = @__tt_1
ORDER BY [k].[maKhachHang] DESC
;;
SELECT TOP(1) [k].[maKhachHang], [k].[hoTen], [k].[soDienThoai], [k].[email], [k].[ngaySinh], [k].[gioiTinh], [k].[diaChi], [k].[trangThai], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKhachHang] = [h].[maKhachHang]), COALESCE((
    SELECT COALESCE(SUM([h0].[tongThanhToan]), 0.0E0)
    FROM [HOA_DON] AS [h0]
    WHERE [k].[maKhachHang] = [h0].[maKhachHang] AND [h0].[trangThai] = N'Completed'), 0.0E0), (
    SELECT COUNT(*)
    FROM [DANH_GIA] AS [d]
    WHERE [k].[maKhachHang] = [d].[maKhachHang]), (
    SELECT COUNT(*)
    FROM [PHIEU_TRA_LOI] AS [p]
    LEFT JOIN [KHAO_SAT] AS [k0] ON [p].[maKhaoSat] = [k0].[maKhaoSat]
    WHERE [k].[maKhachHang] = [p].[maKhachHang] AND NOT ([k0].[maKhaoSat] IS NOT NULL AND [k0].[laSoThich] = CAST(1 AS bit)))
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__id_0
ORDER BY [k].[maKhachHang]
;;
SELECT [t0].[MaDanhGia], [t0].[MaMon], [t0].[TenMon], [t0].[SoSao], [t0].[NoiDung], [t0].[NgayDanhGia], [t0].[NgayCapNhat], [t0].[HienThi], [t].[maKhachHang]
FROM (
    SELECT TOP(1) [k].[maKhachHang]
    FROM [KHACH_HANG] AS [k]
    WHERE [k].[maKhachHang] = @__id_0
) AS [t]
INNER JOIN (
    SELECT [d].[maDanhGia] AS [MaDanhGia], [d].[maMon] AS [MaMon], [m].[tenMon] AS [TenMon], [d].[soSao] AS [SoSao], [d].[noiDung] AS [NoiDung], [d].[ngayDanhGia] AS [NgayDanhGia], [d].[ngayCapNhat] AS [NgayCapNhat], [d].[trangThai] AS [HienThi], COALESCE([d].[ngayCapNhat], [d].[ngayDanhGia]) AS [c], [d].[maKhachHang]
    FROM [DANH_GIA] AS [d]
    LEFT JOIN [MON_AN] AS [m] ON [d].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maKhachHang] = [t0].[maKhachHang]
ORDER BY [t].[maKhachHang], [t0].[c] DESC
;;
SELECT [t0].[MaPhieuTraLoi], [t0].[MaKhaoSat], [t0].[TenKhaoSat], [t0].[NgayTraLoi], [t].[maKhachHang]
FROM (
    SELECT TOP(1) [k].[maKhachHang]
    FROM [KHACH_HANG] AS [k]
    WHERE [k].[maKhachHang] = @__id_0
) AS [t]
INNER JOIN (
    SELECT [p].[maPhieuTraLoi] AS [MaPhieuTraLoi], [p].[maKhaoSat] AS [MaKhaoSat], [k0].[tieuDe] AS [TenKhaoSat], [p].[ngayTraLoi] AS [NgayTraLoi], [p].[maKhachHang]
    FROM [PHIEU_TRA_LOI] AS [p]
    LEFT JOIN [KHAO_SAT] AS [k0] ON [p].[maKhaoSat] = [k0].[maKhaoSat]
    WHERE NOT ([k0].[maKhaoSat] IS NOT NULL AND [k0].[laSoThich] = CAST(1 AS bit))
) AS [t0] ON [t].[maKhachHang] = [t0].[maKhachHang]
ORDER BY [t].[maKhachHang], [t0].[NgayTraLoi] DESC
;;
SELECT [h].[maHoaDon] AS [MaHoaDon], [h].[ngayDat] AS [NgayDat], [h].[tongThanhToan] AS [TongTien], [h].[trangThai] AS [TrangThai], [t].[maKhachHang]
FROM (
    SELECT TOP(1) [k].[maKhachHang]
    FROM [KHACH_HANG] AS [k]
    WHERE [k].[maKhachHang] = @__id_0
) AS [t]
INNER JOIN [HOA_DON] AS [h] ON [t].[maKhachHang] = [h].[maKhachHang]
ORDER BY [t].[maKhachHang], [h].[ngayDat] DESC
;;
SELECT [c].[maHoaDon] AS [MaHoaDon], [c].[maMon] AS [MaMon], CASE
    WHEN [m].[maMon] IS NOT NULL THEN [m].[tenMon]
    ELSE [c].[tenMon]
END AS [TenMon], CASE
    WHEN [m].[maMon] IS NOT NULL AND [l].[maLoaiMon] IS NOT NULL THEN [l].[tenLoaiMon]
    ELSE NULL
END AS [TenLoaiMon], COALESCE([c].[soLuong], 0) AS [SoLuong], COALESCE([h].[ngayHoanTat], [h].[ngayDat]) AS [Ngay]
FROM [CHI_TIET_HOA_DON] AS [c]
LEFT JOIN [HOA_DON] AS [h] ON [c].[maHoaDon] = [h].[maHoaDon]
LEFT JOIN [MON_AN] AS [m] ON [c].[maMon] = [m].[maMon]
LEFT JOIN [LOAI_MON] AS [l] ON [m].[maLoaiMon] = [l].[maLoaiMon]
WHERE [h].[maHoaDon] IS NOT NULL AND [h].[maKhachHang] = @__id_0 AND [h].[trangThai] = N'Completed' AND [c].[soLuong] > 0 AND [c].[maMon] IS NOT NULL
;;
SELECT COUNT(*)
FROM [HOA_DON] AS [h]
WHERE [h].[maKhachHang] = @__id_0 AND [h].[trangThai] = N'Completed'
;;
SELECT [t].[maMon]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [c].[maPhieuTraLoi] = [p].[maPhieuTraLoi]
LEFT JOIN [KHAO_SAT] AS [k] ON [p].[maKhaoSat] = [k].[maKhaoSat]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t] ON [c].[maTuyChon] = [t].[maTuyChon]
WHERE [p].[maPhieuTraLoi] IS NOT NULL AND [p].[maKhachHang] = @__id_0 AND [k].[maKhaoSat] IS NOT NULL AND [k].[laSoThich] = CAST(1 AS bit) AND [t].[maTuyChon] IS NOT NULL AND [t].[maMon] IS NOT NULL
;;
SELECT TOP(1) [k].[maKhachHang], [k].[hoTen], [k].[soDienThoai], [k].[email], [k].[ngaySinh], [k].[gioiTinh], [k].[diaChi], [k].[trangThai], (
    SELECT COUNT(*)
    FROM [HOA_DON] AS [h]
    WHERE [k].[maKhachHang] = [h].[maKhachHang]), COALESCE((
    SELECT COALESCE(SUM([h0].[tongThanhToan]), 0.0E0)
    FROM [HOA_DON] AS [h0]
    WHERE [k].[maKhachHang] = [h0].[maKhachHang] AND [h0].[trangThai] = N'Completed'), 0.0E0), (
    SELECT COUNT(*)
    FROM [DANH_GIA] AS [d]
    WHERE [k].[maKhachHang] = [d].[maKhachHang]), (
    SELECT COUNT(*)
    FROM [PHIEU_TRA_LOI] AS [p]
    LEFT JOIN [KHAO_SAT] AS [k0] ON [p].[maKhaoSat] = [k0].[maKhaoSat]
    WHERE [k].[maKhachHang] = [p].[maKhachHang] AND NOT ([k0].[maKhaoSat] IS NOT NULL AND [k0].[laSoThich] = CAST(1 AS bit)))
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__id_0
ORDER BY [k].[maKhachHang]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[maKhachHang] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [t].[maKhaoSat0], [t0].[maCauTraLoi], [t0].[maCauHoi], [t0].[maPhieuTraLoi], [t0].[maTuyChon], [t0].[noiDungTuDien], [t0].[maCauHoi0], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon0], [t0].[maCauHoi1], [t0].[maMon], [t0].[noiDungTuyChon], [t0].[maMon0], [t0].[donGia], [t0].[duongDanAnh], [t0].[maLoaiMon], [t0].[moTa], [t0].[tenMon], [t0].[trangThai]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi], [k].[maKhaoSat] AS [maKhaoSat0]
    FROM [PHIEU_TRA_LOI] AS [p]
    LEFT JOIN [KHAO_SAT] AS [k] ON [p].[maKhaoSat] = [k].[maKhaoSat]
    WHERE [p].[maKhachHang] = @__id_0 AND [k].[maKhaoSat] IS NOT NULL AND [k].[laSoThich] = CAST(1 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien], [c0].[maCauHoi] AS [maCauHoi0], [c0].[chonNhieu], [c0].[loaiCauHoi], [c0].[maKhaoSat], [c0].[noiDungCauHoi], [t1].[maTuyChon] AS [maTuyChon0], [t1].[maCauHoi] AS [maCauHoi1], [t1].[maMon], [t1].[noiDungTuyChon], [m].[maMon] AS [maMon0], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
    FROM [CAU_TRA_LOI] AS [c]
    LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c0] ON [c].[maCauHoi] = [c0].[maCauHoi]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maTuyChon] = [t1].[maTuyChon]
    LEFT JOIN [MON_AN] AS [m] ON [t1].[maMon] = [m].[maMon]
) AS [t0] ON [t].[maPhieuTraLoi] = [t0].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi], [t].[maKhaoSat0], [t0].[maCauTraLoi], [t0].[maCauHoi0], [t0].[maTuyChon0]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[email] = @__email_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__sdt_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [k].[maKhachHang]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] LIKE 'KH%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[maKhachHang] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [KHACH_HANG] ([maKhachHang], [diaChi], [email], [gioiTinh], [hoTen], [matKhau], [ngaySinh], [soDienThoai], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__sdt_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[email] = @__email_0 AND [k].[maKhachHang] <> @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHACH_HANG] AS [k]
        WHERE [k].[soDienThoai] = @__sdt_0 AND [k].[maKhachHang] <> @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [diaChi] = @p0, [gioiTinh] = @p1, [ngaySinh] = @p2
OUTPUT 1
WHERE [maKhachHang] = @p3;

;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [trangThai] = @p0
OUTPUT 1
WHERE [maKhachHang] = @p1;

;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [matKhau] = @p0
OUTPUT 1
WHERE [maKhachHang] = @p1;

;;
SELECT [t].[maKhachHang], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi], [d0].[maDoiTuong], [d0].[daHoanThanh], [d0].[maKhachHang], [d0].[maKhaoSat]
FROM (
    SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
    FROM [KHACH_HANG] AS [k]
    WHERE [k].[maKhachHang] = @__id_0
) AS [t]
LEFT JOIN [HOA_DON] AS [h] ON [t].[maKhachHang] = [h].[maKhachHang]
LEFT JOIN [DANH_GIA] AS [d] ON [t].[maKhachHang] = [d].[maKhachHang]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [t].[maKhachHang] = [p].[maKhachHang]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d0] ON [t].[maKhachHang] = [d0].[maKhachHang]
ORDER BY [t].[maKhachHang], [h].[maHoaDon], [d].[maDanhGia], [p].[maPhieuTraLoi]
;;
SELECT TOP(1) [k].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
WHERE [k].[laSoThich] = CAST(1 AS bit)
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHACH_HANG] SET [trangThai] = @p0
OUTPUT 1
WHERE [maKhachHang] = @p1;

;;
SELECT [t].[maKhachHang], [t].[diaChi], [t].[email], [t].[gioiTinh], [t].[hoTen], [t].[matKhau], [t].[ngaySinh], [t].[soDienThoai], [t].[trangThai], [h].[maHoaDon], [h].[diaChiGiao], [h].[maKMDonHang], [h].[maKhachHang], [h].[maNhanVien], [h].[ngayDat], [h].[ngayHoanTat], [h].[soDienThoai], [h].[tenKhachHang], [h].[tienGiamVoucher], [h].[tongThanhToan], [h].[tongTienHang], [h].[trangThai], [d].[maDanhGia], [d].[daXuLy], [d].[maHoaDon], [d].[maKhachHang], [d].[maMon], [d].[ngayCapNhat], [d].[ngayDanhGia], [d].[noiDung], [d].[soSao], [d].[trangThai], [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi], [d0].[maDoiTuong], [d0].[daHoanThanh], [d0].[maKhachHang], [d0].[maKhaoSat]
FROM (
    SELECT TOP(1) [k].[maKhachHang], [k].[diaChi], [k].[email], [k].[gioiTinh], [k].[hoTen], [k].[matKhau], [k].[ngaySinh], [k].[soDienThoai], [k].[trangThai]
    FROM [KHACH_HANG] AS [k]
    WHERE [k].[maKhachHang] = @__id_0
) AS [t]
LEFT JOIN [HOA_DON] AS [h] ON [t].[maKhachHang] = [h].[maKhachHang]
LEFT JOIN [DANH_GIA] AS [d] ON [t].[maKhachHang] = [d].[maKhachHang]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [t].[maKhachHang] = [p].[maKhachHang]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d0] ON [t].[maKhachHang] = [d0].[maKhachHang]
ORDER BY [t].[maKhachHang], [h].[maHoaDon], [d].[maDanhGia], [p].[maPhieuTraLoi]
