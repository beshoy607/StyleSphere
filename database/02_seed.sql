-- Demo data for StyleSphere: invented customers, orders and reviews.
-- Run it once, on a database that 01_schema.sql has just created:
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -d StyleSphereShop -i database/02_seed.sql
--
-- Demo accounts, for a local copy only:
--   admin@stylesphere.example      demo-admin
--   john.doe@stylesphere.example   demo-customer   (the same for every customer)

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF EXISTS (SELECT 1 FROM [User])
    THROW 50000, 'This database already has users. The demo data is only for an empty one.', 1;

DECLARE @AdminHash NVARCHAR(255) = N'AQAAAAIAAYagAAAAEBLhHElsZxE4X95HbgBdAgnaZNcDIryb/4yErJeZzTI4Ru+C3OpOnUB392GqPVcZ3w==';
DECLARE @CustomerHash NVARCHAR(255) = N'AQAAAAIAAYagAAAAENMpBB227lbVQHHZcWciUxo4gxgpGxe8grAPuDAVF1jhzQqG3urw0XaYb39ywqniAw==';

BEGIN TRANSACTION;

SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (UserID, Name, Email, Phone, Password, Role) VALUES
    (1, N'Demo Admin', N'admin@stylesphere.example', NULL, @AdminHash, N'Admin'),
    (2, N'John Doe', N'john.doe@stylesphere.example', N'555-0101', @CustomerHash, N'Customer'),
    (3, N'Jane Smith', N'jane.smith@stylesphere.example', N'555-0102', @CustomerHash, N'Customer'),
    (4, N'Mike Johnson', N'mike.johnson@stylesphere.example', N'555-0103', @CustomerHash, N'Customer'),
    (5, N'Sarah Williams', N'sarah.williams@stylesphere.example', N'555-0104', @CustomerHash, N'Customer'),
    (6, N'David Brown', N'david.brown@stylesphere.example', N'555-0105', @CustomerHash, N'Customer'),
    (7, N'Emily Davis', N'emily.davis@stylesphere.example', N'555-0106', @CustomerHash, N'Customer'),
    (8, N'Chris Miller', N'chris.miller@stylesphere.example', N'555-0107', @CustomerHash, N'Customer'),
    (9, N'Lisa Wilson', N'lisa.wilson@stylesphere.example', N'555-0108', @CustomerHash, N'Customer'),
    (10, N'Mona Adel', N'mona.adel@stylesphere.example', N'555-0109', @CustomerHash, N'Customer'),
    (11, N'Karim Hassan', N'karim.hassan@stylesphere.example', N'555-0110', @CustomerHash, N'Customer'),
    (12, N'Nour Samir', N'nour.samir@stylesphere.example', N'555-0111', @CustomerHash, N'Customer'),
    (13, N'Tarek Fouad', N'tarek.fouad@stylesphere.example', N'555-0112', @CustomerHash, N'Customer'),
    (14, N'Salma Ali', N'salma.ali@stylesphere.example', N'555-0113', @CustomerHash, N'Customer'),
    (15, N'Youssef Nabil', N'youssef.nabil@stylesphere.example', N'555-0114', @CustomerHash, N'Customer');
SET IDENTITY_INSERT [User] OFF;

SET IDENTITY_INSERT Category ON;
INSERT INTO Category (CategoryID, Name, Description) VALUES
    (1, N'Men', N'Clothing and accessories for men'),
    (2, N'Women', N'Clothing and accessories for women'),
    (3, N'Kids', N'Clothing and accessories for children'),
    (4, N'Shoes', N'Footwear for all occasions'),
    (5, N'Accessories', N'Fashion accessories and add-ons');
SET IDENTITY_INSERT Category OFF;

