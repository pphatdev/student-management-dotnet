using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Data.Entities;

public class Student
{
    [Key]
    public int StudentID { get; set; }

    [Required]
    [StringLength(20)]
    public string StudentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [StringLength(10)]
    public string? Gender { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    [StringLength(50)]
    public string? State { get; set; }

    [StringLength(50)]
    public string? Country { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [Required]
    public DateTime AdmissionDate { get; set; }

    [StringLength(20)]
    public string? Grade { get; set; }

    [StringLength(10)]
    public string? Section { get; set; }

    [StringLength(100)]
    public string? ParentGuardianName { get; set; }

    [StringLength(20)]
    public string? ParentGuardianPhone { get; set; }

    [StringLength(100)]
    public string? ParentGuardianEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }

    // Navigation properties
    public ICollection<AcademicRecord> AcademicRecords { get; set; } = new List<AcademicRecord>();
    public ICollection<StudentDocument> Documents { get; set; } = new List<StudentDocument>();
}
