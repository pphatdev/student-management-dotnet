using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Data.Entities;

public class AcademicRecord
{
    [Key]
    public int RecordID { get; set; }

    [Required]
    public int StudentID { get; set; }

    [Required]
    public int SubjectID { get; set; }

    [Required]
    public int TermID { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? Grade { get; set; }

    [StringLength(255)]
    public string? Comments { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CreatedBy { get; set; }

    // Navigation properties
    [ForeignKey("StudentID")]
    public Student Student { get; set; } = null!;

    [ForeignKey("SubjectID")]
    public Subject Subject { get; set; } = null!;

    [ForeignKey("TermID")]
    public Term Term { get; set; } = null!;
}
