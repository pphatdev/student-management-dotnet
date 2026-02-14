using Microsoft.Data.SqlClient;

public class MigrationRunner
{
    public static void Main(string[] args)
    {
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=StudentInformationSystem;Trusted_Connection=True;TrustServerCertificate=True;";

        try
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Console.WriteLine("Connected successfully to database!");

                // Check if Grade column exists
                var checkGradeCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Students' AND COLUMN_NAME = 'Grade'",
                    connection);
                bool gradeExists = (int)checkGradeCmd.ExecuteScalar() > 0;

                // Check if Section column exists
                var checkSectionCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Students' AND COLUMN_NAME = 'Section'",
                    connection);
                bool sectionExists = (int)checkSectionCmd.ExecuteScalar() > 0;

                // Add Grade column if it doesn't exist
                if (!gradeExists)
                {
                    var addGradeCmd = new SqlCommand("ALTER TABLE Students ADD Grade NVARCHAR(20) NULL", connection);
                    addGradeCmd.ExecuteNonQuery();
                    Console.WriteLine("✓ Grade column added successfully!");
                }
                else
                {
                    Console.WriteLine("Grade column already exists.");
                }

                // Add Section column if it doesn't exist
                if (!sectionExists)
                {
                    var addSectionCmd = new SqlCommand("ALTER TABLE Students ADD Section NVARCHAR(10) NULL", connection);
                    addSectionCmd.ExecuteNonQuery();
                    Console.WriteLine("✓ Section column added successfully!");
                }
                else
                {
                    Console.WriteLine("Section column already exists.");
                }

                // Update existing students with sample data (if columns were just added)
                if (!gradeExists || !sectionExists)
                {
                    var updateCmd = new SqlCommand(@"
                        UPDATE Students 
                        SET Grade = CASE 
                            WHEN StudentID % 3 = 0 THEN 'Grade 10'
                            WHEN StudentID % 3 = 1 THEN 'Grade 11'
                            ELSE 'Grade 12'
                        END,
                        Section = CASE 
                            WHEN StudentID % 4 = 0 THEN 'A'
                            WHEN StudentID % 4 = 1 THEN 'B'
                            WHEN StudentID % 4 = 2 THEN 'C'
                            ELSE 'D'
                        END
                        WHERE Grade IS NULL OR Section IS NULL", connection);
                    int rowsUpdated = updateCmd.ExecuteNonQuery();
                    Console.WriteLine($"✓ Updated {rowsUpdated} student records with Grade and Section values.");
                }

                Console.WriteLine("\n✓ Migration completed successfully!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
