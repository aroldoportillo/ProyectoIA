using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.Ventas;

namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
    public class VentasControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<VentasController>> _mockLogger;
        private readonly VentasController _controller;

        public VentasControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<VentasController>>();
            _controller = new VentasController(_context, _mockLogger.Object);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var customer1 = new Customer
            {
                CustomerID = 1,
                PersonID = 1,
                StoreID = null
            };

            var customer2 = new Customer
            {
                CustomerID = 2,
                PersonID = null,
                StoreID = 1
            };

            var employee1 = new Employee
            {
                BusinessEntityID = 1,
                NationalIDNumber = "123456789",
                LoginID = "salesperson1",
                JobTitle = "Sales Representative",
                BirthDate = new DateTime(1985, 1, 1),
                MaritalStatus = "S",
                Gender = "M",
                HireDate = new DateTime(2015, 1, 1),
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 20,
                CurrentFlag = true
            };

            var salesPerson1 = new SalesPerson
            {
                BusinessEntityID = 1,
                SalesQuota = 250000,
                Bonus = 5000,
                CommissionPct = 0.05m,
                SalesYTD = 150000,
                SalesLastYear = 200000
            };

            var product1 = new Product
            {
                ProductID = 1,
                Name = "Test Product 1",
                ProductNumber = "TP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Red",
                SafetyStockLevel = 10,
                ReorderPoint = 5,
                StandardCost = 100.00m,
                ListPrice = 150.00m,
                SellStartDate = DateTime.Now
            };

            var salesOrder1 = new SalesOrderHeader
            {
                SalesOrderID = 1,
                OrderDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(30),
                Status = 1,
                CustomerID = 1,
                SalesPersonID = 1,
                SubTotal = 150.00m,
                TaxAmt = 15.00m,
                Freight = 10.00m,
                BillToAddressID = 1,
                ShipToAddressID = 1,
                ShipMethodID = 1
            };

            var salesOrderDetail1 = new SalesOrderDetail
            {
                SalesOrderDetailID = 1,
                SalesOrderID = 1,
                ProductID = 1,
                OrderQty = 1,
                UnitPrice = 150.00m,
                UnitPriceDiscount = 0.00m,
                SpecialOfferID = 1
            };

            _context.Customers.AddRange(customer1, customer2);
            _context.Employees.Add(employee1);
            _context.SalesPersons.Add(salesPerson1);
            _context.Products.Add(product1);
            _context.SalesOrderHeaders.Add(salesOrder1);
            _context.SalesOrderDetails.Add(salesOrderDetail1);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetSalesOrders_ReturnsOkResult_WithOrders()
        {
            // Act
            var result = await _controller.GetSalesOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var orders = Assert.IsAssignableFrom<IEnumerable<SalesOrderDto>>(okResult.Value);
            Assert.Single(orders);
        }

        [Fact]
        public async Task GetSalesOrders_ReturnsInternalServerError_WhenExceptionThrown()
        {
            // Arrange
            _context.Dispose(); // Force an exception

            // Act
            var result = await _controller.GetSalesOrders();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetSalesOrder_ExistingId_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetSalesOrder(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var order = Assert.IsType<SalesOrderDto>(okResult.Value);
            Assert.Equal(1, order.SalesOrderID);
        }

        [Fact]
        public async Task GetSalesOrder_NonExistingId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetSalesOrder(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateSalesOrder_ValidOrder_ReturnsCreatedResult()
        {
            // Arrange
            var newOrder = new CreateSalesOrderDto
            {
                DueDate = DateTime.Now.AddDays(30),
                Status = 1,
                CustomerID = 2,
                SalesPersonID = 1,
                BillToAddressID = 1,
                ShipToAddressID = 1,
                ShipMethodID = 1,
                TaxAmt = 20.00m,
                Freight = 15.00m,
                Details = new List<CreateSalesOrderDetailDto>
                {
                    new CreateSalesOrderDetailDto
                    {
                        ProductID = 1,
                        OrderQty = 2,
                        UnitPrice = 150.00m,
                        UnitPriceDiscount = 0.00m,
                        SpecialOfferID = 1
                    }
                }
            };

            // Act
            var result = await _controller.CreateSalesOrder(newOrder);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task CreateSalesOrder_NonExistingCustomer_ReturnsBadRequest()
        {
            // Arrange
            var newOrder = new CreateSalesOrderDto
            {
                DueDate = DateTime.Now.AddDays(30),
                Status = 1,
                CustomerID = 999, // Non-existing customer
                SalesPersonID = 1,
                BillToAddressID = 1,
                ShipToAddressID = 1,
                ShipMethodID = 1,
                TaxAmt = 20.00m,
                Freight = 15.00m,
                Details = new List<CreateSalesOrderDetailDto>
                {
                    new CreateSalesOrderDetailDto
                    {
                        ProductID = 1,
                        OrderQty = 2,
                        UnitPrice = 150.00m,
                        UnitPriceDiscount = 0.00m,
                        SpecialOfferID = 1
                    }
                }
            };

            // Act
            var result = await _controller.CreateSalesOrder(newOrder);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateSalesOrder_ExistingOrder_ReturnsNoContent()
        {
            // Arrange
            var updateDto = new UpdateSalesOrderDto
            {
                DueDate = DateTime.Now.AddDays(45),
                Status = 2,
                TaxAmt = 18.00m,
                Freight = 12.00m
            };

            // Act
            var result = await _controller.UpdateSalesOrder(1, updateDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateSalesOrder_NonExistingOrder_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new UpdateSalesOrderDto
            {
                Status = 2
            };

            // Act
            var result = await _controller.UpdateSalesOrder(999, updateDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetCustomers_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetCustomers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var customers = Assert.IsAssignableFrom<IEnumerable<CustomerDto>>(okResult.Value);
            Assert.Equal(2, customers.Count());
        }

        [Fact]
        public async Task GetSalesPersons_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetSalesPersons();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var salesPersons = Assert.IsAssignableFrom<IEnumerable<SalesPersonDto>>(okResult.Value);
            Assert.Single(salesPersons);
        }

        [Fact]
        public async Task GetTopProducts_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetTopProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<TopProductReportDto>>(okResult.Value);
            Assert.NotNull(products);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}