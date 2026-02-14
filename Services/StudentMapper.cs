namespace StudentManagementSystem.Services;

public static class StudentMapper
{
    public static Models.Student ToViewModel(Data.Entities.Student entity)
    {
        return new Models.Student
        {
            Id = entity.StudentID,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            DateOfBirth = entity.DateOfBirth,
            Gender = entity.Gender,
            Email = entity.Email ?? string.Empty,
            PhoneNumber = entity.Phone,
            Address = entity.Address,
            Grade = "Grade 10", // You may need to add a Grade field to the database or derive it
            Section = "A", // You may need to add a Section field to the database
            GuardianName = entity.ParentGuardianName,
            GuardianEmail = entity.ParentGuardianEmail,
            GuardianPhone = entity.ParentGuardianPhone,
            Status = entity.IsActive ? "Active" : "Inactive",
            EnrollmentDate = entity.AdmissionDate
        };
    }

    public static Data.Entities.Student ToEntity(Models.Student viewModel, int? existingId = null)
    {
        var currentTime = TimeZoneHelper.GetPhnomPenhTime();
        return new Data.Entities.Student
        {
            StudentID = existingId ?? viewModel.Id,
            StudentCode = viewModel.Id > 0 ? $"STU{viewModel.Id:D6}" : $"STU{currentTime:yyMMddHHmmss}",
            FirstName = viewModel.FirstName ?? string.Empty,
            LastName = viewModel.LastName ?? string.Empty,
            DateOfBirth = viewModel.DateOfBirth,
            Gender = viewModel.Gender,
            Email = viewModel.Email,
            Phone = viewModel.PhoneNumber,
            Address = viewModel.Address,
            ParentGuardianName = viewModel.GuardianName,
            ParentGuardianEmail = viewModel.GuardianEmail,
            ParentGuardianPhone = viewModel.GuardianPhone,
            IsActive = viewModel.Status == "Active",
            AdmissionDate = viewModel.EnrollmentDate,
            CreatedAt = currentTime,
            UpdatedAt = currentTime
        };
    }

    public static void UpdateEntity(Data.Entities.Student entity, Models.Student viewModel)
    {
        entity.FirstName = viewModel.FirstName ?? entity.FirstName;
        entity.LastName = viewModel.LastName ?? entity.LastName;
        entity.DateOfBirth = viewModel.DateOfBirth;
        entity.Gender = viewModel.Gender;
        entity.Email = viewModel.Email;
        entity.Phone = viewModel.PhoneNumber;
        entity.Address = viewModel.Address;
        entity.ParentGuardianName = viewModel.GuardianName;
        entity.ParentGuardianEmail = viewModel.GuardianEmail;
        entity.ParentGuardianPhone = viewModel.GuardianPhone;
        entity.IsActive = viewModel.Status == "Active";
        entity.UpdatedAt = TimeZoneHelper.GetPhnomPenhTime();
    }
}
