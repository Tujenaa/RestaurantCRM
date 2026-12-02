SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[donViTinh] AS [DonViTinh], COALESCE([n].[soLuongTon], 0.0) AS [SoLuongTon], COALESCE([n].[giaNhapGanNhat], 0.0E0) AS [GiaNhapGanNhat], CASE
    WHEN [n].[giaVonBinhQuan] > 0.0E0 THEN [n].[giaVonBinhQuan]
    ELSE COALESCE([n].[giaNhapGanNhat], 0.0E0)
END AS [GiaVonBinhQuan], [n].[tonToiThieu] AS [TonToiThieu], COALESCE([n].[trangThai], N'Active') AS [TrangThai], CASE
    WHEN COALESCE([n].[soLuongTon], 0.0) <= 0.0 THEN N'HetHang'
    WHEN COALESCE([n].[soLuongTon], 0.0) <= [n].[tonToiThieu] THEN N'SapHet'
    ELSE N'DuHang'
END AS [CanhBao]
FROM [NGUYEN_LIEU] AS [n]
ORDER BY [n].[soLuongTon]
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], COALESCE([n].[soLuongTon], 0.0) AS [TonKho], COALESCE((
    SELECT TOP(1) COALESCE(SUM([l0].[soLuong]), 0.0)
    FROM [LICH_SU_KHO] AS [l0]
    GROUP BY [l0].[maNguyenLieu]
    HAVING [l0].[maNguyenLieu] = [n].[maNguyenLieu]), 0.0) AS [TongSoKho]
FROM [NGUYEN_LIEU] AS [n]
WHERE COALESCE([n].[soLuongTon], 0.0) <> COALESCE((
    SELECT TOP(1) COALESCE(SUM([l].[soLuong]), 0.0)
    FROM [LICH_SU_KHO] AS [l]
    GROUP BY [l].[maNguyenLieu]
    HAVING [l].[maNguyenLieu] = [n].[maNguyenLieu]), 0.0)
