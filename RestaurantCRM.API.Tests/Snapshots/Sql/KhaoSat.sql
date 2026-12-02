SELECT [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai], [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c] ON [k].[maKhaoSat] = [c].[maKhaoSat]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [k].[maKhaoSat] = [d].[maKhaoSat]
WHERE [k].[laSoThich] = CAST(0 AS bit) AND [k].[trangThai] = N'Open'
ORDER BY [k].[ngayTao] DESC, [k].[maKhaoSat], [c].[maCauHoi]
;;
SELECT [p].[maKhaoSat]
FROM [PHIEU_TRA_LOI] AS [p]
WHERE [p].[maKhachHang] = @__maKhachHang_0
;;
SELECT [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai], [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM [KHAO_SAT] AS [k]
LEFT JOIN [CAU_HOI_KHAO_SAT] AS [c] ON [k].[maKhaoSat] = [c].[maKhaoSat]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [k].[maKhaoSat] = [d].[maKhaoSat]
WHERE [k].[laSoThich] = CAST(0 AS bit) AND [k].[trangThai] = N'Open'
ORDER BY [k].[ngayTao] DESC, [k].[maKhaoSat], [c].[maCauHoi]
;;
SELECT [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
FROM [PHIEU_TRA_LOI] AS [p]
LEFT JOIN [KHAO_SAT] AS [k] ON [p].[maKhaoSat] = [k].[maKhaoSat]
WHERE [p].[maKhachHang] = @__maKhachHang_0 AND NOT ([k].[maKhaoSat] IS NOT NULL AND [k].[laSoThich] = CAST(1 AS bit))
ORDER BY [p].[ngayTraLoi] DESC
;;
SELECT [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
FROM [KHAO_SAT] AS [k]
WHERE [k].[maKhaoSat] IN (
    SELECT [m].[value]
    FROM OPENJSON(@__maKs_0) WITH ([value] varchar(20) '$') AS [m]
)
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0 AND [k].[trangThai] = N'Open' AND [k].[laSoThich] = CAST(0 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi], [t0].[maTuyChon]
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0 AND [k].[trangThai] = N'Open' AND [k].[laSoThich] = CAST(0 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi], [t0].[maTuyChon]
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__id_0 AND [k].[trangThai] = N'Open' AND [k].[laSoThich] = CAST(0 AS bit)
) AS [t]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [t0].[maCauHoi], [t0].[maTuyChon]
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__request_MaKhaoSat_0 AND [k].[trangThai] = N'Open'
) AS [t]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [d].[maDoiTuong], [t0].[maCauHoi]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__request_MaKhaoSat_0 AND [p].[maKhachHang] = @__request_MaKhachHang_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__request_MaKhaoSat_0 AND [k].[trangThai] = N'Open'
) AS [t]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [d].[maDoiTuong], [t0].[maCauHoi]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__request_MaKhaoSat_0 AND [p].[maKhachHang] = @__request_MaKhachHang_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__request_MaKhaoSat_0 AND [k].[trangThai] = N'Open'
) AS [t]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [d].[maDoiTuong], [t0].[maCauHoi]
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT [t].[maKhaoSat], [t].[laSoThich], [t].[maNhanVien], [t].[ngayTao], [t].[tieuDe], [t].[trangThai], [d].[maDoiTuong], [d].[daHoanThanh], [d].[maKhachHang], [d].[maKhaoSat], [t0].[maCauHoi], [t0].[chonNhieu], [t0].[loaiCauHoi], [t0].[maKhaoSat], [t0].[noiDungCauHoi], [t0].[maTuyChon], [t0].[maCauHoi0], [t0].[maMon], [t0].[noiDungTuyChon]
FROM (
    SELECT TOP(1) [k].[maKhaoSat], [k].[laSoThich], [k].[maNhanVien], [k].[ngayTao], [k].[tieuDe], [k].[trangThai]
    FROM [KHAO_SAT] AS [k]
    WHERE [k].[maKhaoSat] = @__request_MaKhaoSat_0 AND [k].[trangThai] = N'Open'
) AS [t]
LEFT JOIN [DOI_TUONG_KHAO_SAT] AS [d] ON [t].[maKhaoSat] = [d].[maKhaoSat]
LEFT JOIN (
    SELECT [c].[maCauHoi], [c].[chonNhieu], [c].[loaiCauHoi], [c].[maKhaoSat], [c].[noiDungCauHoi], [t1].[maTuyChon], [t1].[maCauHoi] AS [maCauHoi0], [t1].[maMon], [t1].[noiDungTuyChon]
    FROM [CAU_HOI_KHAO_SAT] AS [c]
    LEFT JOIN [TUY_CHON_CAU_HOI] AS [t1] ON [c].[maCauHoi] = [t1].[maCauHoi]
) AS [t0] ON [t].[maKhaoSat] = [t0].[maKhaoSat]
ORDER BY [t].[maKhaoSat], [d].[maDoiTuong], [t0].[maCauHoi]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_TRA_LOI] AS [p]
        WHERE [p].[maKhaoSat] = @__request_MaKhaoSat_0 AND [p].[maKhachHang] = @__request_MaKhachHang_1) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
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
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [p].[maKhaoSat] = @__bo_MaKhaoSat_0 AND [p].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [CAU_TRA_LOI] AS [c] ON [t].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi]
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
SELECT DISTINCT [t].[maMon]
FROM [CAU_TRA_LOI] AS [c]
LEFT JOIN [TUY_CHON_CAU_HOI] AS [t] ON [c].[maTuyChon] = [t].[maTuyChon]
LEFT JOIN [PHIEU_TRA_LOI] AS [p] ON [c].[maPhieuTraLoi] = [p].[maPhieuTraLoi]
WHERE [c].[maCauHoi] = @__cauMon_MaCauHoi_0 AND [t].[maTuyChon] IS NOT NULL AND [t].[maMon] IS NOT NULL AND [p].[maPhieuTraLoi] IS NOT NULL AND [p].[maKhachHang] = @__maKhachHang_1
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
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
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [p].[maKhaoSat] = @__bo_MaKhaoSat_0 AND [p].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [CAU_TRA_LOI] AS [c] ON [t].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi]
;;
SET NOCOUNT ON;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p0;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p1;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p2;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p3;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p4;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p5;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p6;
UPDATE [PHIEU_TRA_LOI] SET [ngayTraLoi] = @p7
OUTPUT 1
WHERE [maPhieuTraLoi] = @p8;

