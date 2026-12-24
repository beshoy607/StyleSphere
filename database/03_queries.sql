-- Questions a shop owner would ask, answered from the StyleSphere database.
-- Run after 01_schema.sql and 02_seed.sql. A sale is a Completed order.
-- Item revenue is before tax; [Order].TotalAmount includes the 14% tax.

-- 1. Which products are about to run out? (JOIN, filter)
SELECT p.Name, c.Name AS Category, p.Stock
FROM Product p
JOIN Category c ON c.CategoryID = p.CategoryID
WHERE p.Stock <= 10
ORDER BY p.Stock, p.Name;
GO

-- 2. How many products are in each category, and what is the stock worth?
--    LEFT JOIN keeps a category that has no products yet. (GROUP BY)
SELECT c.Name AS Category,
       COUNT(p.ProductID) AS Products,
       COALESCE(SUM(p.Price * p.Stock), 0) AS StockValue
FROM Category c
LEFT JOIN Product p ON p.CategoryID = c.CategoryID
GROUP BY c.CategoryID, c.Name
ORDER BY StockValue DESC;
GO

-- 3. How many orders are in each status, and what share is that? (window over an aggregate)
SELECT Status,
       COUNT(*) AS Orders,
       CAST(100.0 * COUNT(*) / SUM(COUNT(*)) OVER () AS DECIMAL(5,1)) AS PercentOfOrders
FROM [Order]
GROUP BY Status
ORDER BY Orders DESC;
GO

-- 4. Which products bring in the most money? (three-table JOIN, GROUP BY)
SELECT TOP (10) p.Name, SUM(oi.Quantity) AS UnitsSold, SUM(oi.Quantity * oi.Price) AS Revenue
FROM OrderItem oi
JOIN [Order] o ON o.OrderID = oi.OrderID
JOIN Product p ON p.ProductID = oi.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductID, p.Name
ORDER BY Revenue DESC;
GO

-- 5. Which products have never been ordered? (NOT EXISTS)
SELECT p.Name, p.Stock
FROM Product p
WHERE NOT EXISTS (SELECT 1 FROM OrderItem oi WHERE oi.ProductID = p.ProductID)
ORDER BY p.Name;
GO

-- 6. Which customers registered but never ordered? (LEFT JOIN ... IS NULL)
SELECT u.Name, u.Email
FROM [User] u
LEFT JOIN [Order] o ON o.UserID = u.UserID
WHERE u.Role = 'Customer' AND o.OrderID IS NULL
ORDER BY u.Name;
GO

-- 7. Which customers spent more than the average customer? (CTE used twice)
WITH Spending AS (
    SELECT UserID, SUM(TotalAmount) AS Spent
    FROM [Order]
    WHERE Status = 'Completed'
    GROUP BY UserID
)
SELECT u.Name, s.Spent
FROM Spending s
JOIN [User] u ON u.UserID = s.UserID
WHERE s.Spent > (SELECT AVG(Spent) FROM Spending)
ORDER BY s.Spent DESC;
GO

-- 8. How do sales grow month by month? (LAG and a running total)
WITH Monthly AS (
    SELECT DATEFROMPARTS(YEAR(OrderDate), MONTH(OrderDate), 1) AS SalesMonth,
           SUM(TotalAmount) AS Revenue
    FROM [Order]
    WHERE Status = 'Completed'
    GROUP BY DATEFROMPARTS(YEAR(OrderDate), MONTH(OrderDate), 1)
)
SELECT SalesMonth,
       Revenue,
       Revenue - LAG(Revenue) OVER (ORDER BY SalesMonth) AS ChangeFromLastMonth,
       SUM(Revenue) OVER (ORDER BY SalesMonth ROWS UNBOUNDED PRECEDING) AS RunningTotal
FROM Monthly
ORDER BY SalesMonth;
GO

-- 9. What are the two best sellers in each category? (RANK with PARTITION BY)
WITH Sales AS (
    SELECT c.Name AS Category, p.Name AS Product, SUM(oi.Quantity) AS UnitsSold,
           RANK() OVER (PARTITION BY c.CategoryID ORDER BY SUM(oi.Quantity) DESC) AS Place
    FROM OrderItem oi
    JOIN [Order] o ON o.OrderID = oi.OrderID
    JOIN Product p ON p.ProductID = oi.ProductID
    JOIN Category c ON c.CategoryID = p.CategoryID
    WHERE o.Status = 'Completed'
    GROUP BY c.CategoryID, c.Name, p.ProductID, p.Name
)
SELECT Category, Place, Product, UnitsSold
FROM Sales
WHERE Place <= 2
ORDER BY Category, Place, Product;
GO

-- 10. How many days pass between one order and the next, per customer? (LAG per partition)
WITH Gaps AS (
    SELECT UserID,
           DATEDIFF(DAY, LAG(OrderDate) OVER (PARTITION BY UserID ORDER BY OrderDate, OrderID), OrderDate) AS DaysSinceLast
    FROM [Order]
    WHERE Status <> 'Cancelled'
)
SELECT u.Name, COUNT(*) AS Orders, AVG(1.0 * g.DaysSinceLast) AS AverageGapInDays
FROM Gaps g
JOIN [User] u ON u.UserID = g.UserID
GROUP BY u.UserID, u.Name
HAVING COUNT(*) > 1
ORDER BY AverageGapInDays;
GO

-- 11. Which pairs of products are bought together most often? (self JOIN)
SELECT TOP (10) p1.Name AS Product, p2.Name AS BoughtWith, COUNT(*) AS OrdersTogether
FROM OrderItem a
JOIN OrderItem b ON b.OrderID = a.OrderID AND b.ProductID > a.ProductID
JOIN Product p1 ON p1.ProductID = a.ProductID
JOIN Product p2 ON p2.ProductID = b.ProductID
GROUP BY p1.ProductID, p1.Name, p2.ProductID, p2.Name
ORDER BY OrdersTogether DESC, Product, BoughtWith;
GO

-- 12. Which well-rated products deserve a place on the home page?
--     Two reviews at least, so one happy customer does not decide it. (HAVING)
SELECT p.Name, COUNT(*) AS Reviews, CAST(AVG(1.0 * r.Rating) AS DECIMAL(3,2)) AS AverageRating
FROM Review r
JOIN Product p ON p.ProductID = r.ProductID
GROUP BY p.ProductID, p.Name
HAVING COUNT(*) >= 2 AND AVG(1.0 * r.Rating) >= 4
ORDER BY AverageRating DESC, Reviews DESC;
GO
