SELECT [k].[maKhaoSat] AS [MaKhaoSat], [k].[tieuDe] AS [TieuDe], [k].[trangThai] AS [TrangThai], [k].[ngayTao] AS [NgayTao], [k].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [NguoiTao], (
    SELECT COUNT(*)
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    WHERE [k].[maKhaoSat] = [c].[maKhaoSat]) AS [SoCauHoi], (
    SELECT COUNT(*)
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [k].[maKhaoSat] = [p].[maKhaoSat]) AS [SoNguoiTraLoi], (
    SELECT COUNT(*)
    FROM [DOI_TUONG_KHAO_SAT] AS [d]
    WHERE [k].[maKhaoSat] = [d].[maKhaoSat]) AS [SoDoiTuong]
FROM [KHAO_SAT] AS [k]
LEFT JOIN [NHAN_VIEN] AS [n] ON [k].[maNhanVien] = [n].[maNhanVien]
WHERE [k].[laSoThich] = CAST(0 AS bit)
ORDER BY [k].[ngayTao] DESC
;;
SELECT [k].[maKhaoSat] AS [MaKhaoSat], [k].[tieuDe] AS [TieuDe], [k].[trangThai] AS [TrangThai], [k].[ngayTao] AS [NgayTao], [k].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [NguoiTao], (
    SELECT COUNT(*)
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    WHERE [k].[maKhaoSat] = [c].[maKhaoSat]) AS [SoCauHoi], (
    SELECT COUNT(*)
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [k].[maKhaoSat] = [p].[maKhaoSat]) AS [SoNguoiTraLoi], (
    SELECT COUNT(*)
    FROM [DOI_TUONG_KHAO_SAT] AS [d]
    WHERE [k].[maKhaoSat] = [d].[maKhaoSat]) AS [SoDoiTuong]
