USE MISCoreDB;
GO

-- Check if column already exists before adding
IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'JobRequest' 
    AND COLUMN_NAME = 'PhotoProof'
)
BEGIN
    ALTER TABLE JobRequest
    ADD PhotoProof NVARCHAR(MAX) NULL;
    
    PRINT 'PhotoProof column added to JobRequest table successfully!';
END
ELSE
BEGIN
    PRINT 'PhotoProof column already exists in JobRequest table.';
END

GO

-- Optional: Add index for better query performance if needed
-- CREATE INDEX IX_JobRequest_PhotoProof ON JobRequest(PhotoProof);

PRINT 'Migration query-0007 completed successfully!';
