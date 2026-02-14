using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? Gender { get; set; }

        public string? GuardianName { get; set; }

        [EmailAddress]
        public string? GuardianEmail { get; set; }

        [Phone]
        public string? GuardianPhone { get; set; }

        public string? SpecialNeeds { get; set; }

        public string? BloodType { get; set; }

        public string? MedicalConditions { get; set; }

        public string? Grade { get; set; }

        public string? Section { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Active"; // Active, Inactive, Graduated

        public string ProfileImageUrl { get; set; } = string.Empty;
    }
}
