-- Chọn đúng database của ứng dụng trước khi chạy script.
USE [DoThanhThuongMiniSupermarketDb];
GO

-- Báo cáo số hóa đơn và doanh thu theo tài khoản thu ngân.
IF OBJECT_ID(N'dbo.sp_GetRevenueByCashier', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByCashier;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Username AS CashierUsername,
        COUNT(o.OrderId) AS TotalOrders,
        SUM(o.TotalAmount) AS TotalRevenue,
        SUM(o.RewardPointsAwarded) AS TotalPointsAwarded
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    WHERE u.Role = N'Cashier'
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC;
END;
GO

-- Bài tập 3.1: doanh thu theo khoảng ngày.
IF OBJECT_ID(N'dbo.sp_GetRevenueByDateRange', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.Username AS CashierUsername,
        COUNT(o.OrderId) AS TotalOrders,
        SUM(o.TotalAmount) AS TotalRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    WHERE u.Role = N'Cashier'
      AND o.OrderDate >= @FromDate
      AND o.OrderDate <= @ToDate
    GROUP BY u.Username
    ORDER BY TotalRevenue DESC;
END;
GO

-- Bài tập 3.2: năm sản phẩm bán được nhiều nhất.
IF OBJECT_ID(N'dbo.sp_GetTop5SellingProducts', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (5)
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.Quantity * od.UnitPrice) AS TotalRevenue
    FROM dbo.OrderDetails AS od
    INNER JOIN dbo.Products AS p ON p.ProductId = od.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END;
GO
