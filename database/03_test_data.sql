USE RetailStore;
GO

INSERT INTO Categories (Name) VALUES
('Food'),
('Drinks'),
('Household'),
('Personal care');

INSERT INTO Products (Name, CategoryId, Price, StockQuantity, MinStock) VALUES
('Product_1', 1, 45.50, 120, 20),
('Product_2', 1, 32.00, 30, 20),
('Product_3', 1, 89.90, 8, 10),
('Product_4', 2, 28.00, 60, 20),
('Product_5', 2, 64.50, 15, 20),
('Product_6', 2, 120.00, 45, 10),
('Product_7', 3, 75.00, 25, 15),
('Product_8', 3, 210.00, 12, 15),
('Product_9', 4, 55.00, 70, 10),
('Product_10', 4, 149.00, 40, 15);

INSERT INTO Customers (Name, Email) VALUES
('Customer_1', 'customer1@example.com'),
('Customer_2', 'customer2@example.com'),
('Customer_3', 'customer3@example.com'),
('Customer_4', 'customer4@example.com'),
('Customer_5', 'customer5@example.com'),
('Customer_6', 'customer6@example.com'),
('Customer_7', 'customer7@example.com'),
('Customer_8', 'customer8@example.com'),
('Customer_9', 'customer9@example.com'),
('Customer_10', 'customer10@example.com');
GO

DISABLE TRIGGER trg_Sales_Insert ON Sales;
GO

DECLARE @Day INT = 56;
DECLARE @Date DATETIME;
DECLARE @Weekend INT;

WHILE @Day > 0
BEGIN
    SET @Date = DATEADD(DAY, -@Day, GETDATE());
    SET @Weekend = CASE WHEN DATENAME(WEEKDAY, @Date) IN ('Saturday', 'Sunday') THEN 2 ELSE 0 END;

    INSERT INTO Sales (ProductId, CustomerId, Quantity, Price, SaleDate)
    SELECT ProductId,
           (ProductId + @Day) % 10 + 1,
           1 + ProductId % 4 + (ProductId + @Day) % 3 + @Weekend,
           Price,
           @Date
    FROM Products;

    SET @Day = @Day - 1;
END
GO

ENABLE TRIGGER trg_Sales_Insert ON Sales;
GO

EXEC usp_CalculateForecast;
GO
