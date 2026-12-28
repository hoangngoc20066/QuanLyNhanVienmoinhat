-- Script tạo cơ sở dữ liệu Quản lý Nhân viên (SQL Server)
-- Sinh viên: Hồ Hoàng Ngọc - MSSV: 24800600630

IF DB_ID(N'QuanLyNhanVien') IS NULL
BEGIN
    CREATE DATABASE [QuanLyNhanVien];
END
GO

USE [QuanLyNhanVien];
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [MSNV] nvarchar(20) COLLATE Latin1_General_100_CI_AS NOT NULL,
        [TenNV] nvarchar(100) NOT NULL,
        [LuongCB] decimal(18, 2) NOT NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([MSNV])
    );
END
GO

-- Dữ liệu mẫu ban đầu (chỉ thêm khi bảng đang trống)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Employees])
BEGIN
    INSERT INTO [dbo].[Employees] ([MSNV], [TenNV], [LuongCB]) VALUES
        (N'NV001', N'Nguyễn Văn An', 12000000),
        (N'NV002', N'Trần Thị Bình', 15000000),
        (N'NV003', N'Lê Hoàng Cường', 10500000);
END
GO