SET IDENTITY_INSERT Product ON;
INSERT INTO Product (ProductID, Name, Description, Price, Stock, CategoryID) VALUES
    (1, N'Classic White T-Shirt', N'Comfortable cotton t-shirt, perfect for everyday wear', 19.99, 50, 1),
    (2, N'Blue Denim Jeans', N'Classic fit denim jeans, durable and stylish', 49.99, 30, 1),
    (3, N'Black Leather Jacket', N'Genuine leather jacket with zipper closure', 199.99, 15, 1),
    (4, N'Navy Blue Blazer', N'Formal blazer for business and special occasions', 129.99, 20, 1),
    (5, N'Gray Hoodie', N'Warm and comfortable hooded sweatshirt', 39.99, 40, 1),
    (6, N'Floral Summer Dress', N'Light and airy dress perfect for summer', 59.99, 25, 2),
    (7, N'Black High Heels', N'Elegant black heels for formal occasions', 79.99, 18, 2),
    (8, N'Red Handbag', N'Stylish red leather handbag with shoulder strap', 89.99, 12, 2),
    (9, N'White Blouse', N'Classic white blouse for office wear', 34.99, 35, 2),
    (10, N'Denim Skirt', N'Casual denim skirt, perfect for everyday', 29.99, 28, 2),
    (11, N'Running Shoes', N'Comfortable athletic shoes for running and sports', 69.99, 45, 4),
    (12, N'Brown Leather Boots', N'Durable leather boots for winter', 99.99, 22, 4),
    (13, N'White Sneakers', N'Classic white sneakers, versatile and stylish', 54.99, 38, 4),
    (14, N'Black Dress Shoes', N'Formal black shoes for business attire', 89.99, 20, 4),
    (15, N'Sandals', N'Comfortable sandals for summer', 24.99, 50, 4),
    (16, N'Leather Belt', N'Genuine leather belt with silver buckle', 29.99, 40, 5),
    (17, N'Sunglasses', N'UV protection sunglasses with stylish frame', 39.99, 30, 5),
    (18, N'Wristwatch', N'Elegant wristwatch with leather strap', 79.99, 15, 5),
    (19, N'Baseball Cap', N'Adjustable baseball cap, one size fits all', 19.99, 60, 5),
    (20, N'Scarf', N'Warm woolen scarf for winter', 24.99, 35, 5),
    (21, N'Striped Polo Shirt', N'Cotton polo with a ribbed collar', 29.99, 42, 1),
    (22, N'Slim Chino Trousers', N'Stretch chinos for work or weekends', 44.99, 26, 1),
    (23, N'Linen Shirt', N'Breathable linen shirt for warm days', 39.99, 0, 1),
    (24, N'Wool Overcoat', N'Knee-length wool coat with two buttons', 179.99, 8, 1),
    (25, N'Knitted Cardigan', N'Soft long-sleeved cardigan with pockets', 49.99, 24, 2),
    (26, N'Pleated Midi Skirt', N'Pleated skirt with an elastic waist', 42.99, 19, 2),
    (27, N'High Waist Jeans', N'High waist jeans with a straight leg', 54.99, 31, 2),
    (28, N'Trench Coat', N'Belted trench coat with a storm flap', 149.99, 6, 2),
    (29, N'Dinosaur T-Shirt', N'Printed cotton t-shirt, ages 3 to 8', 14.99, 55, 3),
    (30, N'Kids Denim Overalls', N'Adjustable denim overalls', 34.99, 22, 3),
    (31, N'Rain Jacket', N'Waterproof jacket with a hood, ages 4 to 10', 39.99, 9, 3),
    (32, N'Cotton Pyjamas', N'Two-piece pyjama set', 24.99, 33, 3),
    (33, N'School Backpack', N'Two compartments and padded straps', 29.99, 17, 3),
    (34, N'Kids Sneakers', N'Light sneakers with a strap', 32.99, 27, 4),
    (35, N'Ankle Boots', N'Suede ankle boots with a side zip', 84.99, 13, 4),
    (36, N'Leather Loafers', N'Slip-on loafers with a soft sole', 74.99, 4, 4),
    (37, N'Canvas Tote Bag', N'Heavy canvas tote with an inner pocket', 22.99, 48, 5),
    (38, N'Silver Necklace', N'Sterling silver chain, 45 cm', 59.99, 16, 5),
    (39, N'Leather Wallet', N'Six card slots and a coin pocket', 34.99, 29, 5),
    (40, N'Wool Gloves', N'Knitted gloves with touchscreen fingertips', 17.99, 3, 5);
SET IDENTITY_INSERT Product OFF;

SET IDENTITY_INSERT Shipper ON;
INSERT INTO Shipper (ShipperID, Name, Address) VALUES
    (1, N'Nile Express', N'12 Port Road, Alexandria'),
    (2, N'Delta Couriers', N'4 Station Street, Tanta'),
    (3, N'Cairo Same Day', N'88 Ring Road, Cairo');
SET IDENTITY_INSERT Shipper OFF;

