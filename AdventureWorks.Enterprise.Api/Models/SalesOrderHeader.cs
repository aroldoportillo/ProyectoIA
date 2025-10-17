using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("SalesOrderHeader", Schema = "Sales")]
    public class SalesOrderHeader
    {
        [Key]
        public int SalesOrderID { get; set; }

        public byte RevisionNumber { get; set; } = 0;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; }

        public DateTime? ShipDate { get; set; }

        public byte Status { get; set; } = 1;

        public bool OnlineOrderFlag { get; set; } = true;

        [StringLength(25)]
        public string? PurchaseOrderNumber { get; set; }

        [StringLength(15)]
        public string? AccountNumber { get; set; }

        public int CustomerID { get; set; }

        public int? SalesPersonID { get; set; }

        public int? TerritoryID { get; set; }

        public int BillToAddressID { get; set; }

        public int ShipToAddressID { get; set; }

        public int ShipMethodID { get; set; }

        public int? CreditCardID { get; set; }

        [StringLength(15)]
        public string? CreditCardApprovalCode { get; set; }

        public int? CurrencyRateID { get; set; }

        [Column(TypeName = "money")]
        public decimal SubTotal { get; set; } = 0.00m;

        [Column(TypeName = "money")]
        public decimal TaxAmt { get; set; } = 0.00m;

        [Column(TypeName = "money")]
        public decimal Freight { get; set; } = 0.00m;

        [StringLength(128)]
        public string? Comment { get; set; }

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("CustomerID")]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey("SalesPersonID")]
        public virtual SalesPerson? SalesPerson { get; set; }

        public virtual ICollection<SalesOrderDetail> SalesOrderDetails { get; set; } = new List<SalesOrderDetail>();
    }
}