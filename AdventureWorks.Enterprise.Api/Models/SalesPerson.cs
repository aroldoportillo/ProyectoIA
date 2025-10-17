using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("SalesPerson", Schema = "Sales")]
    public class SalesPerson
    {
        [Key]
        public int BusinessEntityID { get; set; }

        public int? TerritoryID { get; set; }

        [Column(TypeName = "money")]
        public decimal? SalesQuota { get; set; }

        [Column(TypeName = "money")]
        public decimal Bonus { get; set; } = 0.00m;

        [Column(TypeName = "smallmoney")]
        public decimal CommissionPct { get; set; } = 0.00m;

        [Column(TypeName = "money")]
        public decimal SalesYTD { get; set; } = 0.00m;

        [Column(TypeName = "money")]
        public decimal SalesLastYear { get; set; } = 0.00m;

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("BusinessEntityID")]
        public virtual Employee Employee { get; set; } = null!;

        public virtual ICollection<SalesOrderHeader> SalesOrderHeaders { get; set; } = new List<SalesOrderHeader>();
    }
}