SET IDENTITY_INSERT [Order] ON;
INSERT INTO [Order] (OrderID, UserID, OrderDate, Status, TotalAmount) VALUES
    (1, 8, N'2025-07-03', N'Completed', 0),
    (2, 12, N'2025-07-07', N'Completed', 0),
    (3, 3, N'2025-07-09', N'Completed', 0),
    (4, 5, N'2025-07-13', N'Completed', 0),
    (5, 11, N'2025-07-14', N'Completed', 0),
    (6, 4, N'2025-07-15', N'Completed', 0),
    (7, 4, N'2025-07-18', N'Cancelled', 0),
    (8, 3, N'2025-07-23', N'Completed', 0),
    (9, 2, N'2025-07-27', N'Completed', 0),
    (10, 2, N'2025-07-30', N'Completed', 0),
    (11, 3, N'2025-08-01', N'Completed', 0),
    (12, 5, N'2025-08-03', N'Completed', 0),
    (13, 5, N'2025-08-09', N'Completed', 0),
    (14, 2, N'2025-08-16', N'Completed', 0),
    (15, 2, N'2025-08-20', N'Completed', 0),
    (16, 8, N'2025-08-23', N'Completed', 0),
    (17, 11, N'2025-08-27', N'Completed', 0),
    (18, 7, N'2025-08-31', N'Completed', 0),
    (19, 2, N'2025-09-01', N'Cancelled', 0),
    (20, 3, N'2025-09-03', N'Completed', 0),
    (21, 2, N'2025-09-08', N'Completed', 0),
    (22, 6, N'2025-09-11', N'Completed', 0),
    (23, 9, N'2025-09-13', N'Completed', 0),
    (24, 11, N'2025-09-14', N'Completed', 0),
    (25, 2, N'2025-09-18', N'Completed', 0),
    (26, 2, N'2025-09-19', N'Completed', 0),
    (27, 2, N'2025-09-23', N'Completed', 0),
    (28, 5, N'2025-09-28', N'Cancelled', 0),
    (29, 8, N'2025-10-04', N'Completed', 0),
    (30, 10, N'2025-10-09', N'Completed', 0),
    (31, 4, N'2025-10-10', N'Processing', 0),
    (32, 11, N'2025-10-16', N'Completed', 0),
    (33, 9, N'2025-10-18', N'Processing', 0),
    (34, 6, N'2025-10-23', N'Completed', 0),
    (35, 9, N'2025-10-29', N'Processing', 0),
    (36, 11, N'2025-10-30', N'Completed', 0),
    (37, 4, N'2025-11-03', N'Shipped', 0),
    (38, 2, N'2025-11-05', N'Processing', 0),
    (39, 2, N'2025-11-12', N'Processing', 0),
    (40, 3, N'2025-11-19', N'Processing', 0);
SET IDENTITY_INSERT [Order] OFF;

INSERT INTO OrderItem (OrderID, ProductID, Quantity, Price)
SELECT v.OrderID, v.ProductID, v.Quantity, p.Price
FROM (VALUES
    (1, 13, 1),
    (1, 28, 3),
    (2, 3, 2),
    (2, 30, 1),
    (3, 13, 1),
    (3, 27, 2),
    (3, 35, 1),
    (4, 3, 2),
    (4, 16, 2),
    (4, 17, 2),
    (4, 35, 1),
    (5, 3, 1),
    (5, 7, 1),
    (5, 17, 1),
    (5, 26, 1),
    (6, 13, 3),
    (6, 16, 1),
    (6, 20, 1),
    (6, 29, 1),
    (7, 24, 1),
    (8, 35, 1),
    (8, 38, 1),
    (9, 8, 1),
    (9, 24, 2),
    (10, 21, 1),
    (10, 26, 1),
    (10, 38, 3),
    (11, 9, 1),
    (11, 20, 3),
    (11, 33, 2),
    (11, 37, 2),
    (12, 24, 3),
    (13, 2, 1),
    (13, 9, 1),
    (13, 33, 2),
    (14, 6, 2),
    (15, 6, 2),
    (15, 14, 1),
    (15, 28, 2),
    (16, 15, 3),
    (17, 15, 2),
    (18, 37, 1),
    (19, 21, 2),
    (19, 26, 2),
    (19, 27, 1),
    (19, 34, 1),
    (20, 30, 2),
    (20, 36, 2),
    (20, 37, 2),
    (21, 8, 2),
    (21, 20, 3),
    (21, 33, 1),
    (21, 37, 1),
    (22, 4, 2),
    (22, 10, 2),
    (23, 16, 1),
    (23, 39, 1),
    (24, 13, 1),
    (24, 20, 1),
    (25, 9, 1),
    (25, 13, 3),
    (25, 19, 2),
    (25, 22, 1),
    (26, 9, 2),
    (26, 21, 1),
    (27, 9, 1),
    (27, 25, 1),
    (28, 13, 3),
    (28, 14, 3),
    (28, 17, 1),
    (28, 28, 2),
    (29, 2, 3),
    (30, 14, 2),
    (31, 35, 3),
    (32, 13, 2),
    (32, 25, 1),
    (33, 26, 2),
    (33, 29, 1),
    (34, 25, 1),
    (35, 3, 2),
    (35, 12, 1),
    (35, 16, 2),
    (35, 28, 1),
    (36, 4, 3),
    (36, 5, 1),
    (37, 2, 3),
    (37, 25, 3),
    (38, 13, 2),
    (38, 35, 1),
    (39, 2, 1),
    (39, 10, 1),
    (39, 31, 1),
    (39, 34, 2),
    (40, 17, 3),
    (40, 20, 2),
    (40, 25, 1)
) AS v(OrderID, ProductID, Quantity)
JOIN Product p ON p.ProductID = v.ProductID;

