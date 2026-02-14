-- Insert sample data for Subjects and Terms for Grade Management
-- Run this script after the main setup-database.sql

USE StudentInformationSystem;
GO

-- Insert Subjects (if they don't exist)
IF NOT EXISTS (SELECT * FROM Subjects WHERE SubjectCode = 'MATH101')
BEGIN
    INSERT INTO Subjects (SubjectName, SubjectCode, Description) VALUES
    ('Mathematics', 'MATH101', 'Basic and Advanced Mathematics'),
    ('English', 'ENG101', 'English Language and Literature'),
    ('Science', 'SCI101', 'General Science and Biology'),
    ('History', 'HIST101', 'World and National History'),
    ('Physical Education', 'PE101', 'Physical Training and Sports'),
    ('Chemistry', 'CHEM101', 'General and Organic Chemistry'),
    ('Physics', 'PHYS101', 'General Physics'),
    ('Biology', 'BIO101', 'Life Sciences and Biology'),
    ('Geography', 'GEO101', 'World Geography'),
    ('Khmer Literature', 'KHM101', 'Khmer Language and Literature'),
    ('Computer Science', 'CS101', 'Introduction to Programming'),
    ('Art', 'ART101', 'Visual Arts and Drawing');
    
    PRINT 'Sample subjects inserted successfully!';
END
ELSE
BEGIN
    PRINT 'Subjects already exist. Skipping insert.';
END
GO

-- Insert Terms (Academic Years and Terms)
IF NOT EXISTS (SELECT * FROM Terms WHERE TermName = 'Term 1 - 2025/2026')
BEGIN
    INSERT INTO Terms (TermName, StartDate, EndDate) VALUES
    -- Academic Year 2024/2025
    ('Term 1 - 2024/2025', '2024-08-01', '2024-11-30'),
    ('Term 2 - 2024/2025', '2024-12-01', '2025-03-31'),
    ('Final Exam - 2024/2025', '2025-04-01', '2025-06-30'),
    
    -- Academic Year 2025/2026
    ('Term 1 - 2025/2026', '2025-08-01', '2025-11-30'),
    ('Term 2 - 2025/2026', '2025-12-01', '2026-03-31'),
    ('Final Exam - 2025/2026', '2026-04-01', '2026-06-30'),
    
    -- Academic Year 2026/2027
    ('Term 1 - 2026/2027', '2026-08-01', '2026-11-30'),
    ('Term 2 - 2026/2027', '2026-12-01', '2027-03-31'),
    ('Final Exam - 2026/2027', '2027-04-01', '2027-06-30');
    
    PRINT 'Sample terms inserted successfully!';
END
ELSE
BEGIN
    PRINT 'Terms already exist. Skipping insert.';
END
GO

-- Insert some sample grades for demonstration
IF NOT EXISTS (SELECT * FROM AcademicRecords)
BEGIN
    -- Get IDs for the data we'll reference
    DECLARE @Student1ID INT = (SELECT StudentID FROM Students WHERE StudentCode = 'STU000001');
    DECLARE @Student2ID INT = (SELECT StudentID FROM Students WHERE StudentCode = 'STU000002');
    DECLARE @Student3ID INT = (SELECT StudentID FROM Students WHERE StudentCode = 'STU000003');
    
    DECLARE @MathID INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'MATH101');
    DECLARE @EngID INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'ENG101');
    DECLARE @SciID INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'SCI101');
    
    DECLARE @Term1ID INT = (SELECT TermID FROM Terms WHERE TermName = 'Term 1 - 2024/2025');
    DECLARE @Term2ID INT = (SELECT TermID FROM Terms WHERE TermName = 'Term 2 - 2024/2025');

    -- Only insert if we have all the required data
    IF @Student1ID IS NOT NULL AND @MathID IS NOT NULL AND @Term1ID IS NOT NULL
    BEGIN
        INSERT INTO AcademicRecords (StudentID, SubjectID, TermID, Grade, Comments) VALUES
        -- Student 1 (Sokchea) - Term 1
        (@Student1ID, @MathID, @Term1ID, 92.5, 'Excellent performance in mathematics'),
        (@Student1ID, @EngID, @Term1ID, 88.0, 'Good comprehension and writing skills'),
        (@Student1ID, @SciID, @Term1ID, 85.5, 'Shows strong interest in science'),
        
        -- Student 1 (Sokchea) - Term 2
        (@Student1ID, @MathID, @Term2ID, 94.0, 'Outstanding improvement'),
        (@Student1ID, @EngID, @Term2ID, 90.5, 'Excellent essay writing'),
        
        -- Student 2 (Dara) - Term 1
        (@Student2ID, @MathID, @Term1ID, 78.0, 'Good effort, needs more practice'),
        (@Student2ID, @EngID, @Term1ID, 95.5, 'Exceptional language skills'),
        (@Student2ID, @SciID, @Term1ID, 82.0, 'Good understanding of concepts'),
        
        -- Student 3 (Pisey) - Term 1
        (@Student3ID, @MathID, @Term1ID, 88.5, 'Strong analytical skills'),
        (@Student3ID, @EngID, @Term1ID, 80.0, 'Needs improvement in writing'),
        (@Student3ID, @SciID, @Term1ID, 91.5, 'Excellent lab work');
        
        PRINT 'Sample grade records inserted successfully!';
    END
    ELSE
    BEGIN
        PRINT 'Required data not found. Cannot insert sample grades.';
    END
END
ELSE
BEGIN
    PRINT 'Academic records already exist. Skipping insert.';
END
GO

PRINT 'Grade management seed data completed!';
