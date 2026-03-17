USE MISCoreDB;
GO

ALTER TABLE Person
ALTER COLUMN PhotoFile NVARCHAR(MAX) NULL;
GO

PRINT 'PhotoFile column updated to NVARCHAR(MAX) successfully';
GO
