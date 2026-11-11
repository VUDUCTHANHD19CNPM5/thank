-- HỆ THỐNG QUẢN LÝ BÁN HÀNG & SIÊU THỊ MINI (MySQL Database)
CREATE DATABASE IF NOT EXISTS SalesDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE SalesDB;

-- 1. Bảng NhanVien
CREATE TABLE IF NOT EXISTS NhanVien (
    MaNV INT AUTO_INCREMENT PRIMARY KEY,
    TenNV VARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    ChucVu VARCHAR(50) DEFAULT 'Thu ngân'
);

-- 2. Bảng KhachHang
CREATE TABLE IF NOT EXISTS KhachHang (
    MaKH INT AUTO_INCREMENT PRIMARY KEY,
    TenKH VARCHAR(100) NOT NULL,
    DienThoai VARCHAR(15),
    DiemTichLuy INT DEFAULT 0
);

-- 3. Bảng SanPham
CREATE TABLE IF NOT EXISTS SanPham (
    MaSP VARCHAR(20) PRIMARY KEY,
    TenSP VARCHAR(150) NOT NULL,
    GiaBan DECIMAL(18, 2) NOT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0
);

-- 4. Bảng HoaDon
CREATE TABLE IF NOT EXISTS HoaDon (
    MaHD INT AUTO_INCREMENT PRIMARY KEY,
    NgayLap DATETIME DEFAULT CURRENT_TIMESTAMP,
    MaNV INT NOT NULL,
    MaKH INT NULL,
    TongTien DECIMAL(18, 2) DEFAULT 0,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- 5. Bảng ChiTietHoaDon
CREATE TABLE IF NOT EXISTS ChiTietHoaDon (
    MaHD INT NOT NULL,
    MaSP VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18, 2) NOT NULL,
    PRIMARY KEY (MaHD, MaSP),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- DỮ LIỆU MẪU
INSERT INTO NhanVien (TenNV, SoDienThoai, ChucVu) VALUES 
('Nguyễn Văn A', '0901234567', 'Thu ngân'),
('Trần Thị B', '0987654321', 'Thu ngân');

INSERT INTO KhachHang (TenKH, DienThoai, DiemTichLuy) VALUES 
('Khách lẻ', '', 0),
('Nguyễn Thị C', '0912345678', 15);

INSERT INTO SanPham (MaSP, TenSP, GiaBan, SoLuongTon) VALUES 
('SP001', 'Mỳ Hảo Hảo Tôm', 4500, 150),
('SP002', 'Sữa tươi Vinamilk 1L', 32000, 45),
('SP003', 'Coca Cola 1.5L', 10000, 80),
('SP004', 'Bánh Chocopie 12 cái', 55000, 30),
('SP005', 'Nước khoáng Lavie 500ml', 5000, 200);

ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY '123456';
FLUSH PRIVILEGES;