;;
SELECT TOP(1) [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[donViTinh] AS [DonViTinh], COALESCE([n].[soLuongTon], 0.0) AS [SoLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNguyenLieu_0
;;
SELECT [l].[maLichSu] AS [MaLichSu], [l].[thoiGian] AS [ThoiGian], [l].[loai] AS [Loai], [l].[soLuong] AS [SoLuong], [l].[tonSau] AS [TonSau], [l].[donGia] AS [DonGia], [l].[maChungTu] AS [MaChungTu], [l].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [TenNhanVien], [l].[ghiChu] AS [GhiChu]
FROM [LICH_SU_KHO] AS [l]
LEFT JOIN [NHAN_VIEN] AS [n] ON [l].[maNhanVien] = [n].[maNhanVien]
WHERE [l].[maNguyenLieu] = @__maNguyenLieu_0
ORDER BY [l].[thoiGian], [l].[maLichSu]
;;
SELECT TOP(1) [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[donViTinh] AS [DonViTinh], COALESCE([n].[soLuongTon], 0.0) AS [SoLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNguyenLieu_0
;;
SELECT [l].[maLichSu] AS [MaLichSu], [l].[thoiGian] AS [ThoiGian], [l].[loai] AS [Loai], [l].[soLuong] AS [SoLuong], [l].[tonSau] AS [TonSau], [l].[donGia] AS [DonGia], [l].[maChungTu] AS [MaChungTu], [l].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [TenNhanVien], [l].[ghiChu] AS [GhiChu]
FROM [LICH_SU_KHO] AS [l]
LEFT JOIN [NHAN_VIEN] AS [n] ON [l].[maNhanVien] = [n].[maNhanVien]
WHERE [l].[maNguyenLieu] = @__maNguyenLieu_0 AND [l].[thoiGian] >= @__tuNgay_Value_Date_1 AND [l].[thoiGian] < @__AddDays_2
ORDER BY [l].[thoiGian], [l].[maLichSu]
;;
SELECT TOP(1) [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[donViTinh] AS [DonViTinh], COALESCE([n].[soLuongTon], 0.0) AS [SoLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNguyenLieu_0
;;
SELECT [p].[maPhieuNhap] AS [MaPhieuNhap], [p].[maNhaCungCap] AS [MaNhaCungCap], [n].[tenNhaCungCap] AS [TenNhaCungCap], [p].[maNhanVien] AS [MaNhanVien], CASE
    WHEN [n0].[maNhanVien] IS NOT NULL THEN [n0].[hoTen]
    ELSE COALESCE([p].[maNhanVien], 'Không rõ')
END AS [TenNhanVien], [p].[ngayNhap] AS [NgayNhap], [p].[tongTien] AS [TongTien], [p].[ghiChu] AS [GhiChu]
FROM [PHIEU_NHAP_HANG] AS [p]
LEFT JOIN [NHA_CUNG_CAP] AS [n] ON [p].[maNhaCungCap] = [n].[maNhaCungCap]
LEFT JOIN [NHAN_VIEN] AS [n0] ON [p].[maNhanVien] = [n0].[maNhanVien]
ORDER BY [p].[ngayNhap] DESC
;;
SELECT [t].[maPhieuNhap], [t].[ghiChu], [t].[maNhaCungCap], [t].[maNhanVien], [t].[ngayNhap], [t].[tongTien], [t].[maNhaCungCap0], [t].[diaChi], [t].[email], [t].[soDienThoai], [t].[tenNhaCungCap], [t].[trangThai], [t].[maNhanVien0], [t].[hoTen], [t].[maVaiTro], [t].[matKhau], [t].[tenDangNhap], [t].[trangThai0], [t0].[maChiTiet], [t0].[donGiaNhap], [t0].[maNguyenLieu], [t0].[maPhieuNhap], [t0].[soLuong], [t0].[thanhTien], [t0].[maNguyenLieu0], [t0].[donViTinh], [t0].[giaNhapGanNhat], [t0].[giaVonBinhQuan], [t0].[soLuongTon], [t0].[tenNguyenLieu], [t0].[tonToiThieu], [t0].[trangThai]
FROM (
    SELECT TOP(1) [p].[maPhieuNhap], [p].[ghiChu], [p].[maNhaCungCap], [p].[maNhanVien], [p].[ngayNhap], [p].[tongTien], [n].[maNhaCungCap] AS [maNhaCungCap0], [n].[diaChi], [n].[email], [n].[soDienThoai], [n].[tenNhaCungCap], [n].[trangThai], [n0].[maNhanVien] AS [maNhanVien0], [n0].[hoTen], [n0].[maVaiTro], [n0].[matKhau], [n0].[tenDangNhap], [n0].[trangThai] AS [trangThai0]
    FROM [PHIEU_NHAP_HANG] AS [p]
    LEFT JOIN [NHA_CUNG_CAP] AS [n] ON [p].[maNhaCungCap] = [n].[maNhaCungCap]
    LEFT JOIN [NHAN_VIEN] AS [n0] ON [p].[maNhanVien] = [n0].[maNhanVien]
    WHERE [p].[maPhieuNhap] = @__id_0
) AS [t]
LEFT JOIN (
    SELECT [c].[maChiTiet], [c].[donGiaNhap], [c].[maNguyenLieu], [c].[maPhieuNhap], [c].[soLuong], [c].[thanhTien], [n1].[maNguyenLieu] AS [maNguyenLieu0], [n1].[donViTinh], [n1].[giaNhapGanNhat], [n1].[giaVonBinhQuan], [n1].[soLuongTon], [n1].[tenNguyenLieu], [n1].[tonToiThieu], [n1].[trangThai]
    FROM [CHI_TIET_PHIEU_NHAP] AS [c]
    LEFT JOIN [NGUYEN_LIEU] AS [n1] ON [c].[maNguyenLieu] = [n1].[maNguyenLieu]
) AS [t0] ON [t].[maPhieuNhap] = [t0].[maPhieuNhap]
ORDER BY [t].[maPhieuNhap], [t].[maNhaCungCap0], [t].[maNhanVien0], [t0].[maChiTiet]
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT [p].[maPhieuNhap]
FROM [PHIEU_NHAP_HANG] AS [p]
WHERE [p].[maPhieuNhap] LIKE @__prefix_0_rewritten ESCAPE '\'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [PHIEU_NHAP_HANG] AS [p]
        WHERE [p].[maPhieuNhap] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET NOCOUNT ON;
INSERT INTO [PHIEU_NHAP_HANG] ([maPhieuNhap], [ghiChu], [maNhaCungCap], [maNhanVien], [ngayNhap], [tongTien])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5);
INSERT INTO [CHI_TIET_PHIEU_NHAP] ([maChiTiet], [donGiaNhap], [maNguyenLieu], [maPhieuNhap], [soLuong], [thanhTien])
VALUES (@p6, @p7, @p8, @p9, @p10, @p11),
(@p12, @p13, @p14, @p15, @p16, @p17);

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
SET [n].[giaNhapGanNhat] = @__gn_3,
    [n].[giaVonBinhQuan] = @__gv_2,
    [n].[soLuongTon] = @__8__locals1_tonGhi_1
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
SET [n].[giaNhapGanNhat] = @__gn_3,
    [n].[giaVonBinhQuan] = @__gv_2,
    [n].[soLuongTon] = @__8__locals1_tonGhi_1
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__nl_Ma_0
;;
SELECT [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai], [t].[maDinhLuong], [t].[maMon], [t].[maNguyenLieu], [t].[soLuongCan], [t].[maNguyenLieu0], [t].[donViTinh], [t].[giaNhapGanNhat], [t].[giaVonBinhQuan], [t].[soLuongTon], [t].[tenNguyenLieu], [t].[tonToiThieu], [t].[trangThai]
FROM [MON_AN] AS [m]
LEFT JOIN (
    SELECT [d0].[maDinhLuong], [d0].[maMon], [d0].[maNguyenLieu], [d0].[soLuongCan], [n].[maNguyenLieu] AS [maNguyenLieu0], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
    FROM [DINH_LUONG] AS [d0]
    INNER JOIN [NGUYEN_LIEU] AS [n] ON [d0].[maNguyenLieu] = [n].[maNguyenLieu]
) AS [t] ON [m].[maMon] = [t].[maMon]
WHERE [m].[trangThai] = N'OutOfStock' AND EXISTS (
    SELECT 1
    FROM [DINH_LUONG] AS [d]
    WHERE [m].[maMon] = [d].[maMon] AND [d].[maNguyenLieu] IN (
        SELECT [m0].[value]
        FROM OPENJSON(@__maNlDaNhap_0) WITH ([value] varchar(20) '$') AS [m0]
    ))
ORDER BY [m].[maMon], [t].[maDinhLuong]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9),
(@p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18, @p19);

;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[tenNhaCungCap] AS [TenNhaCungCap], [n].[trangThai] AS [TrangThai]
FROM [NHA_CUNG_CAP] AS [n]
WHERE [n].[maNhaCungCap] = @__request_MaNhaCungCap_0
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[trangThai] AS [TrangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
;;
SELECT [p].[maPhieuNhap] AS [MaPhieuNhap], [p].[maNhaCungCap] AS [MaNhaCungCap], [n].[tenNhaCungCap] AS [TenNhaCungCap], [p].[maNhanVien] AS [MaNhanVien], CASE
    WHEN [n0].[maNhanVien] IS NOT NULL THEN [n0].[hoTen]
    ELSE COALESCE([p].[maNhanVien], 'Không rõ')
END AS [TenNhanVien], [p].[ngayNhap] AS [NgayNhap], [p].[tongTien] AS [TongTien], [p].[ghiChu] AS [GhiChu]
FROM [PHIEU_NHAP_HANG] AS [p]
LEFT JOIN [NHA_CUNG_CAP] AS [n] ON [p].[maNhaCungCap] = [n].[maNhaCungCap]
LEFT JOIN [NHAN_VIEN] AS [n0] ON [p].[maNhanVien] = [n0].[maNhanVien]
ORDER BY [p].[ngayNhap] DESC
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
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
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [LICH_SU_KHO] ([maLichSu], [donGia], [ghiChu], [loai], [maChungTu], [maNguyenLieu], [maNhanVien], [soLuong], [thoiGian], [tonSau])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9),
(@p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18, @p19);

;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
UPDATE [n]
SET [n].[soLuongTon] = [n].[soLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNl_0
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
;;
SELECT TOP(1) [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE ([n].[maNhanVien] = @__key_0 OR [n].[tenDangNhap] = @__key_0_1) AND [n].[trangThai] = N'Active'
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
SELECT TOP(1) [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], [n].[donViTinh] AS [DonViTinh], COALESCE([n].[soLuongTon], 0.0) AS [SoLuongTon]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] = @__maNguyenLieu_0
;;
SELECT [l].[maLichSu] AS [MaLichSu], [l].[thoiGian] AS [ThoiGian], [l].[loai] AS [Loai], [l].[soLuong] AS [SoLuong], [l].[tonSau] AS [TonSau], [l].[donGia] AS [DonGia], [l].[maChungTu] AS [MaChungTu], [l].[maNhanVien] AS [MaNhanVien], [n].[hoTen] AS [TenNhanVien], [l].[ghiChu] AS [GhiChu]
FROM [LICH_SU_KHO] AS [l]
LEFT JOIN [NHAN_VIEN] AS [n] ON [l].[maNhanVien] = [n].[maNhanVien]
WHERE [l].[maNguyenLieu] = @__maNguyenLieu_0
ORDER BY [l].[thoiGian], [l].[maLichSu]
;;
SELECT [n].[maNguyenLieu] AS [MaNguyenLieu], [n].[tenNguyenLieu] AS [TenNguyenLieu], COALESCE([n].[soLuongTon], 0.0) AS [TonKho], COALESCE((
    SELECT TOP(1) COALESCE(SUM([l0].[soLuong]), 0.0)
    FROM [LICH_SU_KHO] AS [l0]
    GROUP BY [l0].[maNguyenLieu]
    HAVING [l0].[maNguyenLieu] = [n].[maNguyenLieu]), 0.0) AS [TongSoKho]
FROM [NGUYEN_LIEU] AS [n]
WHERE COALESCE([n].[soLuongTon], 0.0) <> COALESCE((
    SELECT TOP(1) COALESCE(SUM([l].[soLuong]), 0.0)
    FROM [LICH_SU_KHO] AS [l]
    GROUP BY [l].[maNguyenLieu]
    HAVING [l].[maNguyenLieu] = [n].[maNguyenLieu]), 0.0)
