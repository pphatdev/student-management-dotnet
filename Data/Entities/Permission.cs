using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Data.Entities;

public class Permission
{
    [Key]
    public int PermissionID { get; set; }

    [Required]
    [StringLength(100)]
    public string PermissionName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
