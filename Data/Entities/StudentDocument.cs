using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Data.Entities;

public class StudentDocument
{
    [Key]
    public int DocumentID { get; set; }

    [Required]
    public int StudentID { get; set; }

    [Required]
    [StringLength(50)]
    public string DocumentType { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string DocumentPath { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.Now;
    public int? UploadedBy { get; set; }

    // Navigation properties
    [ForeignKey("StudentID")]
    public Student Student { get; set; } = null!;
}
