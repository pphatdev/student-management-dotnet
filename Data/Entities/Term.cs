using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Data.Entities;

public class Term
{
    [Key]
    public int TermID { get; set; }

    [Required]
    [StringLength(50)]
    public string TermName { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public ICollection<AcademicRecord> AcademicRecords { get; set; } = new List<AcademicRecord>();
}
