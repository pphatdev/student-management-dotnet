using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Data.Entities;

public class Subject
{
    [Key]
    public int SubjectID { get; set; }

    [Required]
    [StringLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string SubjectCode { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public ICollection<AcademicRecord> AcademicRecords { get; set; } = new List<AcademicRecord>();
}
