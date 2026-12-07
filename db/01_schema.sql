/*
  PixelMarket schema: a small online shop that sells video games.

  The DbTool runs this for you (dotnet run --project src/PixelMarket.Database).
  It is also safe to run by hand: it drops and recreates every table.
*/

DROP TABLE IF EXISTS dbo.ProductViews;
DROP TABLE IF EXISTS dbo.Reviews;
DROP TABLE IF EXISTS dbo.OrderItems;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.Customers;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.Genres;
DROP TABLE IF EXISTS dbo.Employees;
GO

CREATE TABLE dbo.Genres (
    GenreId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Genres PRIMARY KEY,
    Name    nvarchar(50)      NOT NULL CONSTRAINT UQ_Genres_Name UNIQUE
);

CREATE TABLE dbo.Products (
    ProductId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name           nvarchar(100)     NOT NULL,
    GenreId        int               NOT NULL CONSTRAINT FK_Products_Genres REFERENCES dbo.Genres (GenreId),
    Price          decimal(10,2)     NOT NULL CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    ReleaseDate    date              NOT NULL,
    StockQuantity  int               NOT NULL CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    IsDiscontinued bit               NOT NULL CONSTRAINT DF_Products_IsDiscontinued DEFAULT (0)
);

CREATE TABLE dbo.Customers (
    CustomerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    FirstName  nvarchar(50)      NOT NULL,
    LastName   nvarchar(50)      NOT NULL,
    Email      nvarchar(254)     NOT NULL CONSTRAINT UQ_Customers_Email UNIQUE,
    Country    nvarchar(50)      NOT NULL,
    JoinedOn   date              NOT NULL
);

CREATE TABLE dbo.Orders (
    OrderId    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId int               NOT NULL CONSTRAINT FK_Orders_Customers REFERENCES dbo.Customers (CustomerId),
    OrderDate  datetime2(0)      NOT NULL,
    Status     nvarchar(20)      NOT NULL
        CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Pending', N'Shipped', N'Cancelled'))
);

CREATE TABLE dbo.OrderItems (
    OrderItemId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId     int               NOT NULL
        CONSTRAINT FK_OrderItems_Orders REFERENCES dbo.Orders (OrderId) ON DELETE CASCADE,
    ProductId   int               NOT NULL CONSTRAINT FK_OrderItems_Products REFERENCES dbo.Products (ProductId),
    Quantity    int               NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    UnitPrice   decimal(10,2)     NOT NULL   -- what the customer paid; can differ from today's Products.Price
);

CREATE TABLE dbo.Reviews (
    ReviewId   int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reviews PRIMARY KEY,
    ProductId  int               NOT NULL CONSTRAINT FK_Reviews_Products REFERENCES dbo.Products (ProductId),
    CustomerId int               NOT NULL CONSTRAINT FK_Reviews_Customers REFERENCES dbo.Customers (CustomerId),
    Rating     tinyint           NOT NULL CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5),
    Comment    nvarchar(500)     NULL,
    CreatedOn  datetime2(0)      NOT NULL,
    CONSTRAINT UQ_Reviews_Product_Customer UNIQUE (ProductId, CustomerId)
);

CREATE TABLE dbo.Employees (
    EmployeeId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    FullName   nvarchar(100)     NOT NULL,
    Title      nvarchar(100)     NOT NULL,
    ManagerId  int               NULL CONSTRAINT FK_Employees_Manager REFERENCES dbo.Employees (EmployeeId),
    HireDate   date              NOT NULL
);

-- A big log table for Module 05 (indexes and execution plans).
-- It starts with only its clustered primary key: adding the right indexes is your job.
-- No foreign keys on purpose, as is common for high-volume log tables.
CREATE TABLE dbo.ProductViews (
    ViewId     bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductViews PRIMARY KEY,
    ProductId  int                  NOT NULL,
    CustomerId int                  NULL,       -- NULL = a visitor who was not signed in
    ViewedAt   datetime2(0)         NOT NULL,
    Source     varchar(20)          NOT NULL    -- 'search', 'home', 'wishlist' or 'ad'
);
GO
