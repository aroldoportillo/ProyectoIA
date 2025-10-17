using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.DTOs.Ventas
{
    public class SalesOrderDto
    {
        public int SalesOrderID { get; set; }
        public string SalesOrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte Status { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public int CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public int? SalesPersonID { get; set; }
        public string? SalesPersonName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public decimal TotalDue { get; set; }
        public string? Comment { get; set; }
        public List<SalesOrderDetailDto> Details { get; set; } = new List<SalesOrderDetailDto>();
    }

    public class CreateSalesOrderDto
    {
        [Required(ErrorMessage = "La fecha de entrega es requerida")]
        public DateTime DueDate { get; set; }

        public DateTime? ShipDate { get; set; }

        [Range(1, 8, ErrorMessage = "El estado debe estar entre 1 y 8")]
        public byte Status { get; set; } = 1;

        [StringLength(25, ErrorMessage = "El número de orden de compra no puede exceder 25 caracteres")]
        public string? PurchaseOrderNumber { get; set; }

        [Required(ErrorMessage = "El cliente es requerido")]
        public int CustomerID { get; set; }

        public int? SalesPersonID { get; set; }

        public int BillToAddressID { get; set; } = 1;

        public int ShipToAddressID { get; set; } = 1;

        public int ShipMethodID { get; set; } = 1;

        [Range(0, double.MaxValue, ErrorMessage = "El impuesto debe ser mayor o igual a 0")]
        public decimal TaxAmt { get; set; } = 0.00m;

        [Range(0, double.MaxValue, ErrorMessage = "El flete debe ser mayor o igual a 0")]
        public decimal Freight { get; set; } = 0.00m;

        [StringLength(128, ErrorMessage = "El comentario no puede exceder 128 caracteres")]
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Los detalles de la orden son requeridos")]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un detalle")]
        public List<CreateSalesOrderDetailDto> Details { get; set; } = new List<CreateSalesOrderDetailDto>();
    }

    public class UpdateSalesOrderDto
    {
        public DateTime? DueDate { get; set; }

        public DateTime? ShipDate { get; set; }

        [Range(1, 8, ErrorMessage = "El estado debe estar entre 1 y 8")]
        public byte? Status { get; set; }

        [StringLength(25, ErrorMessage = "El número de orden de compra no puede exceder 25 caracteres")]
        public string? PurchaseOrderNumber { get; set; }

        public int? SalesPersonID { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El impuesto debe ser mayor o igual a 0")]
        public decimal? TaxAmt { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El flete debe ser mayor o igual a 0")]
        public decimal? Freight { get; set; }

        [StringLength(128, ErrorMessage = "El comentario no puede exceder 128 caracteres")]
        public string? Comment { get; set; }

        public List<UpdateSalesOrderDetailDto>? Details { get; set; }
    }

    public class SalesOrderDetailDto
    {
        public int SalesOrderDetailID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public short OrderQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitPriceDiscount { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class CreateSalesOrderDetailDto
    {
        [Required(ErrorMessage = "El producto es requerido")]
        public int ProductID { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public short OrderQty { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor o igual a 0")]
        public decimal UnitPrice { get; set; }

        [Range(0, 1, ErrorMessage = "El descuento debe estar entre 0 y 1")]
        public decimal UnitPriceDiscount { get; set; } = 0.0m;

        public int SpecialOfferID { get; set; } = 1;
    }

    public class UpdateSalesOrderDetailDto
    {
        public int? SalesOrderDetailID { get; set; }

        public int? ProductID { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public short? OrderQty { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor o igual a 0")]
        public decimal? UnitPrice { get; set; }

        [Range(0, 1, ErrorMessage = "El descuento debe estar entre 0 y 1")]
        public decimal? UnitPriceDiscount { get; set; }
    }

    public class CustomerDto
    {
        public int CustomerID { get; set; }
        public int? PersonID { get; set; }
        public int? StoreID { get; set; }
        public string CustomerNumber { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }

    public class SalesPersonDto
    {
        public int BusinessEntityID { get; set; }
        public decimal? SalesQuota { get; set; }
        public decimal? Bonus { get; set; }
        public decimal? CommissionPct { get; set; }
        public decimal? SalesYTD { get; set; }
        public decimal? SalesLastYear { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
    }

    public class TopProductReportDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}