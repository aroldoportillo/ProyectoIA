using AdventureWorks.Enterprise.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Data
{
    public class AdventureWorksDbContext : DbContext
    {
        public AdventureWorksDbContext(DbContextOptions<AdventureWorksDbContext> options) : base(options)
        {
        }

        // Human Resources
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; }

        // Sales
        public DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; }
        public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesPerson> SalesPersons { get; set; }

        // Production
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductInventory> ProductInventories { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite keys
            modelBuilder.Entity<EmployeeDepartmentHistory>()
                .HasKey(e => new { e.BusinessEntityID, e.StartDate, e.DepartmentID, e.ShiftID });

            modelBuilder.Entity<SalesOrderDetail>()
                .HasKey(e => new { e.SalesOrderID, e.SalesOrderDetailID });

            modelBuilder.Entity<ProductInventory>()
                .HasKey(e => new { e.ProductID, e.LocationID });

            // Configure relationships
            modelBuilder.Entity<EmployeeDepartmentHistory>()
                .HasOne(e => e.Employee)
                .WithMany(e => e.EmployeeDepartmentHistories)
                .HasForeignKey(e => e.BusinessEntityID);

            modelBuilder.Entity<EmployeeDepartmentHistory>()
                .HasOne(e => e.Department)
                .WithMany(d => d.EmployeeDepartmentHistories)
                .HasForeignKey(e => e.DepartmentID);

            modelBuilder.Entity<SalesOrderHeader>()
                .HasOne(s => s.Customer)
                .WithMany(c => c.SalesOrderHeaders)
                .HasForeignKey(s => s.CustomerID);

            modelBuilder.Entity<SalesOrderHeader>()
                .HasOne(s => s.SalesPerson)
                .WithMany(sp => sp.SalesOrderHeaders)
                .HasForeignKey(s => s.SalesPersonID);

            modelBuilder.Entity<SalesOrderDetail>()
                .HasOne(sd => sd.SalesOrderHeader)
                .WithMany(sh => sh.SalesOrderDetails)
                .HasForeignKey(sd => sd.SalesOrderID);

            modelBuilder.Entity<SalesOrderDetail>()
                .HasOne(sd => sd.Product)
                .WithMany(p => p.SalesOrderDetails)
                .HasForeignKey(sd => sd.ProductID);

            modelBuilder.Entity<SalesPerson>()
                .HasOne(sp => sp.Employee)
                .WithMany()
                .HasForeignKey(sp => sp.BusinessEntityID);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.ProductSubcategory)
                .WithMany(ps => ps.Products)
                .HasForeignKey(p => p.ProductSubcategoryID);

            modelBuilder.Entity<ProductInventory>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductInventories)
                .HasForeignKey(pi => pi.ProductID);

            modelBuilder.Entity<WorkOrder>()
                .HasOne(wo => wo.Product)
                .WithMany(p => p.WorkOrders)
                .HasForeignKey(wo => wo.ProductID);

            // Configure computed columns as read-only
            modelBuilder.Entity<SalesOrderHeader>()
                .Property(s => s.OrderDate)
                .HasDefaultValueSql("getdate()");

            modelBuilder.Entity<Employee>()
                .Property(e => e.RowGuid)
                .HasDefaultValueSql("newid()");

            modelBuilder.Entity<Employee>()
                .Property(e => e.ModifiedDate)
                .HasDefaultValueSql("getdate()");
        }
    }
}