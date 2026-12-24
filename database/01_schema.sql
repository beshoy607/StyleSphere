-- StyleSphere schema (SQL Server)
-- Run it on an empty database:
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE StyleSphereShop"
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -d StyleSphereShop -i database/01_schema.sql

SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE [User] (
    UserID   INT IDENTITY(1,1) CONSTRAINT PK_User PRIMARY KEY,
    Name     NVARCHAR(100) NOT NULL,
    Email    NVARCHAR(100) NOT NULL CONSTRAINT UQ_User_Email UNIQUE,
    Phone    NVARCHAR(20)  NULL,
    Password NVARCHAR(255) NOT NULL, -- a salted hash, never the password itself
    Role     NVARCHAR(20)  NOT NULL
        CONSTRAINT DF_User_Role DEFAULT 'Customer'
        CONSTRAINT CK_User_Role CHECK (Role IN ('Customer', 'Admin'))
);

CREATE TABLE Category (
    CategoryID  INT IDENTITY(1,1) CONSTRAINT PK_Category PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL CONSTRAINT UQ_Category_Name UNIQUE,
    Description NVARCHAR(500) NULL
);

CREATE TABLE Product (
    ProductID   INT IDENTITY(1,1) CONSTRAINT PK_Product PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Price       DECIMAL(10,2) NOT NULL CONSTRAINT CK_Product_Price CHECK (Price > 0),
    Stock       INT NOT NULL CONSTRAINT CK_Product_Stock CHECK (Stock >= 0),
    Image       NVARCHAR(255) NULL,
    CategoryID  INT NOT NULL
        CONSTRAINT FK_Product_Category REFERENCES Category(CategoryID)
);

-- One cart per customer, and one line per product inside it.
CREATE TABLE Cart (
    CartID INT IDENTITY(1,1) CONSTRAINT PK_Cart PRIMARY KEY,
    UserID INT NOT NULL
        CONSTRAINT UQ_Cart_User UNIQUE
        CONSTRAINT FK_Cart_User REFERENCES [User](UserID) ON DELETE CASCADE
);

CREATE TABLE CartItem (
    CartItemID INT IDENTITY(1,1) CONSTRAINT PK_CartItem PRIMARY KEY,
    CartID     INT NOT NULL CONSTRAINT FK_CartItem_Cart REFERENCES Cart(CartID) ON DELETE CASCADE,
    ProductID  INT NOT NULL CONSTRAINT FK_CartItem_Product REFERENCES Product(ProductID) ON DELETE CASCADE,
    Quantity   INT NOT NULL CONSTRAINT CK_CartItem_Quantity CHECK (Quantity > 0),
    CONSTRAINT UQ_CartItem_Cart_Product UNIQUE (CartID, ProductID)
);

-- TotalAmount is what the customer pays: the items plus 14% tax.
CREATE TABLE [Order] (
    OrderID     INT IDENTITY(1,1) CONSTRAINT PK_Order PRIMARY KEY,
    UserID      INT NOT NULL CONSTRAINT FK_Order_User REFERENCES [User](UserID),
    OrderDate   DATE NOT NULL CONSTRAINT DF_Order_Date DEFAULT GETDATE(),
    Status      NVARCHAR(50) NOT NULL
        CONSTRAINT DF_Order_Status DEFAULT 'Processing'
        CONSTRAINT CK_Order_Status CHECK (Status IN ('Processing', 'Shipped', 'Completed', 'Cancelled')),
    TotalAmount DECIMAL(10,2) NOT NULL CONSTRAINT CK_Order_Total CHECK (TotalAmount >= 0)
);

-- Price is copied from the product when the order is placed, so later price
-- changes do not rewrite old orders.
CREATE TABLE OrderItem (
    OrderItemID INT IDENTITY(1,1) CONSTRAINT PK_OrderItem PRIMARY KEY,
    OrderID     INT NOT NULL CONSTRAINT FK_OrderItem_Order REFERENCES [Order](OrderID) ON DELETE CASCADE,
    ProductID   INT NOT NULL CONSTRAINT FK_OrderItem_Product REFERENCES Product(ProductID),
    Quantity    INT NOT NULL CONSTRAINT CK_OrderItem_Quantity CHECK (Quantity > 0),
    Price       DECIMAL(10,2) NOT NULL CONSTRAINT CK_OrderItem_Price CHECK (Price > 0),
    CONSTRAINT UQ_OrderItem_Order_Product UNIQUE (OrderID, ProductID)
);