-- Totals come from the items, so they cannot disagree with them.
UPDATE o
SET TotalAmount = t.Subtotal + ROUND(t.Subtotal * 0.14, 2)
FROM [Order] o
JOIN (SELECT OrderID, SUM(Quantity * Price) AS Subtotal FROM OrderItem GROUP BY OrderID) t ON t.OrderID = o.OrderID;

INSERT INTO Payment (OrderID, Amount, PaymentDate, Method, Status)
SELECT o.OrderID, o.TotalAmount, o.OrderDate, v.Method, v.Status
FROM (VALUES
    (1, N'Cash', N'Completed'),
    (2, N'Debit Card', N'Completed'),
    (3, N'Cash', N'Completed'),
    (4, N'Cash', N'Completed'),
    (5, N'Credit Card', N'Completed'),
    (6, N'Credit Card', N'Completed'),
    (7, N'Debit Card', N'Refunded'),
    (8, N'Debit Card', N'Completed'),
    (9, N'Cash', N'Completed'),
    (10, N'Cash', N'Completed'),
    (11, N'Cash', N'Completed'),
    (12, N'Credit Card', N'Completed'),
    (13, N'Cash', N'Completed'),
    (14, N'Credit Card', N'Completed'),
    (15, N'Credit Card', N'Completed'),
    (16, N'Debit Card', N'Completed'),
    (17, N'Credit Card', N'Completed'),
    (18, N'Credit Card', N'Completed'),
    (19, N'Credit Card', N'Refunded'),
    (20, N'Credit Card', N'Completed'),
    (21, N'Credit Card', N'Completed'),
    (22, N'Cash', N'Completed'),
    (23, N'Debit Card', N'Completed'),
    (24, N'Cash', N'Completed'),
    (25, N'Credit Card', N'Completed'),
    (26, N'Cash', N'Completed'),
    (27, N'Cash', N'Completed'),
    (28, N'Credit Card', N'Refunded'),
    (29, N'Debit Card', N'Completed'),
    (30, N'Cash', N'Completed'),
    (31, N'Credit Card', N'Completed'),
    (32, N'Debit Card', N'Completed'),
    (33, N'Debit Card', N'Completed'),
    (34, N'Cash', N'Completed'),
    (35, N'Credit Card', N'Completed'),
    (36, N'Credit Card', N'Completed'),
    (37, N'Credit Card', N'Completed'),
    (38, N'Cash', N'Pending'),
    (39, N'Cash', N'Pending'),
    (40, N'Debit Card', N'Completed')
) AS v(OrderID, Method, Status)
JOIN [Order] o ON o.OrderID = v.OrderID;

INSERT INTO Shipment (OrderID, ShipperID, Delivery) VALUES
    (1, 1, N'Delivered'),
    (2, 2, N'Delivered'),
    (3, 2, N'Delivered'),
    (4, 3, N'Delivered'),
    (5, 1, N'Delivered'),
    (6, 2, N'Delivered'),
    (7, NULL, N'Cancelled'),
    (8, 2, N'Delivered'),
    (9, 1, N'Delivered'),
    (10, 2, N'Delivered'),
    (11, 1, N'Delivered'),
    (12, 3, N'Delivered'),
    (13, 3, N'Delivered'),
    (14, 3, N'Delivered'),
    (15, 2, N'Delivered'),
    (16, 2, N'Delivered'),
    (17, 2, N'Delivered'),
    (18, 1, N'Delivered'),
    (19, NULL, N'Cancelled'),
    (20, 1, N'Delivered'),
    (21, 1, N'Delivered'),
    (22, 2, N'Delivered'),
    (23, 2, N'Delivered'),
    (24, 1, N'Delivered'),
    (25, 3, N'Delivered'),
    (26, 2, N'Delivered'),
    (27, 1, N'Delivered'),
    (28, NULL, N'Cancelled'),
    (29, 3, N'Delivered'),
    (30, 1, N'Delivered'),
    (31, NULL, N'Processing'),
    (32, 2, N'Delivered'),
    (33, NULL, N'Processing'),
    (34, 2, N'Delivered'),
    (35, NULL, N'Processing'),
    (36, 1, N'Delivered'),
    (37, 2, N'In Transit'),
    (38, NULL, N'Processing'),
    (39, NULL, N'Processing'),
    (40, NULL, N'Processing');

