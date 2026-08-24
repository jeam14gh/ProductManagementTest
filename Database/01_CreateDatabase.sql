IF DB_ID(N'ProductManagementDb') IS NULL
BEGIN
    CREATE DATABASE ProductManagementDb;
END
GO

USE ProductManagementDb;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Price DECIMAL(14,2) NOT NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Products_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT CK_Products_Price_Positive CHECK (Price > 0)
    );
END
GO

CREATE OR ALTER PROCEDURE dbo.Product_GetPaged
    @PageNumber INT,
    @PageSize INT,
    @TotalItems INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;
    IF @PageSize > 100 SET @PageSize = 100;

    SELECT @TotalItems = COUNT(1)
    FROM dbo.Products;

    SELECT Id, Name, Description, Price, CreatedDate
    FROM dbo.Products
    ORDER BY Id DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.Product_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Description, Price, CreatedDate
    FROM dbo.Products
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.Product_Create
    @Name NVARCHAR(150),
    @Description NVARCHAR(500),
    @Price DECIMAL(14,2),
    @Id INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Products (Name, Description, Price)
    VALUES (@Name, @Description, @Price);

    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
END
GO

CREATE OR ALTER PROCEDURE dbo.Product_Update
    @Id INT,
    @Name NVARCHAR(150),
    @Description NVARCHAR(500),
    @Price DECIMAL(14,2),
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Products
    SET Name = @Name,
        Description = @Description,
        Price = @Price
    WHERE Id = @Id;

    SET @RowsAffected = @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.Product_Delete
    @Id INT,
    @RowsAffected INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Products
    WHERE Id = @Id;

    SET @RowsAffected = @@ROWCOUNT;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Name, Description, Price)
    VALUES
        (N'Laptop', N'Business laptop', 3500.00),
        (N'Keyboard', N'Mechanical keyboard', 250.00);
END
GO