CREATE TABLE Payment (
    PaymentID   INT IDENTITY(1,1) CONSTRAINT PK_Payment PRIMARY KEY,
    OrderID     INT NOT NULL
        CONSTRAINT UQ_Payment_Order UNIQUE
        CONSTRAINT FK_Payment_Order REFERENCES [Order](OrderID) ON DELETE CASCADE,
    Amount      DECIMAL(10,2) NOT NULL CONSTRAINT CK_Payment_Amount CHECK (Amount >= 0),
    PaymentDate DATE NOT NULL CONSTRAINT DF_Payment_Date DEFAULT GETDATE(),
    Method      NVARCHAR(50) NOT NULL
        CONSTRAINT CK_Payment_Method CHECK (Method IN ('Credit Card', 'Debit Card', 'Cash')),
    Status      NVARCHAR(50) NOT NULL
        CONSTRAINT DF_Payment_Status DEFAULT 'Pending'
        CONSTRAINT CK_Payment_Status CHECK (Status IN ('Pending', 'Completed', 'Failed', 'Refunded'))
);

CREATE TABLE Shipper (
    ShipperID INT IDENTITY(1,1) CONSTRAINT PK_Shipper PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL CONSTRAINT UQ_Shipper_Name UNIQUE,
    Address   NVARCHAR(255) NULL
);

CREATE TABLE Shipment (
    ShipmentID INT IDENTITY(1,1) CONSTRAINT PK_Shipment PRIMARY KEY,
    OrderID    INT NOT NULL
        CONSTRAINT UQ_Shipment_Order UNIQUE
        CONSTRAINT FK_Shipment_Order REFERENCES [Order](OrderID) ON DELETE CASCADE,
    ShipperID  INT NULL CONSTRAINT FK_Shipment_Shipper REFERENCES Shipper(ShipperID) ON DELETE SET NULL,
    Delivery   NVARCHAR(50) NOT NULL
        CONSTRAINT DF_Shipment_Delivery DEFAULT 'Processing'
        CONSTRAINT CK_Shipment_Delivery CHECK (Delivery IN ('Processing', 'In Transit', 'Delivered', 'Cancelled'))
);

CREATE TABLE Review (
    ReviewID   INT IDENTITY(1,1) CONSTRAINT PK_Review PRIMARY KEY,
    UserID     INT NOT NULL CONSTRAINT FK_Review_User REFERENCES [User](UserID),
    ProductID  INT NOT NULL CONSTRAINT FK_Review_Product REFERENCES Product(ProductID) ON DELETE CASCADE,
    ReviewDate DATE NOT NULL CONSTRAINT DF_Review_Date DEFAULT GETDATE(),
    Comment    NVARCHAR(1000) NULL,
    Rating     INT NOT NULL CONSTRAINT CK_Review_Rating CHECK (Rating BETWEEN 1 AND 5),
    CONSTRAINT UQ_Review_User_Product UNIQUE (UserID, ProductID)
);

-- SQL Server does not index foreign keys on its own. The unique constraints
-- above already cover Cart, CartItem(CartID), OrderItem(OrderID), Payment,
-- Shipment(OrderID) and Review(UserID).
CREATE INDEX IX_Product_Category  ON Product(CategoryID);
CREATE INDEX IX_CartItem_Product  ON CartItem(ProductID);
CREATE INDEX IX_Order_User_Date   ON [Order](UserID, OrderDate DESC);
CREATE INDEX IX_OrderItem_Product ON OrderItem(ProductID) INCLUDE (Quantity, Price);
CREATE INDEX IX_Review_Product    ON Review(ProductID) INCLUDE (Rating);
GO
