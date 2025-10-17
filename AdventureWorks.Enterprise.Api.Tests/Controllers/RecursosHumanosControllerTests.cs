using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.RecursosHumanos;

namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
    public class RecursosHumanosControllerTests : IDisposable
    {
        private readonly AdventureWorksDbContext _context;
        private readonly Mock<ILogger<RecursosHumanosController>> _mockLogger;
        private readonly RecursosHumanosController _controller;

        public RecursosHumanosControllerTests()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AdventureWorksDbContext(options);
            _mockLogger = new Mock<ILogger<RecursosHumanosController>>();
            _controller = new RecursosHumanosController(_context, _mockLogger.Object);

            SeedTestData();
        }

        private void SeedTestData()
        {
            var department1 = new Department
            {
                DepartmentID = 1,
                Name = "IT",
                GroupName = "Technology"
            };

            var department2 = new Department
            {
                DepartmentID = 2,
                Name = "HR",
                GroupName = "Administration"
            };

            var employee1 = new Employee
            {
                BusinessEntityID = 1,
                NationalIDNumber = "123456789",
                LoginID = "testuser1",
                JobTitle = "Software Developer",
                BirthDate = new DateTime(1990, 1, 1),
                MaritalStatus = "S",
                Gender = "M",
                HireDate = new DateTime(2020, 1, 1),
                SalariedFlag = true,
                VacationHours = 40,
                SickLeaveHours = 20,
                CurrentFlag = true
            };

            var employee2 = new Employee
            {
                BusinessEntityID = 2,
                NationalIDNumber = "987654321",
                LoginID = "testuser2",
                JobTitle = "HR Manager",
                BirthDate = new DateTime(1985, 5, 15),
                MaritalStatus = "M",
                Gender = "F",
                HireDate = new DateTime(2018, 3, 15),
                SalariedFlag = true,
                VacationHours = 60,
                SickLeaveHours = 30,
                CurrentFlag = true
            };

            var deptHistory1 = new EmployeeDepartmentHistory
            {
                BusinessEntityID = 1,
                DepartmentID = 1,
                ShiftID = 1,
                StartDate = new DateTime(2020, 1, 1)
            };

            var deptHistory2 = new EmployeeDepartmentHistory
            {
                BusinessEntityID = 2,
                DepartmentID = 2,
                ShiftID = 1,
                StartDate = new DateTime(2018, 3, 15)
            };

            _context.Departments.AddRange(department1, department2);
            _context.Employees.AddRange(employee1, employee2);
            _context.EmployeeDepartmentHistories.AddRange(deptHistory1, deptHistory2);
            _context.SaveChanges();
        }

        [Fact]
        public async Task GetEmployees_ReturnsOkResult_WithEmployees()
        {
            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var employees = Assert.IsAssignableFrom<IEnumerable<EmployeeDto>>(okResult.Value);
            Assert.Equal(2, employees.Count());
        }

        [Fact]
        public async Task GetEmployees_ReturnsInternalServerError_WhenExceptionThrown()
        {
            // Arrange
            _context.Dispose(); // Force an exception

            // Act
            var result = await _controller.GetEmployees();

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetEmployee_ExistingId_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetEmployee(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var employee = Assert.IsType<EmployeeDto>(okResult.Value);
            Assert.Equal("testuser1", employee.LoginID);
        }

        [Fact]
        public async Task GetEmployee_NonExistingId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetEmployee(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_ValidEmployee_ReturnsCreatedResult()
        {
            // Arrange
            var newEmployee = new CreateEmployeeDto
            {
                NationalIDNumber = "555666777",
                LoginID = "newuser",
                JobTitle = "QA Engineer",
                BirthDate = new DateTime(1992, 6, 10),
                MaritalStatus = "S",
                Gender = "M",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 0,
                SickLeaveHours = 0,
                CurrentFlag = true,
                DepartmentId = 1,
                ShiftId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_NonExistingDepartment_ReturnsBadRequest()
        {
            // Arrange
            var newEmployee = new CreateEmployeeDto
            {
                NationalIDNumber = "555666778",
                LoginID = "newuser2",
                JobTitle = "Test Engineer",
                BirthDate = new DateTime(1992, 6, 10),
                MaritalStatus = "S",
                Gender = "F",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 0,
                SickLeaveHours = 0,
                CurrentFlag = true,
                DepartmentId = 999, // Non-existing department
                ShiftId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateEmployee_UnderageEmployee_ReturnsBadRequest()
        {
            // Arrange
            var newEmployee = new CreateEmployeeDto
            {
                NationalIDNumber = "555666779",
                LoginID = "underageuser",
                JobTitle = "Junior Developer",
                BirthDate = DateTime.Today.AddYears(-17), // Under 18
                MaritalStatus = "S",
                Gender = "M",
                HireDate = DateTime.Now,
                SalariedFlag = true,
                VacationHours = 0,
                SickLeaveHours = 0,
                CurrentFlag = true,
                DepartmentId = 1,
                ShiftId = 1
            };

            // Act
            var result = await _controller.CreateEmployee(newEmployee);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateEmployee_ExistingEmployee_ReturnsNoContent()
        {
            // Arrange
            var updateDto = new UpdateEmployeeDto
            {
                JobTitle = "Senior Software Developer",
                VacationHours = 50,
                SickLeaveHours = 25
            };

            // Act
            var result = await _controller.UpdateEmployee(1, updateDto);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateEmployee_NonExistingEmployee_ReturnsNotFound()
        {
            // Arrange
            var updateDto = new UpdateEmployeeDto
            {
                JobTitle = "Updated Title"
            };

            // Act
            var result = await _controller.UpdateEmployee(999, updateDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetDepartments_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetDepartments();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var departments = Assert.IsAssignableFrom<IEnumerable<DepartmentDto>>(okResult.Value);
            Assert.Equal(2, departments.Count());
        }

        [Fact]
        public async Task GetTopEmployees_ReturnsOkResult()
        {
            // Act
            var result = await _controller.GetTopEmployees();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var employees = Assert.IsAssignableFrom<IEnumerable<EmployeeReportDto>>(okResult.Value);
            Assert.True(employees.Any());
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}