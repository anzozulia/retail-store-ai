USE master;
GO

IF DB_ID('RetailStore') IS NOT NULL
    ALTER DATABASE RetailStore SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE IF EXISTS RetailStore;
GO

CREATE DATABASE RetailStore;
GO

USE RetailStore;
GO

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) CONSTRAINT PK_Products PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Products_Name UNIQUE,
    CategoryId INT NOT NULL CONSTRAINT FK_Products_Categories REFERENCES Categories(CategoryId),
    Price DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    StockQuantity INT NOT NULL CONSTRAINT CK_Products_StockQuantity CHECK (StockQuantity >= 0),
    MinStock INT NOT NULL CONSTRAINT CK_Products_MinStock CHECK (MinStock >= 0)
);

CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) CONSTRAINT PK_Customers PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL CONSTRAINT UQ_Customers_Email UNIQUE
);

CREATE TABLE Sales (
    SaleId INT IDENTITY(1,1) CONSTRAINT PK_Sales PRIMARY KEY,
    ProductId INT NOT NULL CONSTRAINT FK_Sales_Products REFERENCES Products(ProductId),
    CustomerId INT NULL CONSTRAINT FK_Sales_Customers REFERENCES Customers(CustomerId),
    Quantity INT NOT NULL CONSTRAINT CK_Sales_Quantity CHECK (Quantity > 0),
    Price DECIMAL(10,2) NOT NULL CONSTRAINT CK_Sales_Price CHECK (Price > 0),
    SaleDate DATETIME NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT GETDATE()
);

CREATE TABLE Forecasts (
    ProductId INT NOT NULL CONSTRAINT PK_Forecasts PRIMARY KEY
        CONSTRAINT FK_Forecasts_Products REFERENCES Products(ProductId) ON DELETE CASCADE,
    AvgWeeklySales DECIMAL(10,2) NOT NULL,
    RecommendedOrder INT NOT NULL,
    CalculatedAt DATETIME NOT NULL CONSTRAINT DF_Forecasts_CalculatedAt DEFAULT GETDATE()
);
GO