INSERT INTO Review (UserID, ProductID, ReviewDate, Comment, Rating) VALUES
    (8, 13, N'2025-07-08', N'Exactly as described.', 5),
    (12, 3, N'2025-07-19', N'Exactly as described.', 5),
    (3, 35, N'2025-07-14', N'Arrived damaged.', 1),
    (5, 3, N'2025-07-23', N'Good, but delivery took a while.', 4),
    (5, 16, N'2025-07-17', N'Nice material, runs slightly large.', 4),
    (5, 35, N'2025-07-25', N'Good, but delivery took a while.', 4),
    (11, 7, N'2025-07-23', N'Great quality, would buy again.', 5),
    (11, 26, N'2025-07-23', N'Fits perfectly and looks good.', 5),
    (4, 20, N'2025-07-21', N'Great quality, would buy again.', 5),
    (4, 29, N'2025-07-26', NULL, 4),
    (3, 38, N'2025-07-30', N'Stitching came loose after two washes.', 2),
    (2, 8, N'2025-07-31', N'Exactly as described.', 5),
    (2, 24, N'2025-08-04', N'Exactly as described.', 5),
    (2, 21, N'2025-08-11', N'Nice material, runs slightly large.', 4),
    (2, 26, N'2025-08-07', N'Exactly as described.', 5),
    (2, 38, N'2025-08-08', NULL, 5),
    (3, 9, N'2025-08-11', NULL, 3),
    (3, 20, N'2025-08-11', N'Good, but delivery took a while.', 4),
    (3, 33, N'2025-08-09', N'It is fine for the price.', 3),
    (3, 37, N'2025-08-08', N'Colour is a bit different from the photo.', 3),
    (5, 2, N'2025-08-19', N'It is fine for the price.', 3),
    (5, 9, N'2025-08-15', N'Fits perfectly and looks good.', 5),
    (5, 33, N'2025-08-15', N'Arrived damaged.', 1),
    (2, 6, N'2025-08-20', N'Colour is a bit different from the photo.', 3),
    (2, 14, N'2025-08-24', N'Arrived damaged.', 1),
    (2, 28, N'2025-08-30', N'Fits perfectly and looks good.', 5),
    (8, 15, N'2025-09-04', N'Fits perfectly and looks good.', 5),
    (11, 15, N'2025-08-31', N'Comfortable and good value.', 4),
    (3, 30, N'2025-09-08', N'Great quality, would buy again.', 5),
    (2, 33, N'2025-09-19', N'Fits perfectly and looks good.', 5),
    (2, 37, N'2025-09-15', N'Great quality, would buy again.', 5),
    (6, 4, N'2025-09-17', NULL, 5),
    (6, 10, N'2025-09-17', N'Good, but delivery took a while.', 4),
    (9, 39, N'2025-09-23', NULL, 3),
    (11, 13, N'2025-09-23', N'Fits perfectly and looks good.', 5),
    (2, 9, N'2025-09-26', N'Good, but delivery took a while.', 4),
    (2, 13, N'2025-09-22', NULL, 5),
    (2, 19, N'2025-09-25', N'Colour is a bit different from the photo.', 3),
    (2, 22, N'2025-09-28', N'Comfortable and good value.', 4),
    (8, 2, N'2025-10-16', N'Comfortable and good value.', 4),
    (10, 14, N'2025-10-18', N'Comfortable and good value.', 4),
    (11, 5, N'2025-11-06', N'It is fine for the price.', 3);

SET IDENTITY_INSERT Cart ON;
INSERT INTO Cart (CartID, UserID) VALUES
    (1, 2),
    (2, 5);
SET IDENTITY_INSERT Cart OFF;

INSERT INTO CartItem (CartID, ProductID, Quantity) VALUES
    (1, 13, 1),
    (1, 18, 2),
    (2, 26, 1);

COMMIT;
