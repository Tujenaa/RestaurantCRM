-- ============================================
-- Migration: Đồng bộ 1 lần trạng thái món theo tồn nguyên liệu hiện có.
-- Từ nay ứng dụng (KhoService) tự đồng bộ mỗi khi tồn kho thay đổi:
--   * InStock  mà không nấu nổi 1 suất  -> OutOfStock
--   * OutOfStock mà nấu được >= 1 suất  -> InStock
--   * Discontinued (quản lý cố ý ngừng kinh doanh) KHÔNG bao giờ bị đổi.
-- "Không nấu nổi 1 suất" khớp KhoService.TinhSoSuatKhaDung: món chưa có định lượng, hoặc có nguyên liệu
-- không tồn tại / đã ngừng sử dụng (Inactive), hoặc có nguyên liệu tồn < số lượng cần cho 1 suất.
-- Script chạy an toàn nhiều lần (idempotent), không đụng món Discontinued.
-- ============================================

USE RestaurantCRM;
GO

-- 1. Đang bán nhưng không nấu được -> Hết hàng
UPDATE m
SET m.trangThai = 'OutOfStock'
FROM MON_AN m
WHERE m.trangThai = 'InStock'
  AND (
        NOT EXISTS (SELECT 1 FROM DINH_LUONG dl WHERE dl.maMon = m.maMon)
        OR EXISTS (
            SELECT 1
            FROM DINH_LUONG dl
            LEFT JOIN NGUYEN_LIEU nl ON nl.maNguyenLieu = dl.maNguyenLieu
            WHERE dl.maMon = m.maMon
              AND (nl.maNguyenLieu IS NULL
                   OR nl.trangThai = 'Inactive'
                   OR ISNULL(nl.soLuongTon, 0) < dl.soLuongCan)
        )
      );
GO

-- 2. Hết hàng nhưng đã đủ nguyên liệu -> Đang bán
UPDATE m
SET m.trangThai = 'InStock'
FROM MON_AN m
WHERE m.trangThai = 'OutOfStock'
  AND EXISTS (SELECT 1 FROM DINH_LUONG dl WHERE dl.maMon = m.maMon)
  AND NOT EXISTS (
        SELECT 1
        FROM DINH_LUONG dl
        LEFT JOIN NGUYEN_LIEU nl ON nl.maNguyenLieu = dl.maNguyenLieu
        WHERE dl.maMon = m.maMon
          AND (nl.maNguyenLieu IS NULL
               OR nl.trangThai = 'Inactive'
               OR ISNULL(nl.soLuongTon, 0) < dl.soLuongCan)
      );
GO