FROM [KHAO_SAT] AS [k]
LEFT JOIN [NHAN_VIEN] AS [n] ON [k].[maNhanVien] = [n].[maNhanVien]
WHERE [k].[laSoThich] = CAST(0 AS bit) AND ([k].[maKhaoSat] LIKE @__s_0_rewritten ESCAPE '\' OR ([k].[tieuDe] IS NOT NULL AND [k].[tieuDe] LIKE @__s_0_rewritten_1 ESCAPE N'\')) AND [k].[trangThai] = @__tt_1
ORDER BY [k].[ngayTao] DESC
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t1].[maCauHoi], [t1].[chonNhieu], [t1].[loaiCauHoi], [t1].[maKhaoSat], [t1].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon], [t1].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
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
SELECT COUNT(*)
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0
;;
SELECT COUNT(*)
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maKhaoSat] = @__id_0
;;
SELECT DISTINCT [c].[maCauHoi]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c0] ON [c].[maCauHoi] = [c0].[maCauHoi]
WHERE [c0].[maCauHoi] IS NOT NULL AND [c0].[maKhaoSat] = @__id_0
;;
SELECT DISTINCT [c].[maTuyChon]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c0] ON [c].[maCauHoi] = [c0].[maCauHoi]
WHERE [c].[maTuyChon] IS NOT NULL AND [c0].[maCauHoi] IS NOT NULL AND [c0].[maKhaoSat] = @__id_0
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t1].[maCauHoi], [t1].[chonNhieu], [t1].[loaiCauHoi], [t1].[maKhaoSat], [t1].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon], [t1].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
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
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi]
;;
SELECT COUNT(*)
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0
;;
SELECT COUNT(*)
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maKhaoSat] = @__id_0
;;
SELECT [c].[maCauHoi] AS [MaCauHoi], [c].[maTuyChon] AS [MaTuyChon], [c].[maPhieuTraLoi] AS [MaPhieuTraLoi], [c].[noiDungTuDien] AS [NoiDungTuDien], [k].[hoTen] AS [TenKhachHang], [p].[ngayTraLoi] AS [NgayTraLoi]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [c].[maPhieuTraLoi] = [p].[maPhieuTraLoi]
LEFT JOIN [KHACH_HANG] AS [k] ON [p].[maKhachHang] = [k].[maKhachHang]
WHERE [p].[maPhieuTraLoi] IS NOT NULL AND [p].[maKhaoSat] = @__id_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHAO_SAT] AS [k]
        WHERE [k].[maKhaoSat] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [p].[maKhachHang]
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0 AND [p].[maKhachHang] IS NOT NULL
;;
SELECT [d].[maKhachHang] AS [MaKhachHang], [k].[hoTen] AS [HoTen], [k].[soDienThoai] AS [SoDienThoai], [d].[daHoanThanh] AS [DaHoanThanh]
FROM [DOI_TUONG_KHAO_SAT] AS [d]
LEFT JOIN [KHACH_HANG] AS [k] ON [d].[maKhachHang] = [k].[maKhachHang]
WHERE [d].[maKhaoSat] = @__id_0 AND [d].[maKhachHang] IS NOT NULL
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [KHAO_SAT] AS [k]
        WHERE [k].[maKhaoSat] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT DISTINCT [p].[maKhachHang]
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0 AND [p].[maKhachHang] IS NOT NULL
;;
SELECT TOP(1) [k].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
WHERE [k].[laSoThich] = CAST(1 AS bit)
;;
SELECT [p].[maKhachHang] AS [MaKhachHang], [c].[maTuyChon] AS [MaTuyChon], [c].[maCauHoi] AS [MaCauHoi]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [c].[maPhieuTraLoi] = [p].[maPhieuTraLoi]
LEFT JOIN [KHAO_SAT] AS [k] ON [p].[maKhaoSat] = [k].[maKhaoSat]
WHERE [c].[maTuyChon] IS NOT NULL AND [p].[maPhieuTraLoi] IS NOT NULL AND [p].[maKhachHang] IS NOT NULL AND [k].[maKhaoSat] IS NOT NULL AND [k].[laSoThich] = CAST(1 AS bit)
;;
SELECT [p].[maKhachHang], [p].[maPhieuTraLoi], [k].[maKhaoSat], [t].[maCauHoi]
FROM [PHIEU_TRA_LOI] AS [p]
LEFT JOIN [KHAO_SAT] AS [k] ON [p].[maKhaoSat] = [k].[maKhaoSat]
OUTER APPLY (
    SELECT DISTINCT [c].[maCauHoi]
    FROM [CAU_TRA_LOI] AS [c]
    WHERE [p].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
) AS [t]
WHERE [p].[maKhachHang] IS NOT NULL AND [k].[maKhaoSat] IS NOT NULL AND [k].[laSoThich] = CAST(1 AS bit)
ORDER BY [p].[maPhieuTraLoi], [k].[maKhaoSat]
;;
SELECT TOP(1) [k].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
WHERE [k].[laSoThich] = CAST(1 AS bit)
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[maNhanVien] = @__maNhanVien_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [k].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] LIKE 'KS%'
;;
SELECT [c].[maCauHoi]
FROM [CAU_HOI_KHAO_SAT] AS [c]
WHERE [c].[maCauHoi] LIKE 'CH%'
;;
SELECT [t].[maTuyChon]
FROM [TUY_CHON_CAU_HOI] AS [t]
WHERE [t].[maTuyChon] LIKE 'TC%'
;;
SET NOCOUNT ON;
INSERT INTO [KHAO_SAT] ([maKhaoSat], [maNhanVien], [ngayTao], [tieuDe], [trangThai])
OUTPUT INSERTED.[laSoThich]
VALUES (@p0, @p1, @p2, @p3, @p4);
MERGE [CAU_HOI_KHAO_SAT] USING (
VALUES (@p5, @p6, @p7, @p8, 0),
(@p9, @p10, @p11, @p12, 1)) AS i ([maCauHoi], [loaiCauHoi], [maKhaoSat], [noiDungCauHoi], _Position) ON 1=0
WHEN NOT MATCHED THEN
INSERT ([maCauHoi], [loaiCauHoi], [maKhaoSat], [noiDungCauHoi])
VALUES (i.[maCauHoi], i.[loaiCauHoi], i.[maKhaoSat], i.[noiDungCauHoi])
OUTPUT INSERTED.[chonNhieu], i._Position;
INSERT INTO [TUY_CHON_CAU_HOI] ([maTuyChon], [maCauHoi], [maMon], [noiDungTuyChon])
VALUES (@p13, @p14, @p15, @p16),
(@p17, @p18, @p19, @p20);

