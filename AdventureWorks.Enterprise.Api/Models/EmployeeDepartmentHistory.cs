using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("EmployeeDepartmentHistory", Schema = "HumanResources")]
    public class EmployeeDepartmentHistory
    {
        [Key, Column(Order = 0)]
        public int BusinessEntityID { get; set; }

        [Key, Column(Order = 1)]
        public DateTime StartDate { get; set; }

        [Key, Column(Order = 2)]
        public short DepartmentID { get; set; }

        [Key, Column(Order = 3)]
        public byte ShiftID { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("BusinessEntityID")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("DepartmentID")]
        public virtual Department Department { get; set; } = null!;
    }
}