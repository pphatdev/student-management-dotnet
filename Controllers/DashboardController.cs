using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ILogger<DashboardController> _logger;
    private readonly ApplicationDbContext _context;

    public DashboardController(ILogger<DashboardController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel();

        // Get total active students only
        viewModel.TotalStudents = await _context.Students.CountAsync(s => s.IsActive);
        viewModel.ActiveStudents = viewModel.TotalStudents; // Same as total now

        // Calculate new enrollments (last 30 days) - only active students
        var currentTime = TimeZoneHelper.GetPhnomPenhTime();
        var thirtyDaysAgo = currentTime.AddDays(-30);
        viewModel.NewEnrollments = await _context.Students
            .CountAsync(s => s.IsActive && s.AdmissionDate >= thirtyDaysAgo);

        // Calculate average GPA (current term) - only for active students
        var currentTermGrades = await _context.AcademicRecords
            .Where(ar => ar.Grade.HasValue && ar.Student.IsActive)
            .ToListAsync();

        if (currentTermGrades.Any())
        {
            viewModel.AverageGPA = Math.Round(currentTermGrades.Average(ar => ar.Grade!.Value), 1);
        }

        // Calculate growth percentages (compare with previous 30 days) - only active students
        var sixtyDaysAgo = currentTime.AddDays(-60);
        var previousPeriodStudents = await _context.Students
            .CountAsync(s => s.IsActive && s.AdmissionDate >= sixtyDaysAgo && s.AdmissionDate < thirtyDaysAgo);

        if (previousPeriodStudents > 0)
        {
            viewModel.StudentGrowthPercentage = Math.Round(
                ((double)viewModel.TotalStudents / (viewModel.TotalStudents - viewModel.NewEnrollments) - 1) * 100, 1);
            viewModel.EnrollmentGrowthPercentage = Math.Round(
                ((double)viewModel.NewEnrollments / previousPeriodStudents - 1) * 100, 1);
        }

        // Get recent activities - only active students
        var recentStudents = await _context.Students
            .Where(s => s.IsActive && s.AdmissionDate >= thirtyDaysAgo)
            .OrderByDescending(s => s.AdmissionDate)
            .Take(3)
            .ToListAsync();

        foreach (var student in recentStudents)
        {
            viewModel.RecentActivities.Add(new RecentActivity
            {
                Type = "enrollment",
                Title = "New Student Enrolled",
                Description = $"{student.FirstName} {student.LastName} (Code: {student.StudentCode}) registered.",
                TimeAgo = GetTimeAgo(student.AdmissionDate),
                Timestamp = student.AdmissionDate
            });
        }

        // Sort activities by timestamp
        viewModel.RecentActivities = viewModel.RecentActivities
            .OrderByDescending(a => a.Timestamp)
            .Take(4)
            .ToList();

        return View(viewModel);
    }

    private string GetTimeAgo(DateTime dateTime)
    {
        var timeSpan = TimeZoneHelper.GetPhnomPenhTime() - dateTime;

        if (timeSpan.TotalMinutes < 1) return "Just now";
        if (timeSpan.TotalMinutes < 60) return $"{(int)timeSpan.TotalMinutes} minutes ago";
        if (timeSpan.TotalHours < 24) return $"{(int)timeSpan.TotalHours} hours ago";
        if (timeSpan.TotalDays < 7) return $"{(int)timeSpan.TotalDays} days ago";
        return dateTime.ToString("MMM dd, yyyy");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