;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHAO_SAT] SET [tieuDe] = @p0
OUTPUT 1
WHERE [maKhaoSat] = @p1;

;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai], [k].[laSoThich] AS [LaSoThich]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__maKhaoSat_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__maKhaoSat_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [c].[maCauHoi]
FROM [CAU_HOI_KHAO_SAT] AS [c]
WHERE [c].[maCauHoi] LIKE 'CH%'
;;
SELECT [t].[maTuyChon]
FROM [TUY_CHON_CAU_HOI] AS [t]
WHERE [t].[maTuyChon] LIKE 'TC%'
;;
SET NOCOUNT ON;
INSERT INTO [CAU_HOI_KHAO_SAT] ([maCauHoi], [chonNhieu], [loaiCauHoi], [maKhaoSat], [noiDungCauHoi])
VALUES (@p0, @p1, @p2, @p3, @p4);
INSERT INTO [TUY_CHON_CAU_HOI] ([maTuyChon], [maCauHoi], [maMon], [noiDungTuyChon])
VALUES (@p5, @p6, @p7, @p8),
(@p9, @p10, @p11, @p12),
(@p13, @p14, @p15, @p16);

;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai], [k].[laSoThich] AS [LaSoThich]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__maKhaoSat_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__maKhaoSat_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t1].[maCauHoi], [t1].[chonNhieu], [t1].[loaiCauHoi], [t1].[maKhaoSat], [t1].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon], [t1].[maMon0], [t1].[donGia], [t1].[duongDanAnh], [t1].[maLoaiMon], [t1].[moTa], [t1].[tenMon], [t1].[trangThai]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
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
SELECT COUNT(*)
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0
;;
SELECT COUNT(*)
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maKhaoSat] = @__id_0
;;
SELECT DISTINCT [c].[maCauHoi]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c0] ON [c].[maCauHoi] = [c0].[maCauHoi]
WHERE [c0].[maCauHoi] IS NOT NULL AND [c0].[maKhaoSat] = @__id_0
;;
SELECT DISTINCT [c].[maTuyChon]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c0] ON [c].[maCauHoi] = [c0].[maCauHoi]
WHERE [c].[maTuyChon] IS NOT NULL AND [c0].[maCauHoi] IS NOT NULL AND [c0].[maKhaoSat] = @__id_0
;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT [t].[maCauHoi], [t].[chonNhieu], [t].[loaiCauHoi], [t].[maKhaoSat], [t].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    WHERE [c].[maCauHoi] = @__cauHoiId_0 AND [c].[maKhaoSat] = @__id_1
) AS [t]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t0] ON [t].[maCauHoi] = [t0].[maCauHoi]
ORDER BY [t].[maCauHoi]
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai], [k].[laSoThich] AS [LaSoThich]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__maKhaoSat_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [CAU_TRA_LOI] AS [c]
        WHERE [c].[maCauHoi] = @__cauHoiId_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai], [k].[laSoThich] AS [LaSoThich]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__maKhaoSat_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__maKhaoSat_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maTuyChon]
FROM [TUY_CHON_CAU_HOI] AS [t]
WHERE [t].[maTuyChon] LIKE 'TC%'
;;
SET NOCOUNT ON;
UPDATE [CAU_HOI_KHAO_SAT] SET [noiDungCauHoi] = @p0
OUTPUT 1
WHERE [maCauHoi] = @p1;
INSERT INTO [TUY_CHON_CAU_HOI] ([maTuyChon], [maCauHoi], [maMon], [noiDungTuyChon])
VALUES (@p2, @p3, @p4, @p5);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [CAU_HOI_KHAO_SAT] AS [c]
        WHERE [c].[maCauHoi] = @__cauHoiId_0 AND [c].[maKhaoSat] = @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [t].[maTuyChon], [t].[maCauHoi], [t].[maMon], [t].[noiDungTuyChon], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [TUY_CHON_CAU_HOI] AS [t]
