using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data.Entities;

namespace StudentManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<AcademicRecord> AcademicRecords { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Term> Terms { get; set; }
    public DbSet<StudentDocument> StudentDocuments { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names to match the database schema
        modelBuilder.Entity<Role>().ToTable("Roles");
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Permission>().ToTable("Permissions");
        modelBuilder.Entity<RolePermission>().ToTable("RolePermissions");
        modelBuilder.Entity<Student>().ToTable("Students");
        modelBuilder.Entity<AcademicRecord>().ToTable("AcademicRecords");
        modelBuilder.Entity<Subject>().ToTable("Subjects");
        modelBuilder.Entity<Term>().ToTable("Terms");
        modelBuilder.Entity<StudentDocument>().ToTable("StudentDocuments");
        modelBuilder.Entity<AuditLog>().ToTable("AuditLogs");

        // Configure relationships
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleID);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleID);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionID);

        modelBuilder.Entity<AcademicRecord>()
            .HasOne(ar => ar.Student)
            .WithMany(s => s.AcademicRecords)
            .HasForeignKey(ar => ar.StudentID);

        modelBuilder.Entity<AcademicRecord>()
            .HasOne(ar => ar.Subject)
            .WithMany(sub => sub.AcademicRecords)
            .HasForeignKey(ar => ar.SubjectID);

        modelBuilder.Entity<AcademicRecord>()
            .HasOne(ar => ar.Term)
            .WithMany(t => t.AcademicRecords)
            .HasForeignKey(ar => ar.TermID);

        modelBuilder.Entity<StudentDocument>()
            .HasOne(sd => sd.Student)
            .WithMany(s => s.Documents)
            .HasForeignKey(sd => sd.StudentID);

        // Configure decimal precision
        modelBuilder.Entity<AcademicRecord>()
            .Property(ar => ar.Grade)
            .HasPrecision(5, 2);
    }
}
