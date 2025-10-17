using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.Produccion;

namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
    public class ProduccionControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<ProduccionController>> _mockLogger;
        private readonly ProduccionController _controller;

        public ProduccionControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<ProduccionController>>();
            _controller = new ProduccionController(_context, _mockLogger.Object);

            SeedTestData();
        }

        private void SeedTestData()
        {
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

            var product2 = new Product
            {
                ProductID = 2,
                Name = "Test Product 2",
                ProductNumber = "TP-002",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                Color = "Blue",
                SafetyStockLevel = 15,
                ReorderPoint = 8,
                StandardCost = 200.00m,
                ListPrice = 250.00m,
                SellStartDate = DateTime.Now
            };

            var inventory1 = new ProductInventory
            {
                ProductID = 1,
                LocationID = 1,
                Shelf = "A",
                Bin = 1,
                Quantity = 5
            };

            var workOrder1 = new WorkOrder
            {
                WorkOrderID = 1,
                ProductID = 1,
                OrderQty = 100,
                ScrappedQty = 0,
                StartDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7)
            };

            _context.Products.AddRange(product1, product2);
            _context.ProductInventories.Add(inventory1);
            _context.WorkOrders.Add(workOrder1);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetProducts_ReturnsOkResult_WithProducts()
        {
            // Act
            var result = await _controller.GetProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Equal(2, products.Count());
        }

        [Fact]
        public async Task GetProducts_ReturnsInternalServerError_WhenExceptionThrown()
        {
            // Arrange
            _context.Dispose(); // Force an exception

            // Act
            var result = await _controller.GetProducts();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetProduct(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var product = Assert.IsType<ProductDto>(okResult.Value);
            Assert.Equal("Test Product 1", product.Name);
        }

        [Fact]
        public async Task GetProduct_NonExistingId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetProduct(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateProduct_ValidProduct_ReturnsCreatedResult()
        {
            // Arrange
            var newProduct = new CreateProductDto
            {
                Name = "New Test Product",
                ProductNumber = "NTP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 20,
                ReorderPoint = 10,
                StandardCost = 300.00m,
                ListPrice = 400.00m,
                SellStartDate = DateTime.Now
            };

            // Act
            var result = await _controller.CreateProduct(newProduct);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task CreateProduct_DuplicateProductNumber_ReturnsBadRequest()
        {
            // Arrange
            var duplicateProduct = new CreateProductDto
            {
                Name = "Duplicate Product",
                ProductNumber = "TP-001", // Already exists
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 20,
                ReorderPoint = 10,
                StandardCost = 300.00m,
                ListPrice = 400.00m,
                SellStartDate = DateTime.Now
            };

            // Act
            var result = await _controller.CreateProduct(duplicateProduct);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateProduct_ExistingProduct_ReturnsNoContent()
        {
            // Arrange
            var updateDto = new UpdateProductDto
            {
                Name = "Updated Product Name",
                StandardCost = 120.00m,
                ListPrice = 180.00m
            };

            // Act
            var result = await _controller.UpdateProduct(1, updateDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_NonExistingProduct_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new UpdateProductDto
            {
                Name = "Updated Product Name"
            };

            // Act
            var result = await _controller.UpdateProduct(999, updateDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetProductInventory_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetProductInventory();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var inventory = Assert.IsAssignableFrom<IEnumerable<ProductInventoryDto>>(okResult.Value);
            Assert.Single(inventory);
        }

        [Fact]
        public async Task CreateProductInventory_ValidInventory_ReturnsCreatedResult()
        {
            // Arrange
            var newInventory = new CreateProductInventoryDto
            {
                ProductID = 2,
                LocationID = 1,
                Shelf = "B",
                Bin = 2,
                Quantity = 25
            };

            // Act
            var result = await _controller.CreateProductInventory(newInventory);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task CreateProductInventory_NonExistingProduct_ReturnsBadRequest()
        {
            // Arrange
            var newInventory = new CreateProductInventoryDto
            {
                ProductID = 999, // Non-existing product
                LocationID = 1,
                Shelf = "C",
                Bin = 3,
                Quantity = 30
            };

            // Act
            var result = await _controller.CreateProductInventory(newInventory);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetWorkOrders_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetWorkOrders();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var workOrders = Assert.IsAssignableFrom<IEnumerable<WorkOrderDto>>(okResult.Value);
            Assert.Single(workOrders);
        }

        [Fact]
        public async Task CreateWorkOrder_ValidWorkOrder_ReturnsCreatedResult()
        {
            // Arrange
            var newWorkOrder = new CreateWorkOrderDto
            {
                ProductID = 2,
                OrderQty = 50,
                ScrappedQty = 0,
                StartDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(10)
            };

            // Act
            var result = await _controller.CreateWorkOrder(newWorkOrder);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task CreateWorkOrder_InvalidDates_ReturnsBadRequest()
        {
            // Arrange
            var newWorkOrder = new CreateWorkOrderDto
            {
                ProductID = 1,
                OrderQty = 50,
                ScrappedQty = 0,
                StartDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(-1) // Due date before start date
            };

            // Act
            var result = await _controller.CreateWorkOrder(newWorkOrder);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetLowInventoryProducts_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetLowInventoryProducts();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<LowInventoryReportDto>>(okResult.Value);
            Assert.True(products.Any());
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}