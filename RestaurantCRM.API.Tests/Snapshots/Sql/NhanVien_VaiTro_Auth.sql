SELECT [t].[maNhanVien], [t].[hoTen], [t].[maVaiTro], [t].[matKhau], [t].[tenDangNhap], [t].[trangThai], [t].[maVaiTro0], [t].[moTa], [t].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro] AS [maVaiTro0], [v].[moTa], [v].[tenVaiTro]
    FROM [NHAN_VIEN] AS [n]
    LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
    WHERE [n].[tenDangNhap] = @__request_TenDangNhap_0
) AS [t]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro0] = [v0].[maVaiTro]
ORDER BY [t].[maNhanVien], [t].[maVaiTro0], [v0].[maVaiTro]
;;
SELECT [t].[maNhanVien], [t].[hoTen], [t].[maVaiTro], [t].[matKhau], [t].[tenDangNhap], [t].[trangThai], [t].[maVaiTro0], [t].[moTa], [t].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro] AS [maVaiTro0], [v].[moTa], [v].[tenVaiTro]
    FROM [NHAN_VIEN] AS [n]
    LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
    WHERE [n].[tenDangNhap] = @__request_TenDangNhap_0
) AS [t]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro0] = [v0].[maVaiTro]
ORDER BY [t].[maNhanVien], [t].[maVaiTro0], [v0].[maVaiTro]
;;
SELECT [t].[maNhanVien], [t].[hoTen], [t].[maVaiTro], [t].[matKhau], [t].[tenDangNhap], [t].[trangThai], [t].[maVaiTro0], [t].[moTa], [t].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro] AS [maVaiTro0], [v].[moTa], [v].[tenVaiTro]
    FROM [NHAN_VIEN] AS [n]
    LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
    WHERE [n].[tenDangNhap] = @__request_TenDangNhap_0
) AS [t]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro0] = [v0].[maVaiTro]
ORDER BY [t].[maNhanVien], [t].[maVaiTro0], [v0].[maVaiTro]
;;
SELECT [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM [NHAN_VIEN] AS [n]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [v].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [n].[maNhanVien] DESC, [v].[maVaiTro], [v0].[maVaiTro]
;;
SELECT [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM [NHAN_VIEN] AS [n]
LEFT JOIN [VAI_TRO] AS [v] ON [n].[maVaiTro] = [v].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [v].[maVaiTro] = [v0].[maVaiTro]
WHERE (LOWER([n].[maNhanVien]) LIKE @__s_0_rewritten ESCAPE '\' OR ([n].[hoTen] IS NOT NULL AND LOWER([n].[hoTen]) LIKE @__s_0_rewritten_1 ESCAPE N'\') OR ([n].[tenDangNhap] IS NOT NULL AND LOWER([n].[tenDangNhap]) LIKE @__s_0_rewritten_2 ESCAPE N'\')) AND [n].[maVaiTro] = @__maVaiTro_1 AND [n].[trangThai] = @__trangThai_2
ORDER BY [n].[maNhanVien] DESC, [v].[maVaiTro], [v0].[maVaiTro]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[tenDangNhap] IS NOT NULL AND LOWER([n].[tenDangNhap]) = @__username_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] LIKE 'NV%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[maNhanVien] = @__maNV_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [NHAN_VIEN] ([maNhanVien], [hoTen], [maVaiTro], [matKhau], [tenDangNhap], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[tenDangNhap] IS NOT NULL AND LOWER([n].[tenDangNhap]) = @__username_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[tenDangNhap] IS NOT NULL AND LOWER([n].[tenDangNhap]) = @__username_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [n].[maNhanVien]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] LIKE 'NV%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [NHAN_VIEN] AS [n]
        WHERE [n].[maNhanVien] = @__maNV_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [NHAN_VIEN] ([maNhanVien], [hoTen], [maVaiTro], [matKhau], [tenDangNhap], [trangThai])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5);

;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHAN_VIEN] SET [hoTen] = @p0, [maVaiTro] = @p1, [matKhau] = @p2, [tenDangNhap] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maNhanVien] = @p5;

;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHAN_VIEN] SET [hoTen] = @p0, [maVaiTro] = @p1, [matKhau] = @p2, [tenDangNhap] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maNhanVien] = @p5;

;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [NHAN_VIEN] SET [hoTen] = @p0, [maVaiTro] = @p1, [matKhau] = @p2, [tenDangNhap] = @p3, [trangThai] = @p4
OUTPUT 1
WHERE [maNhanVien] = @p5;

