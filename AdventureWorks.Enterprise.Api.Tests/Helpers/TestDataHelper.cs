using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;

namespace AdventureWorks.Enterprise.Api.Tests.Helpers
{
    public static class TestDataHelper
    {
        public static void SeedTestDatabase(AdventureWorksDbContext context)
        {
            // Clear existing data only if it exists
            if (context.Database.IsInMemory())
            {
                context.Database.EnsureCreated();
            }

            // Check if data already exists
            if (context.Departments.Any())
                return;

            // Seed Departments
            var departments = new List<Department>
            {
                new Department { DepartmentID = 1, Name = "Engineering", GroupName = "Research and Development" },
                new Department { DepartmentID = 2, Name = "Sales", GroupName = "Sales and Marketing" },
                new Department { DepartmentID = 3, Name = "HR", GroupName = "Executive General and Administration" }
            };

            // Seed Products
            var products = new List<Product>
            {
                new Product
                {
                    ProductID = 1,
                    Name = "Test Bike 1",
                    ProductNumber = "TB-001",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Red",
                    SafetyStockLevel = 10,
                    ReorderPoint = 5,
                    StandardCost = 500.00m,
                    ListPrice = 750.00m,
                    SellStartDate = DateTime.Now.AddYears(-1)
                },
                new Product
                {
                    ProductID = 2,
                    Name = "Test Bike 2",
                    ProductNumber = "TB-002",
                    MakeFlag = true,
                    FinishedGoodsFlag = true,
                    Color = "Blue",
                    SafetyStockLevel = 15,
                    ReorderPoint = 8,
                    StandardCost = 600.00m,
                    ListPrice = 900.00m,
                    SellStartDate = DateTime.Now.AddYears(-1)
                }
            };

            // Seed Employees
            var employees = new List<Employee>
            {
                new Employee
                {
                    BusinessEntityID = 1,
                    NationalIDNumber = "111111111",
                    LoginID = "testuser1",
                    JobTitle = "Software Engineer",
                    BirthDate = new DateTime(1990, 1, 1),
                    MaritalStatus = "S",
                    Gender = "M",
                    HireDate = new DateTime(2020, 1, 1),
                    SalariedFlag = true,
                    VacationHours = 40,
                    SickLeaveHours = 20,
                    CurrentFlag = true
                },
                new Employee
                {
                    BusinessEntityID = 2,
                    NationalIDNumber = "222222222",
                    LoginID = "testuser2",
                    JobTitle = "Sales Representative",
                    BirthDate = new DateTime(1985, 5, 15),
                    MaritalStatus = "M",
                    Gender = "F",
                    HireDate = new DateTime(2018, 3, 15),
                    SalariedFlag = true,
                    VacationHours = 60,
                    SickLeaveHours = 30,
                    CurrentFlag = true
                }
            };

            // Seed Customers
            var customers = new List<Customer>
            {
                new Customer { CustomerID = 1, PersonID = 1 },
                new Customer { CustomerID = 2, PersonID = 2 },
                new Customer { CustomerID = 3, StoreID = 1 }
            };

            // Seed SalesPersons
            var salesPersons = new List<SalesPerson>
            {
                new SalesPerson
                {
                    BusinessEntityID = 2,
                    SalesQuota = 250000,
                    Bonus = 5000,
                    CommissionPct = 0.05m,
                    SalesYTD = 150000,
                    SalesLastYear = 200000
                }
            };

            context.Departments.AddRange(departments);
            context.Products.AddRange(products);
            context.Employees.AddRange(employees);
            context.Customers.AddRange(customers);
            context.SalesPersons.AddRange(salesPersons);

            // Seed Department History
            var deptHistories = new List<EmployeeDepartmentHistory>
            {
                new EmployeeDepartmentHistory
                {
                    BusinessEntityID = 1,
                    DepartmentID = 1,
                    ShiftID = 1,
                    StartDate = new DateTime(2020, 1, 1)
                },
                new EmployeeDepartmentHistory
                {
                    BusinessEntityID = 2,
                    DepartmentID = 2,
                    ShiftID = 1,
                    StartDate = new DateTime(2018, 3, 15)
                }
            };

            context.EmployeeDepartmentHistories.AddRange(deptHistories);

            // Seed Product Inventory
            var inventories = new List<ProductInventory>
            {
                new ProductInventory
                {
                    ProductID = 1,
                    LocationID = 1,
                    Shelf = "A",
                    Bin = 1,
                    Quantity = 5 // Low inventory for testing
                },
                new ProductInventory
                {
                    ProductID = 2,
                    LocationID = 1,
                    Shelf = "B",
                    Bin = 2,
                    Quantity = 25
                }
            };

            context.ProductInventories.AddRange(inventories);

            // Seed Work Orders
            var workOrders = new List<WorkOrder>
            {
                new WorkOrder
                {
                    WorkOrderID = 1,
                    ProductID = 1,
                    OrderQty = 100,
                    ScrappedQty = 5,
                    StartDate = DateTime.Now.AddDays(-10),
                    DueDate = DateTime.Now.AddDays(5)
                }
            };

            context.WorkOrders.AddRange(workOrders);

            context.SaveChanges();
        }

        public static void CleanDatabase(AdventureWorksDbContext context)
        {
            if (context.Database.IsInMemory())
            {
                context.Database.EnsureDeleted();
            }
        }
    }
}