-- ============================================
-- Migration: Cho phép nhập kho số lượng lẻ (tối đa 2 chữ số thập phân)
-- cho các nguyên liệu có đơn vị đo lường (kg, lít, g, ml...).
-- Quy tắc phân loại theo NGUYEN_LIEU.donViTinh được kiểm tra ở tầng ứng dụng.
-- Script chạy an toàn nhiều lần (idempotent), không làm mất dữ liệu hiện có.
-- ============================================

USE RestaurantCRM;
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_CHI_TIET_PHIEU_NHAP_soLuong')
BEGIN
    ALTER TABLE CHI_TIET_PHIEU_NHAP DROP CONSTRAINT CK_CHI_TIET_PHIEU_NHAP_soLuong;
END
GO

ALTER TABLE CHI_TIET_PHIEU_NHAP
    ADD CONSTRAINT CK_CHI_TIET_PHIEU_NHAP_soLuong CHECK (soLuong > 0);
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_LICH_SU_KHO_nhapNguyen')
BEGIN
    ALTER TABLE LICH_SU_KHO DROP CONSTRAINT CK_LICH_SU_KHO_nhapNguyen;
END
GO
