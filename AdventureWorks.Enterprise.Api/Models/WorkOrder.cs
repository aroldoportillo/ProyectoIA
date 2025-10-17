using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Models
{
    [Table("WorkOrder", Schema = "Production")]
    public class WorkOrder
    {
        [Key]
        public int WorkOrderID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int OrderQty { get; set; }

        public short ScrappedQty { get; set; } = 0;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public Guid RowGuid { get; set; } = Guid.NewGuid();

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; } = null!;
    }
}