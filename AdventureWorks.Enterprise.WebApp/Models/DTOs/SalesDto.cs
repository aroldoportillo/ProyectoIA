namespace AdventureWorks.Enterprise.WebApp.Models.DTOs
{
    public class SalesOrderHeaderDto
    {
        public int SalesOrderID { get; set; }
        public string SalesOrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte Status { get; set; }
        public string StatusDescription { get; set; } = string.Empty;
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int? SalesPersonID { get; set; }
        public string? SalesPersonName { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public decimal TotalDue { get; set; }
        public List<SalesOrderDetailDto> SalesOrderDetails { get; set; } = new List<SalesOrderDetailDto>();
    }

    public class CreateSalesOrderHeaderDto
    {
        public DateTime DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte Status { get; set; } = 1;
        public int CustomerID { get; set; }
        public int? SalesPersonID { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmt { get; set; }
        public decimal Freight { get; set; }
        public List<CreateSalesOrderDetailDto> SalesOrderDetails { get; set; } = new List<CreateSalesOrderDetailDto>();
    }

    public class UpdateSalesOrderHeaderDto
    {
        public DateTime? DueDate { get; set; }
        public DateTime? ShipDate { get; set; }
        public byte? Status { get; set; }
        public int? SalesPersonID { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TaxAmt { get; set; }
        public decimal? Freight { get; set; }
    }

    public class SalesOrderDetailDto
    {
        public int SalesOrderID { get; set; }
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
        public int ProductID { get; set; }
        public short OrderQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitPriceDiscount { get; set; } = 0;
    }

    public class CustomerDto
    {
        public int CustomerID { get; set; }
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

    public class TopProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductNumber { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}