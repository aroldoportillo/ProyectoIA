using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("Customer", Schema = "Sales")]
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        public int? PersonID { get; set; }

        public int? StoreID { get; set; }

        public int? TerritoryID { get; set; }

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();
    }
}