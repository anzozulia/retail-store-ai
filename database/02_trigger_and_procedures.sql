USE RetailStore;
GO

CREATE TRIGGER trg_Sales_Insert
ON Sales
AFTER INSERT
AS
BEGIN
    IF EXISTS (SELECT *
               FROM inserted i
               JOIN Products p ON p.ProductId = i.ProductId
               WHERE p.StockQuantity < i.Quantity)
    BEGIN
        THROW 50001, 'Not enough stock for this product.', 1;
    END

    UPDATE p
    SET p.StockQuantity = p.StockQuantity - i.Quantity
    FROM Products p
    JOIN inserted i ON i.ProductId = p.ProductId;
END
GO

CREATE PROCEDURE usp_RestockProduct
    @ProductId INT,
    @Quantity INT
AS
BEGIN
    IF @Quantity <= 0
        THROW 50002, 'Quantity must be greater than zero.', 1;

    UPDATE Products
    SET StockQuantity = StockQuantity + @Quantity
    WHERE ProductId = @ProductId;
END
GO

CREATE PROCEDURE usp_CalculateForecast
AS
BEGIN
    DELETE FROM Forecasts;

    INSERT INTO Forecasts (ProductId, AvgWeeklySales, RecommendedOrder)
    SELECT p.ProductId, ISNULL(SUM(s.Quantity), 0) / 4.0, 0
    FROM Products p
    LEFT JOIN Sales s ON s.ProductId = p.ProductId
        AND s.SaleDate >= DATEADD(DAY, -28, CAST(GETDATE() AS DATE))
    GROUP BY p.ProductId;

    UPDATE f
    SET f.RecommendedOrder = CEILING(f.AvgWeeklySales) + p.MinStock - p.StockQuantity
    FROM Forecasts f
    JOIN Products p ON p.ProductId = f.ProductId
    WHERE CEILING(f.AvgWeeklySales) + p.MinStock - p.StockQuantity > 0;
END
GO
