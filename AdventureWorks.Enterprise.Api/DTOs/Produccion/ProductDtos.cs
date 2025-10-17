using System.ComponentModel.DataAnnotations;

namespace AdventureWorks.Enterprise.Api.DTOs.Produccion
{
    public class ProductDto
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public bool MakeFlag { get; set; }
        public bool FinishedGoodsFlag { get; set; }
        public string? Color { get; set; }
        public short SafetyStockLevel { get; set; }
        public short ReorderPoint { get; set; }
        public decimal StandardCost { get; set; }
        public decimal ListPrice { get; set; }
        public string? Size { get; set; }
        public decimal? Weight { get; set; }
        public int DaysToManufacture { get; set; }
        public string? ProductLine { get; set; }
        public string? Class { get; set; }
        public string? Style { get; set; }
        public int? ProductSubcategoryID { get; set; }
        public string? SubcategoryName { get; set; }
        public DateTime SellStartDate { get; set; }
        public DateTime? SellEndDate { get; set; }
        public List<ProductInventoryDto> Inventories { get; set; } = new List<ProductInventoryDto>();
    }

    public class CreateProductDto
    {
        [Required(ErrorMessage = "El nombre del producto es requerido")]
        [StringLength(50, ErrorMessage = "El nombre del producto no puede exceder 50 caracteres")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número del producto es requerido")]
        [StringLength(25, ErrorMessage = "El número del producto no puede exceder 25 caracteres")]
        public string ProductNumber { get; set; } = string.Empty;

        public bool MakeFlag { get; set; } = true;

        public bool FinishedGoodsFlag { get; set; } = true;

        [StringLength(15, ErrorMessage = "El color no puede exceder 15 caracteres")]
        public string? Color { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "El nivel de stock de seguridad debe ser mayor a 0")]
        public short SafetyStockLevel { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "El punto de reorden debe ser mayor a 0")]
        public short ReorderPoint { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El costo estándar debe ser mayor o igual a 0")]
        public decimal StandardCost { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio de lista debe ser mayor o igual a 0")]
        public decimal ListPrice { get; set; }

        [StringLength(5, ErrorMessage = "El tamaño no puede exceder 5 caracteres")]
        public string? Size { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El peso debe ser mayor o igual a 0")]
        public decimal? Weight { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Los días de manufactura deben ser mayor o igual a 0")]
        public int DaysToManufacture { get; set; }

        [StringLength(2, ErrorMessage = "La línea de producto no puede exceder 2 caracteres")]
        public string? ProductLine { get; set; }

        [StringLength(2, ErrorMessage = "La clase no puede exceder 2 caracteres")]
        public string? Class { get; set; }

        [StringLength(2, ErrorMessage = "El estilo no puede exceder 2 caracteres")]
        public string? Style { get; set; }

        public int? ProductSubcategoryID { get; set; }

        [Required(ErrorMessage = "La fecha de inicio de venta es requerida")]
        public DateTime SellStartDate { get; set; }

        public DateTime? SellEndDate { get; set; }
    }

    public class UpdateProductDto
    {
        [StringLength(50, ErrorMessage = "El nombre del producto no puede exceder 50 caracteres")]
        public string? Name { get; set; }

        [StringLength(15, ErrorMessage = "El color no puede exceder 15 caracteres")]
        public string? Color { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "El nivel de stock de seguridad debe ser mayor a 0")]
        public short? SafetyStockLevel { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "El punto de reorden debe ser mayor a 0")]
        public short? ReorderPoint { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El costo estándar debe ser mayor o igual a 0")]
        public decimal? StandardCost { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio de lista debe ser mayor o igual a 0")]
        public decimal? ListPrice { get; set; }

        [StringLength(5, ErrorMessage = "El tamaño no puede exceder 5 caracteres")]
        public string? Size { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El peso debe ser mayor o igual a 0")]
        public decimal? Weight { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Los días de manufactura deben ser mayor o igual a 0")]
        public int? DaysToManufacture { get; set; }

        public int? ProductSubcategoryID { get; set; }

        public DateTime? SellEndDate { get; set; }
    }

    public class ProductInventoryDto
    {
        public int ProductID { get; set; }
        public short LocationID { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
        public string LocationName { get; set; } = string.Empty;
    }

    public class CreateProductInventoryDto
    {
        [Required(ErrorMessage = "El producto es requerido")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "La ubicación es requerida")]
        public short LocationID { get; set; }

        [Required(ErrorMessage = "El estante es requerido")]
        [StringLength(10, ErrorMessage = "El estante no puede exceder 10 caracteres")]
        public string Shelf { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "El bin debe estar entre 0 y 100")]
        public byte Bin { get; set; }

        [Range(0, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 0")]
        public short Quantity { get; set; }
    }

    public class UpdateProductInventoryDto
    {
        [StringLength(10, ErrorMessage = "El estante no puede exceder 10 caracteres")]
        public string? Shelf { get; set; }

        [Range(0, 100, ErrorMessage = "El bin debe estar entre 0 y 100")]
        public byte? Bin { get; set; }

        [Range(0, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 0")]
        public short? Quantity { get; set; }
    }

    public class WorkOrderDto
    {
        public int WorkOrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int OrderQty { get; set; }
        public int StockedQty { get; set; }
        public short ScrappedQty { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class CreateWorkOrderDto
    {
        [Required(ErrorMessage = "El producto es requerido")]
        public int ProductID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad ordenada debe ser mayor a 0")]
        public int OrderQty { get; set; }

        [Range(0, short.MaxValue, ErrorMessage = "La cantidad desechada debe ser mayor o igual a 0")]
        public short ScrappedQty { get; set; } = 0;

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "La fecha de vencimiento es requerida")]
        public DateTime DueDate { get; set; }
    }

    public class UpdateWorkOrderDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad ordenada debe ser mayor a 0")]
        public int? OrderQty { get; set; }

        [Range(0, short.MaxValue, ErrorMessage = "La cantidad desechada debe ser mayor o igual a 0")]
        public short? ScrappedQty { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? DueDate { get; set; }
    }

    public class ProductSubcategoryDto
    {
        public int ProductSubcategoryID { get; set; }
        public int ProductCategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class LowInventoryReportDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public short ReorderPoint { get; set; }
        public short SafetyStockLevel { get; set; }
    }
}