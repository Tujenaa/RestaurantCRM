-- ============================================
-- CSDL: Hệ thống quản lý đặt món & CRM khách hàng
-- SQL Server | Các cột trạng thái/loại đã được cố định bằng CHECK constraint
-- Phiên bản đã chỉnh: bỏ PHAN_HOI (chỉ còn đánh giá + nhân viên phản hồi), gộp admin vào nhân viên, khuyến mãi tách 2 loại (theo SP / voucher),
-- gộp đơn hàng và hóa đơn thành HOA_DON, mỗi món 1 ảnh
-- ============================================

USE master;
GO

-- Xóa CSDL cũ (nếu có) để tạo lại từ đầu. CẢNH BÁO: mất toàn bộ dữ liệu hiện có.
-- Không dùng SINGLE_USER: nếu API/App đang chạy, nó kết nối lại ngay và chiếm chỗ duy nhất,
-- DROP thất bại và CSDL bị kẹt ở SINGLE_USER (mọi request đồng thời sau đó đều lỗi).
-- Thay vào đó: ngắt các phiên đang dùng CSDL rồi DROP, thử lại vài lần.
DECLARE @lan INT = 0, @kill NVARCHAR(MAX);
WHILE DB_ID('RestaurantCRM') IS NOT NULL AND @lan < 10
BEGIN
    SET @kill = N'';
    SELECT @kill += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N';'
    FROM sys.dm_exec_sessions
    WHERE database_id = DB_ID('RestaurantCRM') AND session_id <> @@SPID;
    BEGIN TRY
        IF @kill <> N'' EXEC (@kill);
        DROP DATABASE RestaurantCRM;
    END TRY
    BEGIN CATCH
        SET @lan += 1;
        WAITFOR DELAY '00:00:00.300';
    END CATCH
END
IF DB_ID('RestaurantCRM') IS NOT NULL
BEGIN
    RAISERROR (N'Không xóa được CSDL RestaurantCRM vì đang có kết nối. Hãy tắt RestaurantCRM.API/App/Web rồi chạy lại script.', 16, 1);
    SET NOEXEC ON; -- dừng các batch phía sau, không tạo bảng chồng lên CSDL cũ
END
GO

CREATE DATABASE RestaurantCRM;
GO

USE RestaurantCRM;
GO

-- Bắt buộc cho các UNIQUE INDEX có điều kiện WHERE (sqlcmd mặc định QUOTED_IDENTIFIER OFF)
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Tài khoản & phân quyền (admin là nhân viên có vai trò ADMIN)
CREATE TABLE VAI_TRO (
    maVaiTro VARCHAR(20) PRIMARY KEY,
    tenVaiTro NVARCHAR(100),
    moTa NVARCHAR(255)
);

CREATE TABLE QUYEN (
    maQuyen VARCHAR(50) PRIMARY KEY,
    tenQuyen NVARCHAR(100) NOT NULL,
    nhomQuyen NVARCHAR(50) NOT NULL,
    moTa NVARCHAR(255)
);

CREATE TABLE VAI_TRO_QUYEN (
    maVaiTro VARCHAR(20) FOREIGN KEY REFERENCES VAI_TRO(maVaiTro) ON DELETE CASCADE,
    maQuyen VARCHAR(50) FOREIGN KEY REFERENCES QUYEN(maQuyen) ON DELETE CASCADE,
    ngayTao DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (maVaiTro, maQuyen)
);

CREATE TABLE NHAN_VIEN (
    maNhanVien VARCHAR(20) PRIMARY KEY,
    maVaiTro VARCHAR(20) FOREIGN KEY REFERENCES VAI_TRO(maVaiTro),
    tenDangNhap NVARCHAR(50),
    matKhau NVARCHAR(100),
    hoTen NVARCHAR(100),
    trangThai NVARCHAR(20) CONSTRAINT CK_NHAN_VIEN_trangThai CHECK (trangThai IN ('Active', 'Inactive'))
);

