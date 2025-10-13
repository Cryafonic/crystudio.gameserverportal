CREATE TABLE [dbo].[Containers] (
    [Id]              INT               IDENTITY(1,1) PRIMARY KEY,
    [Image]           NVARCHAR(255)     NOT NULL,
    [Tag]             NVARCHAR(100)     NOT NULL,
    [Name]            NVARCHAR(255)     NOT NULL
);
