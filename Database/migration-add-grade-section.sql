-- Add Grade and Section columns to Students table
-- Run this script to update the existing database schema

USE StudentInformationSystem;
GO

-- Check if Grade column exists, if not add it
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID('Students') 
    AND name = 'Grade'
)
BEGIN
    ALTER TABLE Students
    ADD Grade NVARCHAR(20) NULL;
    
    PRINT 'Grade column added to Students table';
END
ELSE
BEGIN
    PRINT 'Grade column already exists in Students table';
END
GO

-- Check if Section column exists, if not add it
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID('Students') 
    AND name = 'Section'
)
BEGIN
    ALTER TABLE Students
    ADD Section NVARCHAR(10) NULL;
    
    PRINT 'Section column added to Students table';
END
ELSE
BEGIN
    PRINT 'Section column already exists in Students table';
END
GO

-- Update existing students with sample grade and section data
UPDATE Students 
SET 
    Grade = CASE 
        WHEN StudentCode = 'STU000001' THEN 'Grade 10'
        WHEN StudentCode = 'STU000002' THEN 'Grade 9'
        WHEN StudentCode = 'STU000003' THEN 'Grade 10'
        ELSE 'Grade 10'
    END,
    Section = CASE 
        WHEN StudentCode = 'STU000001' THEN 'A'
        WHEN StudentCode = 'STU000002' THEN 'B'
        WHEN StudentCode = 'STU000003' THEN 'A'
        ELSE 'A'
    END
WHERE Grade IS NULL OR Section IS NULL;

PRINT 'Migration completed successfully!';
GO