CREATE TABLE KHACH_HANG (
    maKhachHang VARCHAR(20) PRIMARY KEY,
    hoTen NVARCHAR(100),
    soDienThoai VARCHAR(15),
    email NVARCHAR(100),
    matKhau NVARCHAR(100),
    ngaySinh DATE,
    gioiTinh NVARCHAR(10),
    diaChi NVARCHAR(255),
    trangThai NVARCHAR(20) CONSTRAINT CK_KHACH_HANG_trangThai CHECK (trangThai IN ('Active', 'Locked'))
);

-- 2. Thực đơn (mỗi món 1 ảnh)
CREATE TABLE LOAI_MON (
    maLoaiMon VARCHAR(20) PRIMARY KEY,
    tenLoaiMon NVARCHAR(100)
);

CREATE TABLE MON_AN (
    maMon VARCHAR(20) PRIMARY KEY,
    maLoaiMon VARCHAR(20) FOREIGN KEY REFERENCES LOAI_MON(maLoaiMon),
    tenMon NVARCHAR(150),
    moTa NVARCHAR(MAX),
    duongDanAnh NVARCHAR(1000),
    donGia FLOAT,
    trangThai NVARCHAR(20) CONSTRAINT CK_MON_AN_trangThai CHECK (trangThai IN ('InStock', 'OutOfStock', 'Discontinued'))
);

-- 3. Nguyên liệu & Định lượng (BOM cho quán lẩu)
-- soLuongTon chỉ được thay đổi qua sổ kho (LICH_SU_KHO): tồn hiện tại = SUM(LICH_SU_KHO.soLuong) của nguyên liệu.
-- giaNhapGanNhat: giá của lần nhập cuối (chỉ để hiển thị).
-- giaVonBinhQuan: giá vốn bình quân gia quyền sau mỗi lần nhập, dùng để tính giá vốn món và chốt chặn bán lỗ.
-- tonToiThieu: dưới mức này (và còn > 0) thì cảnh báo "Sắp hết".
CREATE TABLE NGUYEN_LIEU (
    maNguyenLieu VARCHAR(20) PRIMARY KEY,
    tenNguyenLieu NVARCHAR(150) NOT NULL,
    donViTinh NVARCHAR(30) NOT NULL,
    soLuongTon DECIMAL(10, 2) DEFAULT 0
        CONSTRAINT CK_NGUYEN_LIEU_soLuongTon CHECK (soLuongTon >= 0),
    giaNhapGanNhat FLOAT DEFAULT 0,
    giaVonBinhQuan FLOAT NOT NULL CONSTRAINT DF_NGUYEN_LIEU_giaVonBinhQuan DEFAULT 0
        CONSTRAINT CK_NGUYEN_LIEU_giaVonBinhQuan CHECK (giaVonBinhQuan >= 0),
    tonToiThieu DECIMAL(10, 2) NOT NULL CONSTRAINT DF_NGUYEN_LIEU_tonToiThieu DEFAULT 0
        CONSTRAINT CK_NGUYEN_LIEU_tonToiThieu CHECK (tonToiThieu >= 0),
    trangThai NVARCHAR(30) CONSTRAINT CK_NGUYEN_LIEU_trangThai CHECK (trangThai IN ('Active', 'Inactive'))
);

CREATE TABLE DINH_LUONG (
    maDinhLuong VARCHAR(20) PRIMARY KEY,
    maMon VARCHAR(20) FOREIGN KEY REFERENCES MON_AN(maMon) ON DELETE CASCADE,
    maNguyenLieu VARCHAR(20) FOREIGN KEY REFERENCES NGUYEN_LIEU(maNguyenLieu),
    soLuongCan DECIMAL(10, 2) NOT NULL CONSTRAINT CK_DINH_LUONG_soLuongCan CHECK (soLuongCan > 0)
);

-- 4. Nhà cung cấp & nhập hàng
CREATE TABLE NHA_CUNG_CAP (
    maNhaCungCap VARCHAR(20) PRIMARY KEY,
    tenNhaCungCap NVARCHAR(150),
    soDienThoai VARCHAR(15),
    diaChi NVARCHAR(255),
    email NVARCHAR(100),
    trangThai NVARCHAR(50) DEFAULT 'Active'
);

