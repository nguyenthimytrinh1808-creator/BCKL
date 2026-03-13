-- Kịch bản tạo Cơ sở dữ liệu Quản lý bán hàng
CREATE DATABASE QuanLyBanHang;
GO

USE QuanLyBanHang;
GO

-- 1. Bảng Người Dùng
CREATE TABLE NguoiDung (
    MaNguoiDung INT PRIMARY KEY IDENTITY(1,1),
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL -- 'QuanLy' hoặc 'NhanVien'
);

-- 2. Bảng Sản Phẩm
CREATE TABLE SanPham (
    MaVach VARCHAR(13) PRIMARY KEY, -- Hỗ trợ EAN-13
    TenSanPham NVARCHAR(200) NOT NULL,
    GiaBan DECIMAL(18, 2) NOT NULL DEFAULT 0,
    SoLuongTon INT NOT NULL DEFAULT 0
);

-- 3. Bảng Phiếu Nhập
CREATE TABLE PhieuNhap (
    MaPhieuNhap INT PRIMARY KEY IDENTITY(1,1),
    MaVach VARCHAR(13) NOT NULL,
    SoLuong INT NOT NULL,
    GiaNhap DECIMAL(18, 2) NOT NULL,
    NgayNhap DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_PhieuNhap_SanPham FOREIGN KEY (MaVach) REFERENCES SanPham(MaVach)
);

-- 4. Bảng Hóa Đơn
CREATE TABLE HoaDon (
    MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
    NgayBan DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    MaNguoiDung INT NOT NULL,
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);

-- 5. Bảng Chi Tiết Hóa Đơn
CREATE TABLE ChiTietHoaDon (
    MaChiTiet INT PRIMARY KEY IDENTITY(1,1),
    MaHoaDon INT NOT NULL,
    MaVach VARCHAR(13) NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaVach) REFERENCES SanPham(MaVach)
);

-- Thêm dữ liệu mẫu
INSERT INTO NguoiDung (TenDangNhap, MatKhau, VaiTro) VALUES ('admin', 'admin123', 'QuanLy');
INSERT INTO NguoiDung (TenDangNhap, MatKhau, VaiTro) VALUES ('nv01', 'password', 'NhanVien');

INSERT INTO SanPham (MaVach, TenSanPham, GiaBan, SoLuongTon) VALUES ('8934563123456', N'Sữa tươi Vinamilk 1L', 35000, 100);
INSERT INTO SanPham (MaVach, TenSanPham, GiaBan, SoLuongTon) VALUES ('8934563123457', N'Bánh mì sandwich', 15000, 50);
