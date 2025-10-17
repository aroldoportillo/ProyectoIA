using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("Employee", Schema = "HumanResources")]
    public class Employee
    {
        [Key]
        public int BusinessEntityID { get; set; }

        [Required]
        [StringLength(15)]
        public string NationalIDNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string LoginID { get; set; } = string.Empty;

        public byte[]? OrganizationNode { get; set; }

        public short? OrganizationLevel { get; set; }

        [Required]
        [StringLength(50)]
        public string JobTitle { get; set; } = string.Empty;

        [Required]
        public DateTime BirthDate { get; set; }

        [Required]
        [StringLength(1)]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(1)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime HireDate { get; set; }

        public bool SalariedFlag { get; set; } = true;

        public short VacationHours { get; set; } = 0;

        public short SickLeaveHours { get; set; } = 0;

        public bool CurrentFlag { get; set; } = true;

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; } = new List<EmployeeDepartmentHistory>();
    }
}