-- Phiếu nhập chỉ cộng kho, không sửa / hủy được. Nhập sai thì điều chỉnh bằng kiểm kê (KIEM_KE).
CREATE TABLE PHIEU_NHAP_HANG (
    maPhieuNhap VARCHAR(20) PRIMARY KEY,
    maNhaCungCap VARCHAR(20) FOREIGN KEY REFERENCES NHA_CUNG_CAP(maNhaCungCap),
    maNhanVien VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES NHAN_VIEN(maNhanVien),
    ngayNhap DATETIME,
    tongTien FLOAT,
    ghiChu NVARCHAR(255)
);

CREATE TABLE CHI_TIET_PHIEU_NHAP (
    maChiTiet VARCHAR(20) PRIMARY KEY,
    maPhieuNhap VARCHAR(20) FOREIGN KEY REFERENCES PHIEU_NHAP_HANG(maPhieuNhap),
    maNguyenLieu VARCHAR(20) FOREIGN KEY REFERENCES NGUYEN_LIEU(maNguyenLieu),
    -- Nhập kho luôn là số nguyên (kg, thùng, lon...); tồn kho và định lượng bán ra vẫn được lẻ
    soLuong DECIMAL(10, 2) NOT NULL CONSTRAINT CK_CHI_TIET_PHIEU_NHAP_soLuong CHECK (soLuong > 0 AND soLuong = ROUND(soLuong, 0)),
    donGiaNhap FLOAT CONSTRAINT CK_CHI_TIET_PHIEU_NHAP_donGiaNhap CHECK (donGiaNhap >= 0),
    thanhTien FLOAT
);

-- Sổ kho: mọi thay đổi tồn kho đều có đúng 1 dòng ở đây (không sửa / xóa dòng đã ghi).
--   Hàng chỉ VÀO kho qua phiếu nhập, chỉ RA kho qua bán hàng; kiểm kê để sửa khi lệch thực tế.
--   soLuong > 0: vào kho, soLuong < 0: ra kho; tonSau = tồn của nguyên liệu ngay sau biến động.
--   loai:
--     NHAP            nhập theo phiếu nhập, maChungTu = maPhieuNhap (+, số nguyên)
--     XUAT_BAN        xuất cho hóa đơn, maChungTu = maHoaDon, 1 dòng / nguyên liệu / hóa đơn (-)
--     HOAN_HUY        hoàn kho khi hủy hóa đơn, cộng lại đúng số đã XUAT_BAN (+)
--     KIEM_KE         điều chỉnh theo kiểm kê thực tế (+ hoặc -): nhập sai, hao hụt, hư hỏng
--   donGia: NHAP = giá nhập; các loại còn lại = giá vốn bình quân tại thời điểm ghi.
CREATE TABLE LICH_SU_KHO (
    maLichSu VARCHAR(20) PRIMARY KEY,
    maNguyenLieu VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES NGUYEN_LIEU(maNguyenLieu),
    loai VARCHAR(20) NOT NULL CONSTRAINT CK_LICH_SU_KHO_loai CHECK (loai IN
        ('NHAP', 'XUAT_BAN', 'HOAN_HUY', 'KIEM_KE')),
    soLuong DECIMAL(10, 2) NOT NULL CONSTRAINT CK_LICH_SU_KHO_soLuong CHECK (soLuong <> 0),
    tonSau DECIMAL(10, 2) NOT NULL CONSTRAINT CK_LICH_SU_KHO_tonSau CHECK (tonSau >= 0),
    donGia FLOAT NULL,
    maChungTu VARCHAR(20) NULL,
    maNhanVien VARCHAR(20) NULL FOREIGN KEY REFERENCES NHAN_VIEN(maNhanVien),
    thoiGian DATETIME NOT NULL CONSTRAINT DF_LICH_SU_KHO_thoiGian DEFAULT GETDATE(),
    ghiChu NVARCHAR(255) NULL,
    -- Chiều của số lượng phải đúng với loại biến động
    CONSTRAINT CK_LICH_SU_KHO_chieu CHECK (
        (loai IN ('NHAP', 'HOAN_HUY') AND soLuong > 0) OR
        (loai = 'XUAT_BAN' AND soLuong < 0) OR
        (loai = 'KIEM_KE')
    ),
    -- Hàng nhập kho luôn là số nguyên; bán ra / hoàn / kiểm kê được lẻ
    CONSTRAINT CK_LICH_SU_KHO_nhapNguyen CHECK (loai <> 'NHAP' OR soLuong = ROUND(soLuong, 0))
);

