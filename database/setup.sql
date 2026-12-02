-- Execute in SQL Server Management Studio before running the application.
IF DB_ID(N'TodoAttachmentTask') IS NULL CREATE DATABASE TodoAttachmentTask;
GO
USE TodoAttachmentTask;
GO
IF OBJECT_ID(N'dbo.TodoItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TodoItems (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TodoItems PRIMARY KEY,
        Name nvarchar(120) NOT NULL,
        Description nvarchar(1000) NOT NULL,
        Deadline datetime2 NOT NULL,
        OriginalFileName nvarchar(255) NULL,
        StoredFileName nvarchar(100) NULL,
        CreatedAtUtc datetime2 NOT NULL,
        CONSTRAINT CK_TodoItems_AttachmentPair CHECK
            ((OriginalFileName IS NULL AND StoredFileName IS NULL) OR
             (OriginalFileName IS NOT NULL AND StoredFileName IS NOT NULL))
    );
    CREATE INDEX IX_TodoItems_Deadline ON dbo.TodoItems(Deadline);
END;
GO
SELECT Id, Name, Description, Deadline, OriginalFileName FROM dbo.TodoItems ORDER BY Deadline;
