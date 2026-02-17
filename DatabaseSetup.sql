-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'PharmacyDB')
BEGIN
    CREATE DATABASE PharmacyDB;
END
GO

USE PharmacyDB;
GO

-- Create Medicines Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Medicines]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Medicines](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [MedicineName] [nvarchar](100) NOT NULL,
        [Category] [nvarchar](50) NOT NULL,
        [Price] [decimal](18, 2) NOT NULL,
        [Quantity] [int] NOT NULL,
        [ImagePath] [nvarchar](255) NULL,
        CONSTRAINT [PK_Medicines] PRIMARY KEY CLUSTERED 
        (
            [ID] ASC
        )
    )
END
GO
