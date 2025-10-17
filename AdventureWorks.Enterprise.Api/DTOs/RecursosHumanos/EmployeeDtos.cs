using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.DTOs.RecursosHumanos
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
        public string? CurrentDepartment { get; set; }
        public short? CurrentDepartmentId { get; set; }
    }

    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "El número de identificación nacional es requerido")]
        [StringLength(15, ErrorMessage = "El número de identificación nacional no puede exceder 15 caracteres")]
        public string NationalIDNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ID de login es requerido")]
        [StringLength(256, ErrorMessage = "El ID de login no puede exceder 256 caracteres")]
        public string LoginID { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título del trabajo es requerido")]
        [StringLength(50, ErrorMessage = "El título del trabajo no puede exceder 50 caracteres")]
        public string JobTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "El estado civil es requerido")]
        [RegularExpression("^[SM]$", ErrorMessage = "El estado civil debe ser S (Soltero) o M (Casado)")]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es requerido")]
        [RegularExpression("^[MF]$", ErrorMessage = "El género debe ser M (Masculino) o F (Femenino)")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de contratación es requerida")]
        public DateTime HireDate { get; set; }

        public bool SalariedFlag { get; set; } = true;

        [Range(0, 240, ErrorMessage = "Las horas de vacaciones deben estar entre 0 y 240")]
        public short VacationHours { get; set; } = 0;

        [Range(0, 120, ErrorMessage = "Las horas de enfermedad deben estar entre 0 y 120")]
        public short SickLeaveHours { get; set; } = 0;

        public bool CurrentFlag { get; set; } = true;

        [Required(ErrorMessage = "El departamento es requerido")]
        public short DepartmentId { get; set; }

        public byte ShiftId { get; set; } = 1;
    }

    public class UpdateEmployeeDto
    {
        [StringLength(256, ErrorMessage = "El ID de login no puede exceder 256 caracteres")]
        public string? LoginID { get; set; }

        [StringLength(50, ErrorMessage = "El título del trabajo no puede exceder 50 caracteres")]
        public string? JobTitle { get; set; }

        [RegularExpression("^[SM]$", ErrorMessage = "El estado civil debe ser S (Soltero) o M (Casado)")]
        public string? MaritalStatus { get; set; }

        [Range(0, 240, ErrorMessage = "Las horas de vacaciones deben estar entre 0 y 240")]
        public short? VacationHours { get; set; }

        [Range(0, 120, ErrorMessage = "Las horas de enfermedad deben estar entre 0 y 120")]
        public short? SickLeaveHours { get; set; }

        public bool? CurrentFlag { get; set; }

        public short? DepartmentId { get; set; }

        public byte? ShiftId { get; set; }
    }

    public class DepartmentDto
    {
        public short DepartmentID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public class EmployeeReportDto
    {
        public int BusinessEntityID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public int DaysInDepartment { get; set; }
        public decimal YearsInDepartment => Math.Round((decimal)DaysInDepartment / 365.25m, 1);
    }
}