SELECT [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [LOAI_MON] AS [l]
;;
SELECT [l].[maLoaiMon], [l].[tenLoaiMon]
FROM [LOAI_MON] AS [l]
ORDER BY [l].[maLoaiMon] DESC
;;
SELECT [l].[maLoaiMon]
FROM [LOAI_MON] AS [l]
WHERE [l].[maLoaiMon] LIKE 'LM%'
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [LOAI_MON] AS [l]
        WHERE [l].[maLoaiMon] = @__Format_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [LOAI_MON] ([maLoaiMon], [tenLoaiMon])
VALUES (@p0, @p1);

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [LOAI_MON] AS [l]
        WHERE [l].[maLoaiMon] = @__loaiMon_MaLoaiMon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [LOAI_MON] AS [l]
        WHERE [l].[maLoaiMon] = @__loaiMon_MaLoaiMon_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
INSERT INTO [LOAI_MON] ([maLoaiMon], [tenLoaiMon])
VALUES (@p0, @p1);

;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [LOAI_MON] SET [tenLoaiMon] = @p0
OUTPUT 1
WHERE [maLoaiMon] = @p1;

;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [LOAI_MON] SET [tenLoaiMon] = @p0
OUTPUT 1
WHERE [maLoaiMon] = @p1;

;;
SELECT CASE
    WHEN EXISTS (
        SELECT 1
        FROM [LOAI_MON] AS [l]
        WHERE [l].[maLoaiMon] = @__id_0) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END
;;
SELECT [t].[maLoaiMon], [t].[tenLoaiMon], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM (
    SELECT TOP(1) [l].[maLoaiMon], [l].[tenLoaiMon]
    FROM [LOAI_MON] AS [l]
    WHERE [l].[maLoaiMon] = @__id_0
) AS [t]
LEFT JOIN [MON_AN] AS [m] ON [t].[maLoaiMon] = [m].[maLoaiMon]
ORDER BY [t].[maLoaiMon]
;;
SELECT [t].[maLoaiMon], [t].[tenLoaiMon], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM (
    SELECT TOP(1) [l].[maLoaiMon], [l].[tenLoaiMon]
    FROM [LOAI_MON] AS [l]
    WHERE [l].[maLoaiMon] = @__id_0
) AS [t]
LEFT JOIN [MON_AN] AS [m] ON [t].[maLoaiMon] = [m].[maLoaiMon]
ORDER BY [t].[maLoaiMon]
;;
SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
DELETE FROM [LOAI_MON]
OUTPUT 1
WHERE [maLoaiMon] = @p0;

;;
SELECT [t].[maLoaiMon], [t].[tenLoaiMon], [m].[maMon], [m].[donGia], [m].[duongDanAnh], [m].[maLoaiMon], [m].[moTa], [m].[tenMon], [m].[trangThai]
FROM (
    SELECT TOP(1) [l].[maLoaiMon], [l].[tenLoaiMon]
    FROM [LOAI_MON] AS [l]
    WHERE [l].[maLoaiMon] = @__id_0
) AS [t]
LEFT JOIN [MON_AN] AS [m] ON [t].[maLoaiMon] = [m].[maLoaiMon]
ORDER BY [t].[maLoaiMon]
