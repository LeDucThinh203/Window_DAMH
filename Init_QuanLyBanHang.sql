-- =============================================
-- Tạo Database và Bảng - Quản Lý Bán Hàng
-- Server: THINH\SQL2025
-- =============================================

-- Kiểm tra và tạo Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyBanHang')
BEGIN
    CREATE DATABASE [QuanLyBanHang];
    PRINT 'Da tao Database: QuanLyBanHang';
END
GO

USE [QuanLyBanHang];
GO

-- =============================================
-- Bảng KhachHang
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[KhachHang]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[KhachHang](
        [MaKH] [nvarchar](50) NOT NULL,
        [TenKH] [nvarchar](100) NULL,
        [MaLoaiKH] [nvarchar](50) NULL,
        [DiaChi] [nvarchar](200) NULL,
        [DienThoai] [nvarchar](20) NULL,
        [TinhTrang] [nvarchar](50) NULL,
     CONSTRAINT [PK_KhachHang] PRIMARY KEY CLUSTERED ([MaKH] ASC)
    );
    PRINT 'Da tao bang: KhachHang';
END
GO

-- =============================================
-- Bảng Hang (Sản phẩm)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Hang]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Hang](
        [MaHang] [nvarchar](50) NOT NULL,
        [TenHang] [nvarchar](100) NULL,
        [DVT] [nvarchar](20) NULL,
        [DonGiaHang] [decimal](18, 0) NULL,
        [NhaSX] [nvarchar](100) NULL,
        [MoTa] [nvarchar](500) NULL,
        [SoLuongCon] [int] NULL,
        [HinhAnh] [nvarchar](500) NULL,
     CONSTRAINT [PK_Hang] PRIMARY KEY CLUSTERED ([MaHang] ASC)
    );
    PRINT 'Da tao bang: Hang';
END
GO

-- =============================================
-- Bảng NhanVien
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[NhanVien]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[NhanVien](
        [MaNV] [nvarchar](50) NOT NULL,
        [TenNV] [nvarchar](100) NULL,
        [DiaChi] [nvarchar](200) NULL,
        [DienThoai] [nvarchar](20) NULL,
        [HinhAnh] [nvarchar](500) NULL,
        [TenDN] [nvarchar](50) NULL,
        [MatKhau] [nvarchar](50) NULL,
        [TinhTrang] [nvarchar](50) NULL,
     CONSTRAINT [PK_NhanVien] PRIMARY KEY CLUSTERED ([MaNV] ASC)
    );
    PRINT 'Da tao bang: NhanVien';
END
ELSE
BEGIN
    -- === MIGRATION (chạy nếu bảng đã tồn tại): đổi cột HinhAnh từ VARBINARY/IMAGE sang NVARCHAR(500) ===
    IF EXISTS (
        SELECT * FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME='NhanVien' AND COLUMN_NAME='HinhAnh'
          AND DATA_TYPE IN ('varbinary','binary','image')
    )
    BEGIN
        BEGIN TRY
            ALTER TABLE NhanVien ALTER COLUMN HinhAnh NVARCHAR(500) NULL;
            PRINT 'Da MIGRATE: NhanVien.HinhAnh => NVARCHAR(500)';
        END TRY
        BEGIN CATCH
            PRINT 'LOI migrate cot NhanVien.HinhAnh: ' + ERROR_MESSAGE();
        END CATCH
    END
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='NhanVien' AND COLUMN_NAME='HinhAnh')
    BEGIN
        ALTER TABLE NhanVien ADD HinhAnh NVARCHAR(500) NULL;
        PRINT 'Da them cot HinhAnh (NVARCHAR(500)) vao bang NhanVien';
    END
END
GO

-- =============================================
-- Bảng HoaDon
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HoaDon]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[HoaDon](
        [MaHD] [nvarchar](50) NOT NULL,
        [NgayLap] [datetime] NULL,
        [MaKH] [nvarchar](50) NULL,
        [MaNV] [nvarchar](50) NULL,
     CONSTRAINT [PK_HoaDon] PRIMARY KEY CLUSTERED ([MaHD] ASC)
    );
    PRINT 'Da tao bang: HoaDon';

    ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [FK_HoaDon_KhachHang] FOREIGN KEY([MaKH])
    REFERENCES [dbo].[KhachHang] ([MaKH]);

    ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [FK_HoaDon_NhanVien] FOREIGN KEY([MaNV])
    REFERENCES [dbo].[NhanVien] ([MaNV]);
END
GO

-- =============================================
-- Bảng ChiTietHoaDon
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ChiTietHoaDon]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ChiTietHoaDon](
        [MaHD] [nvarchar](50) NOT NULL,
        [MaHang] [nvarchar](50) NOT NULL,
        [SoLuongMua] [int] NULL,
        [DonGiaBan] [decimal](18, 0) NULL,
        [ThanhTien] [decimal](18, 0) NULL,
     CONSTRAINT [PK_ChiTietHoaDon] PRIMARY KEY CLUSTERED ([MaHD] ASC, [MaHang] ASC)
    );
    PRINT 'Da tao bang: ChiTietHoaDon';

    ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_HoaDon] FOREIGN KEY([MaHD])
    REFERENCES [dbo].[HoaDon] ([MaHD]) ON DELETE CASCADE;

    ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_Hang] FOREIGN KEY([MaHang])
    REFERENCES [dbo].[Hang] ([MaHang]);