CREATE INDEX IX_LICH_SU_KHO_maChungTu ON LICH_SU_KHO(maChungTu);
CREATE INDEX IX_LICH_SU_KHO_maNguyenLieu_thoiGian ON LICH_SU_KHO(maNguyenLieu, thoiGian);

-- 5. Khuyến mãi (3 bảng riêng biệt: Theo Đơn Hàng, Theo Loại Món, Theo Món/Sản Phẩm)
-- Mỗi dòng chỉ dùng MỘT trong hai: phanTramGiam hoặc tienGiam
CREATE TABLE CHUONG_TRINH_KHUYEN_MAI (
    maChuongTrinh VARCHAR(20) PRIMARY KEY,
    tenChuongTrinh NVARCHAR(150),
    ngayBatDau DATE,
    ngayKetThuc DATE,
    CONSTRAINT CK_CHUONG_TRINH_KHUYEN_MAI_ngay CHECK (ngayKetThuc >= ngayBatDau)
);

-- 5.1. Khuyến mãi / Voucher theo Đơn Hàng (Toàn đơn)
CREATE TABLE KM_THEO_DON_HANG (
    maKMDonHang VARCHAR(20) PRIMARY KEY,
    maChuongTrinh VARCHAR(20) FOREIGN KEY REFERENCES CHUONG_TRINH_KHUYEN_MAI(maChuongTrinh),
    maVoucher VARCHAR(30) NOT NULL CONSTRAINT UQ_KM_THEO_DON_HANG_maVoucher UNIQUE,
    giaTriDonToiThieu FLOAT NULL,
    phanTramGiam FLOAT NULL,
    tienGiam FLOAT NULL,
    giamToiDa FLOAT NULL,
    soLuongToiDa INT NULL DEFAULT 1,
    CONSTRAINT CK_KM_THEO_DON_HANG_giamHopLe CHECK (
        (phanTramGiam IS NOT NULL AND tienGiam IS NULL AND phanTramGiam > 0 AND phanTramGiam <= 100) OR
        (tienGiam IS NOT NULL AND phanTramGiam IS NULL AND tienGiam > 0)
    )
);

-- 5.2. Khuyến mãi / Voucher theo Loại Món
CREATE TABLE KM_THEO_LOAI (
    maKMLoai VARCHAR(20) PRIMARY KEY,
    maChuongTrinh VARCHAR(20) FOREIGN KEY REFERENCES CHUONG_TRINH_KHUYEN_MAI(maChuongTrinh),
    maLoaiMon VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES LOAI_MON(maLoaiMon),
    maVoucher VARCHAR(30) NULL,
    giaTriDonToiThieu FLOAT NULL,
    phanTramGiam FLOAT NULL,
    tienGiam FLOAT NULL,
    giamToiDa FLOAT NULL,
    soLuongToiDa INT NULL DEFAULT 1,
    CONSTRAINT CK_KM_THEO_LOAI_giamHopLe CHECK (
        (phanTramGiam IS NOT NULL AND tienGiam IS NULL AND phanTramGiam > 0 AND phanTramGiam <= 100) OR
        (tienGiam IS NOT NULL AND phanTramGiam IS NULL AND tienGiam > 0)
    )
);

-- 5.3. Khuyến mãi / Voucher theo Món / Sản Phẩm
CREATE TABLE KM_THEO_SP (
    maKMSP VARCHAR(20) PRIMARY KEY,
    maChuongTrinh VARCHAR(20) FOREIGN KEY REFERENCES CHUONG_TRINH_KHUYEN_MAI(maChuongTrinh),
    maMon VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES MON_AN(maMon),
    maVoucher VARCHAR(30) NULL,
    phanTramGiam FLOAT NULL,
    tienGiam FLOAT NULL,
    giamToiDa FLOAT NULL,
    soLuongToiDa INT NULL DEFAULT 1,
    CONSTRAINT CK_KM_THEO_SP_giamHopLe CHECK (
        (phanTramGiam IS NOT NULL AND tienGiam IS NULL AND phanTramGiam > 0 AND phanTramGiam <= 100) OR
        (tienGiam IS NOT NULL AND phanTramGiam IS NULL AND tienGiam > 0)
    )
);

