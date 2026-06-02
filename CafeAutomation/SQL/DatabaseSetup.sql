IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CafeAutomationDB')
BEGIN
    CREATE DATABASE CafeAutomationDB;
END
GO

USE CafeAutomationDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        Category_Id   INT IDENTITY(1,1) PRIMARY KEY,
        Category_Name NVARCHAR(100)     NOT NULL
    );
END
GO


IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        Product_Id    INT IDENTITY(1,1)   PRIMARY KEY,
        Product_Name  NVARCHAR(150)       NOT NULL,
        Product_Price DECIMAL(10,2)       NOT NULL,
        Category_Id   INT                 NOT NULL,
        CONSTRAINT FK_Products_Categories
            FOREIGN KEY (Category_Id) REFERENCES Categories(Category_Id)
    );
END
GO


IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        Customer_Id      INT IDENTITY(1,1)  PRIMARY KEY,
        Customer_Name    NVARCHAR(100)      NOT NULL,
        Customer_Surname NVARCHAR(100)      NOT NULL,
        Customer_Phone   NVARCHAR(20)       NOT NULL
    );
END
GO


IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
BEGIN
    CREATE TABLE Orders (
        Order_Id       INT IDENTITY(1,1) PRIMARY KEY,
        Customer_Id    INT              NOT NULL,
        Product_Id     INT              NOT NULL,
        Order_Date     DATETIME         NOT NULL DEFAULT GETDATE(),
        Order_Quantity INT              NOT NULL DEFAULT 1,
        CONSTRAINT FK_Orders_Customers
            FOREIGN KEY (Customer_Id) REFERENCES Customers(Customer_Id),
        CONSTRAINT FK_Orders_Products
            FOREIGN KEY (Product_Id)  REFERENCES Products(Product_Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Categories)
BEGIN
    INSERT INTO Categories (Category_Name) VALUES
        (N'Sıcak İçecekler'),
        (N'Soğuk İçecekler'),
        (N'Tatlılar'),
        (N'Tuzlu Atıştırmalıklar'),
        (N'Sandviç & Tostlar');
END
GO

IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Product_Name, Product_Price, Category_Id) VALUES
        
        (N'Türk Kahvesi',     25.00, 1),
        (N'Espresso',         30.00, 1),
        (N'Cappuccino',       45.00, 1),
        (N'Latte',            50.00, 1),
        (N'Çay',              15.00, 1),
        
        (N'Soğuk Kahve',      55.00, 2),
        (N'Limonata',         40.00, 2),
        (N'Meyve Suyu',       35.00, 2),
        (N'Milkshake',        65.00, 2),
        
        (N'Cheesecake',       80.00, 3),
        (N'Tiramisu',         75.00, 3),
        (N'Brownie',          55.00, 3),
       
        (N'Kruvasan',         40.00, 4),
        (N'Börek',            35.00, 4),
        
        (N'Tost',             50.00, 5),
        (N'Club Sandviç',     85.00, 5);
END
GO


IF NOT EXISTS (SELECT 1 FROM Customers)
BEGIN
    INSERT INTO Customers (Customer_Name, Customer_Surname, Customer_Phone) VALUES
        (N'Ahmet',   N'Yılmaz',    N'0532 111 2233'),
        (N'Ayşe',    N'Kaya',      N'0533 222 3344'),
        (N'Mehmet',  N'Demir',     N'0534 333 4455'),
        (N'Fatma',   N'Çelik',     N'0535 444 5566'),
        (N'Ali',     N'Şahin',     N'0536 555 6677'),
        (N'Zeynep',  N'Arslan',    N'0537 666 7788'),
        (N'Mustafa', N'Aydın',     N'0538 777 8899'),
        (N'Emine',   N'Doğan',     N'0539 888 9900');
END
GO


IF NOT EXISTS (SELECT 1 FROM Orders)
BEGIN
    INSERT INTO Orders (Customer_Id, Product_Id, Order_Date, Order_Quantity) VALUES
        (1, 3,  DATEADD(day, -5,  GETDATE()), 2),
        (1, 10, DATEADD(day, -5,  GETDATE()), 1),
        (2, 7,  DATEADD(day, -4,  GETDATE()), 3),
        (2, 1,  DATEADD(day, -3,  GETDATE()), 1),
        (3, 4,  DATEADD(day, -3,  GETDATE()), 2),
        (4, 11, DATEADD(day, -2,  GETDATE()), 1),
        (4, 6,  DATEADD(day, -2,  GETDATE()), 2),
        (5, 2,  DATEADD(day, -1,  GETDATE()), 1),
        (5, 13, DATEADD(day, -1,  GETDATE()), 3),
        (6, 16, GETDATE(),                    1),
        (6, 3,  GETDATE(),                    2),
        (7, 8,  GETDATE(),                    1),
        (8, 5,  GETDATE(),                    4),
        (1, 6,  GETDATE(),                    1),
        (3, 12, GETDATE(),                    2);
END
GO


SELECT 'Kategoriler' AS Tablo, COUNT(*) AS Kayit FROM Categories
UNION ALL
SELECT 'Ürünler',   COUNT(*) FROM Products
UNION ALL
SELECT 'Müşteriler',COUNT(*) FROM Customers
UNION ALL
SELECT 'Siparişler',COUNT(*) FROM Orders;
GO
