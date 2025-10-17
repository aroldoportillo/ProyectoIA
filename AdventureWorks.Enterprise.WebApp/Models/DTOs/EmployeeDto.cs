namespace AdventureWorks.Enterprise.WebApp.Models.DTOs
{
    public class EmployeeDto
    {
        public int BusinessEntityID { get; set; }
        public string NationalIDNumber { get; set; } = string.Empty;
        public string LoginID { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string MaritalStatus { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool SalariedFlag { get; set; }
        public short VacationHours { get; set; }
        public short SickLeaveHours { get; set; }
        public bool CurrentFlag { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public DateTime? DepartmentStartDate { get; set; }
    }

    public class CreateEmployeeDto
    {
        public string NationalIDNumber { get; set; } = string.Empty;
        public string LoginID { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string MaritalStatus { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public bool SalariedFlag { get; set; }
        public short VacationHours { get; set; }
        public short SickLeaveHours { get; set; }
        public bool CurrentFlag { get; set; } = true;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public int DepartmentID { get; set; }
        public byte ShiftID { get; set; } = 1;
    }

    public class UpdateEmployeeDto
    {
        public string? JobTitle { get; set; }
        public string? MaritalStatus { get; set; }
        public bool? SalariedFlag { get; set; }
        public short? VacationHours { get; set; }
        public short? SickLeaveHours { get; set; }
        public bool? CurrentFlag { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
    }

    public class DepartmentDto
    {
        public short DepartmentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class TopEmployeeDto
    {
        public int BusinessEntityID { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int DaysInDepartment { get; set; }
        public decimal YearsInDepartment => Math.Round((decimal)DaysInDepartment / 365.25m, 1);
    }
}