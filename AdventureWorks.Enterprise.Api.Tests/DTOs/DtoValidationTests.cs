using System.ComponentModel.DataAnnotations;
using AdventureWorks.Enterprise.Api.DTOs.Produccion;
using AdventureWorks.Enterprise.Api.DTOs.RecursosHumanos;
using AdventureWorks.Enterprise.Api.DTOs.Ventas;

namespace AdventureWorks.Enterprise.Api.Tests.DTOs
{
    public class DtoValidationTests
    {
        private List<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, validationContext, validationResults, true);
            return validationResults;
        }

        [Fact]
        public void CreateProductDto_ValidData_PassesValidation()
        {
            // Arrange
            var product = new CreateProductDto
            {
                Name = "Valid Product",
                ProductNumber = "VP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 10,
                ReorderPoint = 5,
                StandardCost = 100.00m,
                ListPrice = 150.00m,
                SellStartDate = DateTime.Now
            };

            // Act
            var validationResults = ValidateModel(product);

            // Assert
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateProductDto_MissingRequiredFields_FailsValidation()
        {
            // Arrange
            var product = new CreateProductDto(); // No required fields set

            // Act
            var validationResults = ValidateModel(product);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("Name"));
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("ProductNumber"));
        }

        [Fact]
        public void CreateEmployeeDto_ValidData_PassesValidation()
        {
            // Arrange
            var employee = new CreateEmployeeDto
            {
                NationalIDNumber = "123456789",
                LoginID = "validuser",
                JobTitle = "Software Engineer",
                BirthDate = new DateTime(1990, 1, 1),
                MaritalStatus = "S",
                Gender = "M",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 20,
                CurrentFlag = true,
                DepartmentId = 1,
                ShiftId = 1
            };

            // Act
            var validationResults = ValidateModel(employee);

            // Assert
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateEmployeeDto_InvalidMaritalStatus_FailsValidation()
        {
            // Arrange
            var employee = new CreateEmployeeDto
            {
                NationalIDNumber = "123456789",
                LoginID = "validuser",
                JobTitle = "Software Engineer",
                BirthDate = new DateTime(1990, 1, 1),
                MaritalStatus = "X", // Invalid value
                Gender = "M",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 20,
                CurrentFlag = true,
                DepartmentId = 1,
                ShiftId = 1
            };

            // Act
            var validationResults = ValidateModel(employee);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("MaritalStatus"));
        }

        [Fact]
        public void CreateEmployeeDto_InvalidGender_FailsValidation()
        {
            // Arrange
            var employee = new CreateEmployeeDto
            {
                NationalIDNumber = "123456789",
                LoginID = "validuser",
                JobTitle = "Software Engineer",
                BirthDate = new DateTime(1990, 1, 1),
                MaritalStatus = "S",
                Gender = "X", // Invalid value
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 20,
                CurrentFlag = true,
                DepartmentId = 1,
                ShiftId = 1
            };

            // Act
            var validationResults = ValidateModel(employee);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("Gender"));
        }

        [Fact]
        public void CreateSalesOrderDto_ValidData_PassesValidation()
        {
            // Arrange
            var salesOrder = new CreateSalesOrderDto
            {
                DueDate = DateTime.Now.AddDays(30),
                Status = 1,
                CustomerID = 1,
                SalesPersonID = 1,
                BillToAddressID = 1,
                ShipToAddressID = 1,
                ShipMethodID = 1,
                TaxAmt = 15.00m,
                Freight = 10.00m,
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
            var validationResults = ValidateModel(salesOrder);

            // Assert
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateSalesOrderDetailDto_InvalidQuantity_FailsValidation()
        {
            // Arrange
            var orderDetail = new CreateSalesOrderDetailDto
            {
                ProductID = 1,
                OrderQty = 0, // Invalid quantity
                UnitPrice = 150.00m,
                UnitPriceDiscount = 0.00m,
                SpecialOfferID = 1
            };

            // Act
            var validationResults = ValidateModel(orderDetail);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("OrderQty"));
        }

        [Fact]
        public void CreateSalesOrderDetailDto_InvalidDiscount_FailsValidation()
        {
            // Arrange
            var orderDetail = new CreateSalesOrderDetailDto
            {
                ProductID = 1,
                OrderQty = 2,
                UnitPrice = 150.00m,
                UnitPriceDiscount = 1.5m, // Invalid discount (> 1)
                SpecialOfferID = 1
            };

            // Act
            var validationResults = ValidateModel(orderDetail);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("UnitPriceDiscount"));
        }

        [Fact]
        public void CreateWorkOrderDto_ValidData_PassesValidation()
        {
            // Arrange
            var workOrder = new CreateWorkOrderDto
            {
                ProductID = 1,
                OrderQty = 100,
                ScrappedQty = 0,
                StartDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act
            var validationResults = ValidateModel(workOrder);

            // Assert
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateWorkOrderDto_InvalidQuantity_FailsValidation()
        {
            // Arrange
            var workOrder = new CreateWorkOrderDto
            {
                ProductID = 1,
                OrderQty = 0, // Invalid quantity
                ScrappedQty = 0,
                StartDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7)
            };

            // Act
            var validationResults = ValidateModel(workOrder);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("OrderQty"));
        }

        [Fact]
        public void CreateProductInventoryDto_ValidData_PassesValidation()
        {
            // Arrange
            var inventory = new CreateProductInventoryDto
            {
                ProductID = 1,
                LocationID = 1,
                Shelf = "A",
                Bin = 1,
                Quantity = 25
            };

            // Act
            var validationResults = ValidateModel(inventory);

            // Assert
            Assert.Empty(validationResults);
        }

        [Fact]
        public void CreateProductInventoryDto_InvalidShelf_FailsValidation()
        {
            // Arrange
            var inventory = new CreateProductInventoryDto
            {
                ProductID = 1,
                LocationID = 1,
                Shelf = "ThisShelfNameIsTooLong", // Exceeds max length
                Bin = 1,
                Quantity = 25
            };

            // Act
            var validationResults = ValidateModel(inventory);

            // Assert
            Assert.NotEmpty(validationResults);
            Assert.Contains(validationResults, vr => vr.MemberNames.Contains("Shelf"));
        }
    }
}