-- 6. Hóa đơn (gộp đơn hàng + hóa đơn)
-- Các cột tenKhachHang, soDienThoai, diaChiGiao, tenMon là dữ liệu sao chép cứng tại thời điểm đặt.
-- Thống kê doanh thu: lọc trangThai = 'Completed' (ngayHoanTat IS NOT NULL).
-- Ứng dụng nên khóa không cho sửa hóa đơn đã Completed.
CREATE TABLE HOA_DON (
    maHoaDon VARCHAR(20) PRIMARY KEY,
    maKhachHang VARCHAR(20) FOREIGN KEY REFERENCES KHACH_HANG(maKhachHang),
    maNhanVien VARCHAR(20) NULL FOREIGN KEY REFERENCES NHAN_VIEN(maNhanVien),
    maKMDonHang VARCHAR(20) NULL FOREIGN KEY REFERENCES KM_THEO_DON_HANG(maKMDonHang),
    tenKhachHang NVARCHAR(100),
    soDienThoai VARCHAR(15),
    diaChiGiao NVARCHAR(255),
    ngayDat DATETIME,
    ngayHoanTat DATETIME NULL,
    trangThai NVARCHAR(30) CONSTRAINT CK_HOA_DON_trangThai CHECK (trangThai IN ('Pending', 'Confirmed', 'Preparing', 'Delivering', 'Completed', 'Cancelled')),
    tongTienHang FLOAT,
    tienGiamVoucher FLOAT,
    tongThanhToan FLOAT
);

CREATE TABLE CHI_TIET_HOA_DON (
    maChiTiet VARCHAR(20) PRIMARY KEY,
    maHoaDon VARCHAR(20) FOREIGN KEY REFERENCES HOA_DON(maHoaDon),
    maMon VARCHAR(20) FOREIGN KEY REFERENCES MON_AN(maMon),
    maKMSP VARCHAR(20) NULL FOREIGN KEY REFERENCES KM_THEO_SP(maKMSP),
    maKMLoai VARCHAR(20) NULL FOREIGN KEY REFERENCES KM_THEO_LOAI(maKMLoai),
    tenMon NVARCHAR(150),
    soLuong INT CONSTRAINT CK_CHI_TIET_HOA_DON_soLuong CHECK (soLuong > 0),
    donGiaGoc FLOAT,
    tienGiamMon FLOAT,
    donGiaSauGiam FLOAT,
    thanhTien FLOAT,
    giaVon FLOAT NULL   -- giá vốn 1 phần tại thời điểm bán (theo giá vốn bình quân nguyên liệu lúc xuất kho)
);

CREATE TABLE THANH_TOAN (
    maThanhToan VARCHAR(20) PRIMARY KEY,
    maHoaDon VARCHAR(20) FOREIGN KEY REFERENCES HOA_DON(maHoaDon),
    phuongThuc NVARCHAR(30),
    trangThai NVARCHAR(20) CONSTRAINT CK_THANH_TOAN_trangThai CHECK (trangThai IN ('Pending', 'Paid', 'Failed', 'Refunded')),
    ngayThanhToan DATETIME,
    soTien FLOAT
);

CREATE TABLE DANH_GIA (
    maDanhGia VARCHAR(20) PRIMARY KEY,
    maKhachHang VARCHAR(20) FOREIGN KEY REFERENCES KHACH_HANG(maKhachHang),
    maHoaDon VARCHAR(20) FOREIGN KEY REFERENCES HOA_DON(maHoaDon),
    maMon VARCHAR(20) FOREIGN KEY REFERENCES MON_AN(maMon),
    soSao INT,
    noiDung NVARCHAR(MAX),
    ngayDanhGia DATETIME,                                              -- lần gửi đầu tiên, không đổi; thống kê theo thời gian dùng cột này
    ngayCapNhat DATETIME NULL,                                         -- lần khách sửa gần nhất; NULL = chưa từng sửa
    trangThai BIT NOT NULL CONSTRAINT DF_DANH_GIA_trangThai DEFAULT 1,  -- 1 = hiển thị, 0 = ẩn
    daXuLy BIT NOT NULL CONSTRAINT DF_DANH_GIA_daXuLy DEFAULT 0,      -- 1 = nhân viên đã xử lý (đã xem / đã trả lời)
    CONSTRAINT CK_DANH_GIA_ngayCapNhat CHECK (ngayCapNhat IS NULL OR ngayCapNhat >= ngayDanhGia)
);

