-- ============================================
-- Inventory Management System - Database Script
-- ============================================
-- Server: EPINHYDW14F0\MSSQLSERVER01
-- Database: ProductDB
-- ============================================

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ProductDB')
BEGIN
    CREATE DATABASE ProductDB;
END
GO

USE ProductDB;
GO

-- Create Products Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE Products
    (
        ProductId INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(255) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        Quantity INT NOT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Create Indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_Category')
BEGIN
    CREATE INDEX IX_Products_Category ON Products(Category);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_Name')
BEGIN
    CREATE INDEX IX_Products_Name ON Products(Name);
END
GO

-- Insert Sample Data (Optional - for testing)
IF NOT EXISTS (SELECT * FROM Products)
BEGIN
    INSERT INTO Products (Name, Category, Price, Quantity, IsActive, CreatedDate)
    VALUES
        ('Laptop', 'Electronics', 999.99, 50, 1, GETDATE()),
        ('Mouse', 'Electronics', 29.99, 200, 1, GETDATE()),
        ('Desk Chair', 'Furniture', 199.99, 30, 1, GETDATE()),
        ('Notebook', 'Stationery', 5.99, 500, 1, GETDATE()),
        ('Pen Set', 'Stationery', 12.99, 300, 1, GETDATE());
END
GO

PRINT 'Database ProductDB created successfully!';
PRINT 'Products table created successfully!';
PRINT 'Sample data inserted successfully!';
GO
