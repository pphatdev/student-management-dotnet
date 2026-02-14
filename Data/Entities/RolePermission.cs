using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Data.Entities;

public class RolePermission
{
    [Key]
    public int RolePermissionID { get; set; }

    [Required]
    public int RoleID { get; set; }

    [Required]
    public int PermissionID { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    [ForeignKey("RoleID")]
    public Role Role { get; set; } = null!;

    [ForeignKey("PermissionID")]
    public Permission Permission { get; set; } = null!;
}