-- Mỗi đơn hàng chỉ có 1 đánh giá (chặn gửi trùng khi bấm 2 lần)
CREATE UNIQUE INDEX UQ_DANH_GIA_maHoaDon ON DANH_GIA(maHoaDon) WHERE maHoaDon IS NOT NULL;

CREATE TABLE CHI_TIET_DANH_GIA (
    maChiTietDanhGia VARCHAR(20) PRIMARY KEY,
    maDanhGia VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES DANH_GIA(maDanhGia) ON DELETE CASCADE,
    maMon VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES MON_AN(maMon),
    soSao INT NULL CONSTRAINT CK_CHI_TIET_DANH_GIA_soSao CHECK (soSao IS NULL OR soSao BETWEEN 1 AND 5),  -- NULL = khách không đánh giá  món này
    noiDung NVARCHAR(MAX) NULL,
    CONSTRAINT UQ_CHI_TIET_DANH_GIA_maDanhGia_maMon UNIQUE (maDanhGia, maMon)  -- mỗi món 1 dòng trong 1 đánh giá
);

CREATE TABLE LICH_SU_TRANG_THAI (
    maLichSu VARCHAR(20) PRIMARY KEY,
    maHoaDon VARCHAR(20) FOREIGN KEY REFERENCES HOA_DON(maHoaDon),
    trangThai NVARCHAR(30) CONSTRAINT CK_LICH_SU_TRANG_THAI_trangThai CHECK (trangThai IN ('Pending', 'Confirmed', 'Preparing', 'Delivering', 'Completed', 'Cancelled')),
    thoiGian DATETIME,
    ghiChu NVARCHAR(255)
);

-- 7. Khảo sát (CRM)
CREATE TABLE KHAO_SAT (
    maKhaoSat VARCHAR(20) PRIMARY KEY,
    maNhanVien VARCHAR(20) FOREIGN KEY REFERENCES NHAN_VIEN(maNhanVien),
    tieuDe NVARCHAR(200),
    trangThai NVARCHAR(20) CONSTRAINT CK_KHAO_SAT_trangThai CHECK (trangThai IN ('Draft', 'Open', 'Closed')),
    ngayTao DATETIME,
    laSoThich BIT NOT NULL CONSTRAINT DF_KHAO_SAT_laSoThich DEFAULT 0,   -- 1 = bộ "Hồ sơ sở thích" thường trực (không phải khảo sát thường)
    CONSTRAINT CK_KHAO_SAT_laSoThich CHECK (laSoThich = 0 OR trangThai = 'Open')  -- hồ sơ sở thích luôn mở
);

-- Chỉ có đúng 1 bộ hồ sơ sở thích
CREATE UNIQUE INDEX UQ_KHAO_SAT_laSoThich ON KHAO_SAT(laSoThich) WHERE laSoThich = 1;

CREATE TABLE CAU_HOI_KHAO_SAT (
    maCauHoi VARCHAR(20) PRIMARY KEY,
    maKhaoSat VARCHAR(20) FOREIGN KEY REFERENCES KHAO_SAT(maKhaoSat),
    noiDungCauHoi NVARCHAR(500),
    loaiCauHoi VARCHAR(20) CONSTRAINT CK_CAU_HOI_KHAO_SAT_loaiCauHoi CHECK (loaiCauHoi IN ('Option', 'Text')),
    chonNhieu BIT NOT NULL CONSTRAINT DF_CAU_HOI_KHAO_SAT_chonNhieu DEFAULT 0,  -- 1 = câu trắc nghiệm cho chọn nhiều đáp án
    CONSTRAINT CK_CAU_HOI_KHAO_SAT_chonNhieu CHECK (chonNhieu = 0 OR loaiCauHoi = 'Option')
);