;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SELECT TOP(1) [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai]
FROM [NHAN_VIEN] AS [n]
WHERE [n].[maNhanVien] = @__id_0
;;
SELECT [q].[maQuyen], [q].[moTa], [q].[nhomQuyen], [q].[tenQuyen]
FROM [QUYEN] AS [q]
ORDER BY [q].[nhomQuyen], [q].[maQuyen]
;;
SELECT [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM [VAI_TRO] AS [v]
LEFT JOIN [NHAN_VIEN] AS [n] ON [v].[maVaiTro] = [n].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [v].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [v].[maVaiTro], [n].[maNhanVien], [v0].[maVaiTro]
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [VAI_TRO] AS [v]
        WHERE [v].[maVaiTro] = @__ma_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET NOCOUNT ON;
INSERT INTO [VAI_TRO] ([maVaiTro], [moTa], [tenVaiTro])
VALUES (@p0, @p1, @p2);
INSERT INTO [VAI_TRO_QUYEN] ([maQuyen], [maVaiTro], [ngayTao])
VALUES (@p3, @p4, @p5);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [VAI_TRO] AS [v]
        WHERE [v].[maVaiTro] = @__ma_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET NOCOUNT ON;
INSERT INTO [VAI_TRO] ([maVaiTro], [moTa], [tenVaiTro])
VALUES (@p0, @p1, @p2);
INSERT INTO [VAI_TRO_QUYEN] ([maQuyen], [maVaiTro], [ngayTao])
VALUES (@p3, @p4, @p5),
(@p6, @p7, @p8);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [VAI_TRO] AS [v]
        WHERE [v].[maVaiTro] = @__ma_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maVaiTro], [t].[moTa], [t].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
    FROM [VAI_TRO] AS [v]
    WHERE [v].[maVaiTro] = @__id_0
) AS [t]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [t].[maVaiTro], [v0].[maVaiTro]
;;
SET NOCOUNT ON;
UPDATE [VAI_TRO] SET [moTa] = @p0, [tenVaiTro] = @p1
OUTPUT 1
WHERE [maVaiTro] = @p2;
DELETE FROM [VAI_TRO_QUYEN]
OUTPUT 1
WHERE [maQuyen] = @p3 AND [maVaiTro] = @p4;
DELETE FROM [VAI_TRO_QUYEN]
OUTPUT 1
WHERE [maQuyen] = @p5 AND [maVaiTro] = @p6;

;;
SELECT [t].[maVaiTro], [t].[moTa], [t].[tenVaiTro], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
    FROM [VAI_TRO] AS [v]
    WHERE [v].[maVaiTro] = @__id_0
) AS [t]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [t].[maVaiTro], [v0].[maVaiTro]
;;
SELECT [t].[maVaiTro], [t].[moTa], [t].[tenVaiTro], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
    FROM [VAI_TRO] AS [v]
    WHERE [v].[maVaiTro] = @__id_0
) AS [t]
LEFT JOIN [NHAN_VIEN] AS [n] ON [t].[maVaiTro] = [n].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [t].[maVaiTro], [n].[maNhanVien], [v0].[maVaiTro]
;;
SELECT [t].[maVaiTro], [t].[moTa], [t].[tenVaiTro], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
    FROM [VAI_TRO] AS [v]
    WHERE [v].[maVaiTro] = @__id_0
) AS [t]
LEFT JOIN [NHAN_VIEN] AS [n] ON [t].[maVaiTro] = [n].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [t].[maVaiTro], [n].[maNhanVien], [v0].[maVaiTro]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
DELETE FROM [VAI_TRO]
OUTPUT 1
WHERE [maVaiTro] = @p0;

;;
SELECT [t].[maVaiTro], [t].[moTa], [t].[tenVaiTro], [n].[maNhanVien], [n].[hoTen], [n].[maVaiTro], [n].[matKhau], [n].[tenDangNhap], [n].[trangThai], [v0].[maVaiTro], [v0].[maQuyen], [v0].[ngayTao]
FROM (
    SELECT TOP(1) [v].[maVaiTro], [v].[moTa], [v].[tenVaiTro]
    FROM [VAI_TRO] AS [v]
    WHERE [v].[maVaiTro] = @__id_0
) AS [t]
LEFT JOIN [NHAN_VIEN] AS [n] ON [t].[maVaiTro] = [n].[maVaiTro]
LEFT JOIN [VAI_TRO_QUYEN] AS [v0] ON [t].[maVaiTro] = [v0].[maVaiTro]
ORDER BY [t].[maVaiTro], [n].[maNhanVien], [v0].[maVaiTro]
