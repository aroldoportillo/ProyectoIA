using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("ProductInventory", Schema = "Production")]
    public class ProductInventory
    {
        [Key, Column(Order = 0)]
        public int ProductID { get; set; }

        [Key, Column(Order = 1)]
        public short LocationID { get; set; }

        [Required]
        [StringLength(10)]
        public string Shelf { get; set; } = string.Empty;

        public byte Bin { get; set; }

        public short Quantity { get; set; } = 0;

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; } = null!;
    }
}