END
GO

-- =============================================
-- Dữ liệu mẫu - Khách hàng
-- =============================================
IF NOT EXISTS (SELECT * FROM KhachHang WHERE MaKH = 'KH001')
BEGIN
    INSERT INTO KhachHang (MaKH, TenKH, MaLoaiKH, DiaChi, DienThoai, TinhTrang) VALUES
    (N'KH001', N'Nguyễn Văn An', N'VIP', N'123 Nguyễn Trãi, Q.5, TP.HCM', N'0901111111', N'Hoạt động'),
    (N'KH002', N'Trần Thị Bình', N'Thuong', N'456 Lê Lợi, Q.1, TP.HCM', N'0902222222', N'Hoạt động'),
    (N'KH003', N'Lê Văn Cường', N'Thuong', N'789 Võ Văn Tần, Q.3, TP.HCM', N'0903333333', N'Hoạt động');
    PRINT 'Da them du lieu mau: KhachHang';
END
GO

-- =============================================
-- Dữ liệu mẫu - Hàng hóa (Sản phẩm)
-- =============================================
IF NOT EXISTS (SELECT * FROM Hang WHERE MaHang = 'H001')
BEGIN
    INSERT INTO Hang (MaHang, TenHang, DVT, DonGiaHang, NhaSX, MoTa, SoLuongCon, HinhAnh) VALUES
    (N'H001', N'Laptop Dell XPS 13', N'Cái', 25000000, N'Dell', N'Laptop cao cấp, CPU i7, RAM 16GB', 50, N''),
    (N'H002', N'Chuột Logitech MX Master', N'Cái', 1800000, N'Logitech', N'Chuột không dây cao cấp', 120, N''),
    (N'H003', N'Bàn phím cơ Keychron K2', N'Cái', 2500000, N'Keychron', N'Bàn phím cơ Bluetooth, switch Brown', 80, N''),
    (N'H004', N'Màn hình Samsung 27"', N'Cái', 8500000, N'Samsung', N'Màn hình cong 27 inch, 144Hz', 30, N''),
    (N'H005', N'Tai nghe Sony WH-1000XM5', N'Cái', 7900000, N'Sony', N'Tai nghe chống ồn cao cấp', 45, N'');
    PRINT 'Da them du lieu mau: Hang';
END
GO

-- =============================================
-- Dữ liệu mẫu - Nhân viên
-- =============================================
IF NOT EXISTS (SELECT * FROM NhanVien WHERE MaNV = 'NV001')
BEGIN
    INSERT INTO NhanVien (MaNV, TenNV, DiaChi, DienThoai, TenDN, MatKhau, TinhTrang) VALUES
    (N'NV001', N'Phạm Thị Dung', N'100 Hai Bà Trưng, Q.1, TP.HCM', N'0911111111', N'dungpt', N'123456', N'Hoạt động'),
    (N'NV002', N'Võ Văn Em', N'200 Cách Mạng Tháng 8, Q.10, TP.HCM', N'0912222222', N'emvv', N'123456', N'Hoạt động'),
    (N'NV003', N'Quản Trị Viên Hệ Thống', N'Tòa nhà Trung Tâm, TP.HCM', N'0900000000', N'admin', N'123456', N'Hoạt động');
    PRINT 'Da them du lieu mau: NhanVien';
END
ELSE
BEGIN
    -- Đảm bảo tài khoản ADMIN luôn tồn tại trong DB (nếu user đã run script cũ)
    IF NOT EXISTS (SELECT * FROM NhanVien WHERE TenDN = N'admin')
    BEGIN
        INSERT INTO NhanVien (MaNV, TenNV, DiaChi, DienThoai, TenDN, MatKhau, TinhTrang) VALUES
        (N'NV003', N'Quản Trị Viên Hệ Thống', N'Tòa nhà Trung Tâm, TP.HCM', N'0900000000', N'admin', N'123456', N'Hoạt động');
        PRINT 'Da them tai khoan ADMIN vao NhanVien';
    END
END
GO

-- =============================================
-- Dữ liệu mẫu - Hóa đơn + Chi tiết
-- =============================================
IF NOT EXISTS (SELECT * FROM HoaDon WHERE MaHD = 'HD001')
BEGIN
    INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV) VALUES
    (N'HD001', '2026-08-25 10:30:00', N'KH001', N'NV001'),
    (N'HD002', '2026-08-26 14:15:00', N'KH002', N'NV002');

    INSERT INTO ChiTietHoaDon (MaHD, MaHang, SoLuongMua, DonGiaBan, ThanhTien) VALUES
    (N'HD001', N'H001', 1, 25000000, 25000000),
    (N'HD001', N'H002', 2, 1800000, 3600000),
    (N'HD002', N'H003', 1, 2500000, 2500000),
    (N'HD002', N'H004', 1, 8500000, 8500000),
    (N'HD002', N'H005', 1, 7900000, 7900000);
    PRINT 'Da them du lieu mau: HoaDon + ChiTietHoaDon';
END
GO

PRINT '=== Hoan thanh tao Database va bang ===';
PRINT 'Server: THINH\SQL2025';
PRINT 'Database: QuanLyBanHang';
GO
