-- ================================================================
-- HỆ THỐNG QUẢN LÝ NHÂN SỰ & TÍNH LƯƠNG (HRM & PAYROLL SYSTEM)
-- DATABASE MYSQL: HRMDB
-- ================================================================

CREATE DATABASE IF NOT EXISTS HRMDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE HRMDB;

-- 1. Bảng PhongBan
CREATE TABLE IF NOT EXISTS PhongBan (
    MaPB INT AUTO_INCREMENT PRIMARY KEY,
    TenPB VARCHAR(100) NOT NULL,
    MoTa VARCHAR(255)
);

-- 2. Bảng NhanVien
CREATE TABLE IF NOT EXISTS NhanVien (
    MaNV INT AUTO_INCREMENT PRIMARY KEY,
    HoTen VARCHAR(100) NOT NULL,
    NgaySinh DATETIME NULL,
    CCCD VARCHAR(20) UNIQUE NOT NULL,
    MaPB INT NULL,
    LuongCoBan DECIMAL(18,2) NOT NULL CHECK (LuongCoBan > 0),
    HeSoLuong DOUBLE NOT NULL DEFAULT 1.0,
    CONSTRAINT FK_NhanVien_PhongBan FOREIGN KEY (MaPB) REFERENCES PhongBan(MaPB) ON DELETE SET NULL
);

-- 3. Bảng BangChamCong
CREATE TABLE IF NOT EXISTS BangChamCong (
    MaCong INT AUTO_INCREMENT PRIMARY KEY,
    MaNV INT NOT NULL,
    ThangNam VARCHAR(7) NOT NULL,
    SoNgayCong DOUBLE NOT NULL CHECK (SoNgayCong <= 31),
    SoGioOT DOUBLE NOT NULL DEFAULT 0,
    CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV) ON DELETE CASCADE,
    CONSTRAINT UQ_ChamCong_NV_ThangNam UNIQUE (MaNV, ThangNam)
);

-- 4. Bảng BangLuong
CREATE TABLE IF NOT EXISTS BangLuong (
    MaLuong INT AUTO_INCREMENT PRIMARY KEY,
    MaNV INT NOT NULL,
    ThangNam VARCHAR(7) NOT NULL,
    ThucLinh DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_BangLuong_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV) ON DELETE CASCADE,
    CONSTRAINT UQ_BangLuong_NV_ThangNam UNIQUE (MaNV, ThangNam)
);

-- DỮ LIỆU MẪU
INSERT INTO PhongBan (TenPB, MoTa) VALUES 
('Phòng Nhân sự', 'Quản lý hồ sơ, tuyển dụng và chế độ'),
('Phòng Kế toán', 'Tài chính, kế toán và trả lương'),
('Phòng Kỹ thuật', 'Phát triển phần mềm và CNTT'),
('Phòng Kinh doanh', 'Kinh doanh và tiếp thị sản phẩm');

INSERT INTO NhanVien (HoTen, NgaySinh, CCCD, MaPB, LuongCoBan, HeSoLuong) VALUES 
('Nguyễn Văn Hùng', '1990-05-15', '001090123456', 1, 12000000, 1.5),
('Trần Thị Mai', '1993-08-20', '001093654321', 2, 10000000, 1.2),
('Lê Hoàng Nam', '1988-11-02', '001088987654', 3, 18000000, 2.0),
('Phạm Thu Trang', '1995-03-12', '001095456789', 4, 9000000, 1.0);

INSERT INTO BangChamCong (MaNV, ThangNam, SoNgayCong, SoGioOT) VALUES 
(1, '11/2026', 22, 10),
(2, '11/2026', 20, 5),
(3, '11/2026', 21, 15),
(4, '11/2026', 22, 0);
