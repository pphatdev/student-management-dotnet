namespace StudentManagementSystem.Models;

public class DashboardViewModel
{
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public decimal AverageGPA { get; set; }
    public int NewEnrollments { get; set; }
    public double StudentGrowthPercentage { get; set; }
    public double GPAChangePercentage { get; set; }
    public double EnrollmentGrowthPercentage { get; set; }
    public List<RecentActivity> RecentActivities { get; set; } = new();
}

public class RecentActivity
{
    public string Type { get; set; } = string.Empty; // enrollment, grade, attendance, alert
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TimeAgo { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