CREATE TABLE TUY_CHON_CAU_HOI (
    maTuyChon VARCHAR(20) PRIMARY KEY,
    maCauHoi VARCHAR(20) FOREIGN KEY REFERENCES CAU_HOI_KHAO_SAT(maCauHoi),
    noiDungTuyChon NVARCHAR(255),
    maMon VARCHAR(20) NULL FOREIGN KEY REFERENCES MON_AN(maMon)         -- đáp án gắn với 1 món (câu "Món yêu thích" của hồ sơ sở thích)
);

-- Trong 1 câu hỏi, mỗi món chỉ là 1 đáp án
CREATE UNIQUE INDEX UQ_TUY_CHON_CAU_HOI_maCauHoi_maMon ON TUY_CHON_CAU_HOI(maCauHoi, maMon)
    WHERE maCauHoi IS NOT NULL AND maMon IS NOT NULL;

CREATE TABLE DOI_TUONG_KHAO_SAT (
    maDoiTuong VARCHAR(20) PRIMARY KEY,
    maKhaoSat VARCHAR(20) FOREIGN KEY REFERENCES KHAO_SAT(maKhaoSat),
    maKhachHang VARCHAR(20) FOREIGN KEY REFERENCES KHACH_HANG(maKhachHang),
    daHoanThanh BIT
);

-- Mỗi khách chỉ xuất hiện 1 lần trong danh sách đối tượng của 1 khảo sát
CREATE UNIQUE INDEX UQ_DOI_TUONG_KHAO_SAT_maKhaoSat_maKhachHang ON DOI_TUONG_KHAO_SAT(maKhaoSat, maKhachHang)
    WHERE maKhaoSat IS NOT NULL AND maKhachHang IS NOT NULL;

CREATE TABLE PHIEU_TRA_LOI (
    maPhieuTraLoi VARCHAR(20) PRIMARY KEY,
    maKhaoSat VARCHAR(20) FOREIGN KEY REFERENCES KHAO_SAT(maKhaoSat),
    maKhachHang VARCHAR(20) FOREIGN KEY REFERENCES KHACH_HANG(maKhachHang),
    ngayTraLoi DATETIME
);

-- Mỗi khách chỉ gửi 1 phiếu trả lời cho 1 khảo sát
CREATE UNIQUE INDEX UQ_PHIEU_TRA_LOI_maKhaoSat_maKhachHang ON PHIEU_TRA_LOI(maKhaoSat, maKhachHang)
    WHERE maKhaoSat IS NOT NULL AND maKhachHang IS NOT NULL;

CREATE TABLE CAU_TRA_LOI (
    maCauTraLoi VARCHAR(20) PRIMARY KEY,
    maPhieuTraLoi VARCHAR(20) FOREIGN KEY REFERENCES PHIEU_TRA_LOI(maPhieuTraLoi),
    maCauHoi VARCHAR(20) FOREIGN KEY REFERENCES CAU_HOI_KHAO_SAT(maCauHoi),
    maTuyChon VARCHAR(20) NULL FOREIGN KEY REFERENCES TUY_CHON_CAU_HOI(maTuyChon),
    noiDungTuDien NVARCHAR(MAX)
);

-- Trong 1 phiếu, mỗi đáp án chỉ được chọn 1 lần (cần cho câu chọn nhiều)
CREATE UNIQUE INDEX UQ_CAU_TRA_LOI_maPhieuTraLoi_maTuyChon ON CAU_TRA_LOI(maPhieuTraLoi, maTuyChon)
    WHERE maPhieuTraLoi IS NOT NULL AND maTuyChon IS NOT NULL;

-- 8. Nhân viên trả lời đánh giá của khách (mỗi đánh giá chỉ được trả lời 1 lần)
CREATE TABLE TRA_LOI_DANH_GIA (
    maTraLoi VARCHAR(20) PRIMARY KEY,
    maDanhGia VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES DANH_GIA(maDanhGia)
        CONSTRAINT UQ_TRA_LOI_DANH_GIA_maDanhGia UNIQUE,
    maNhanVien VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES NHAN_VIEN(maNhanVien),
    noiDung NVARCHAR(MAX),
    ngayGui DATETIME
);