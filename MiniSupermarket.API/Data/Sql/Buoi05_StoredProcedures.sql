-- =========================================================================
-- Họ tên sinh viên: Nguyễn Thành Nhân
-- Mã sinh viên: 2124110299
-- Lớp học phần: CCQ2411G
-- Mô tả: Các Stored Procedure MySQL / MariaDB (XAMPP) phục vụ Thực hành Buổi 5
-- =========================================================================

USE MiniSupermarketDb;

-- 1. sp_GetRevenueByCashier: Thống kê tổng hợp doanh thu theo từng thu ngân
DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier;
DELIMITER $$
CREATE PROCEDURE sp_GetRevenueByCashier()
BEGIN
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
        COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END$$
DELIMITER ;

-- 2. sp_GetRevenueByDateRange (Bài tập 3.1): Doanh thu theo thu ngân trong khoảng ngày
DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange;
DELIMITER $$
CREATE PROCEDURE sp_GetRevenueByDateRange(
    IN FromDate DATETIME,
    IN ToDate DATETIME
)
BEGIN
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        COALESCE(SUM(FinalAmount), 0) AS TotalRevenue,
        COALESCE(SUM(RewardPoints), 0) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= FromDate AND CreatedDate <= ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END$$
DELIMITER ;

-- 3. sp_GetTop5SellingProducts (Bài tập 3.2): Top 5 sản phẩm bán chạy nhất
DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts;
DELIMITER $$
CREATE PROCEDURE sp_GetTop5SellingProducts()
BEGIN
    SELECT
        p.ProductId,
        p.Barcode,
        p.ProductName,
        COALESCE(SUM(od.Quantity), 0) AS TotalQuantitySold,
        COALESCE(SUM(od.LineTotal), 0) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC
    LIMIT 5;
END$$
DELIMITER ;

-- Kiểm tra nhanh trên phpMyAdmin / MySQL CLI:
-- CALL sp_GetRevenueByCashier();
-- CALL sp_GetRevenueByDateRange('2026-10-01 00:00:00', '2026-10-01 23:59:59');
-- CALL sp_GetTop5SellingProducts();
