using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Data.Entities;

public class AuditLog
{
    [Key]
    public int LogID { get; set; }

    public int? UserID { get; set; }

    [Required]
    [StringLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string TableName { get; set; } = string.Empty;

    public int? RecordID { get; set; }

    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    public DateTime ActionDate { get; set; } = DateTime.Now;
}
