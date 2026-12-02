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
SELECT [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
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
SELECT [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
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
SELECT [n].[maNguyenLieu], [n].[donViTinh], [n].[giaNhapGanNhat], [n].[giaVonBinhQuan], [n].[soLuongTon], [n].[tenNguyenLieu], [n].[tonToiThieu], [n].[trangThai]
FROM [NGUYEN_LIEU] AS [n]
WHERE [n].[maNguyenLieu] IN (
    SELECT [d].[value]
    FROM OPENJSON(@__dsMaNl_0) WITH ([value] varchar(20) '$') AS [d]
)