;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [CAU_TRA_LOI] ([maCauTraLoi], [maCauHoi], [maPhieuTraLoi], [maTuyChon], [noiDungTuDien])
VALUES (@p0, @p1, @p2, @p3, @p4);

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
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
SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [MON_AN] AS [m]
WHERE [m].[maMon] = @__maMon_0
;;
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [p].[maKhaoSat] = @__bo_MaKhaoSat_0 AND [p].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [CAU_TRA_LOI] AS [c] ON [t].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi]
;;
SET NOCOUNT ON;
INSERT INTO [CAU_TRA_LOI] ([maCauTraLoi], [maCauHoi], [maPhieuTraLoi], [maTuyChon], [noiDungTuDien])
VALUES (@p0, @p1, @p2, @p3, @p4);
UPDATE [PHIEU_TRA_LOI] SET [ngayTraLoi] = @p5
OUTPUT 1
WHERE [maPhieuTraLoi] = @p6;

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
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
SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [MON_AN] AS [m]
WHERE [m].[maMon] = @__maMon_0
;;
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [p].[maKhaoSat] = @__bo_MaKhaoSat_0 AND [p].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [CAU_TRA_LOI] AS [c] ON [t].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi]
;;
SET NOCOUNT ON;
DELETE FROM [CAU_TRA_LOI]
OUTPUT 1
WHERE [maCauTraLoi] = @p0;
UPDATE [PHIEU_TRA_LOI] SET [ngayTraLoi] = @p1
OUTPUT 1
WHERE [maPhieuTraLoi] = @p2;

;;
SELECT TOP(1) [k].[trangThai] AS [TrangThai]
FROM [KHACH_HANG] AS [k]
WHERE [k].[maKhachHang] = @__maKhachHang_0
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
SELECT TOP(1) [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM [MON_AN] AS [m]
WHERE [m].[maMon] = @__maMon_0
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
SELECT [t].[maPhieuTraLoi], [t].[maKhachHang], [t].[maKhaoSat], [t].[ngayTraLoi], [c].[maCauTraLoi], [c].[maCauHoi], [c].[maPhieuTraLoi], [c].[maTuyChon], [c].[noiDungTuDien]
FROM (
    SELECT TOP(1) [p].[maPhieuTraLoi], [p].[maKhachHang], [p].[maKhaoSat], [p].[ngayTraLoi]
    FROM [PHIEU_TRA_LOI] AS [p]
    WHERE [p].[maKhaoSat] = @__bo_MaKhaoSat_0 AND [p].[maKhachHang] = @__maKhachHang_1
) AS [t]
LEFT JOIN [CAU_TRA_LOI] AS [c] ON [t].[maPhieuTraLoi] = [c].[maPhieuTraLoi]
ORDER BY [t].[maPhieuTraLoi]