LEFT JOIN [MON_AN] AS [m] ON [t].[maMon] = [m].[maMon]
WHERE [t].[maTuyChon] = @__tuyChonId_0 AND [t].[maCauHoi] = @__cauHoiId_1
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [CAU_HOI_KHAO_SAT] AS [c]
        WHERE [c].[maCauHoi] = @__cauHoiId_0 AND [c].[maKhaoSat] = @__id_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [t].[maTuyChon], [t].[maCauHoi], [t].[maMon], [t].[noiDungTuyChon], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [TUY_CHON_CAU_HOI] AS [t]
LEFT JOIN [MON_AN] AS [m] ON [t].[maMon] = [m].[maMon]
WHERE [t].[maTuyChon] = @__tuyChonId_0 AND [t].[maCauHoi] = @__cauHoiId_1
;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT [k].[maKhachHang]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] IN (
    SELECT [y].[value]
    FROM OPENJSON(@__yeuCau_0) WITH ([value] varchar(20) '$') AS [y]
)
;;
SELECT [p].[maKhachHang]
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhaoSat] = @__id_0 AND [p].[maKhachHang] IS NOT NULL
;;
SELECT [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maKhaoSat] = @__id_0
;;
SELECT [d].[maDoiTuong]
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maDoiTuong] LIKE 'DT%'
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [DOI_TUONG_KHAO_SAT] ([maDoiTuong], [daHoanThanh], [maKhachHang], [maKhaoSat])
VALUES (@p0, @p1, @p2, @p3),
(@p4, @p5, @p6, @p7);

;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [KHAO_SAT] SET [trangThai] = @p0
OUTPUT 1
WHERE [maKhaoSat] = @p1;

;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi]
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi]
;;
SELECT [t].[maCauHoi], [t].[chonNhieu], [t].[loaiCauHoi], [t].[maKhaoSat], [t].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    WHERE [c].[maCauHoi] = @__cauHoiId_0 AND [c].[maKhaoSat] = @__id_1
) AS [t]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t0] ON [t].[maCauHoi] = [t0].[maCauHoi]
ORDER BY [t].[maCauHoi]
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai], [k].[laSoThich] AS [LaSoThich]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__maKhaoSat_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [CAU_TRA_LOI] AS [c]
        WHERE [c].[maCauHoi] = @__cauHoiId_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET NOCOUNT ON;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p0;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p1;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p2;
DELETE FROM [CAU_HOI_KHAO_SAT]
OUTPUT 1
WHERE [maCauHoi] = @p3;

;;
SELECT [t].[maCauHoi], [t].[chonNhieu], [t].[loaiCauHoi], [t].[maKhaoSat], [t].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    WHERE [c].[maCauHoi] = @__cauHoiId_0 AND [c].[maKhaoSat] = @__id_1
) AS [t]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t0] ON [t].[maCauHoi] = [t0].[maCauHoi]
ORDER BY [t].[maCauHoi]
;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t].[maTuyChon], [t].[maCauHoi], [t].[maMon], [t].[noiDungTuyChon]
FROM [CAU_HOI_KHAO_SAT] AS [c]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t] ON [c].[maCauHoi] = [t].[maCauHoi]
WHERE [c].[maKhaoSat] = @__id_0
ORDER BY [c].[maCauHoi]
;;
SELECT [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM [DOI_TUONG_KHAO_SAT] AS [d]
WHERE [d].[maKhaoSat] = @__id_0
;;
SET NOCOUNT ON;
DELETE FROM [CAU_HOI_KHAO_SAT]
OUTPUT 1
WHERE [maCauHoi] = @p0;
DELETE FROM [DOI_TUONG_KHAO_SAT]
OUTPUT 1
WHERE [maDoiTuong] = @p1;
DELETE FROM [DOI_TUONG_KHAO_SAT]
OUTPUT 1
WHERE [maDoiTuong] = @p2;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p3;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p4;
DELETE FROM [TUY_CHON_CAU_HOI]
OUTPUT 1
WHERE [maTuyChon] = @p5;
DELETE FROM [CAU_HOI_KHAO_SAT]
OUTPUT 1
WHERE [maCauHoi] = @p6;
DELETE FROM [KHAO_SAT]
OUTPUT 1
WHERE [maKhaoSat] = @p7;

;;
SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] = @__p_0
