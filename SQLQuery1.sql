IF OBJECT_ID('dbo.Donations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Donations
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Description NVARCHAR(1000) NOT NULL,
        Condition NVARCHAR(100) NOT NULL,
        Location NVARCHAR(200) NOT NULL
    );
END