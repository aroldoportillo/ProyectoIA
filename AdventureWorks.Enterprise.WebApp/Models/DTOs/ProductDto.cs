namespace AdventureWorks.Enterprise.WebApp.Models.DTOs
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
        public string Name { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public bool MakeFlag { get; set; } = true;
        public bool FinishedGoodsFlag { get; set; } = true;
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
        public DateTime SellStartDate { get; set; }
        public DateTime? SellEndDate { get; set; }
    }

    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public string? Color { get; set; }
        public short? SafetyStockLevel { get; set; }
        public short? ReorderPoint { get; set; }
        public decimal? StandardCost { get; set; }
        public decimal? ListPrice { get; set; }
        public string? Size { get; set; }
        public decimal? Weight { get; set; }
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
        public int ProductID { get; set; }
        public short LocationID { get; set; }
        public string Shelf { get; set; } = string.Empty;
        public byte Bin { get; set; }
        public short Quantity { get; set; }
    }

    public class UpdateProductInventoryDto
    {
        public string? Shelf { get; set; }
        public byte? Bin { get; set; }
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
        public int ProductID { get; set; }
        public int OrderQty { get; set; }
        public short ScrappedQty { get; set; } = 0;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class UpdateWorkOrderDto
    {
        public int? OrderQty { get; set; }
        public short? ScrappedQty { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? DueDate { get; set; }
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