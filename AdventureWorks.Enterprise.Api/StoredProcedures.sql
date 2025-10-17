-- Procedimiento almacenado para obtener empleados con más tiempo en su departamento actual
CREATE PROCEDURE sp_EmpleadosMasTiempoEnDepartamento
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        e.BusinessEntityID,
        CONCAT(p.FirstName, ' ', ISNULL(p.MiddleName, ''), ' ', p.LastName) AS FullName,
        e.JobTitle,
        d.Name AS DepartmentName,
        edh.StartDate,
        DATEDIFF(DAY, edh.StartDate, GETDATE()) AS DaysInDepartment
    FROM HumanResources.Employee e
    INNER JOIN Person.Person p ON e.BusinessEntityID = p.BusinessEntityID
    INNER JOIN HumanResources.EmployeeDepartmentHistory edh ON e.BusinessEntityID = edh.BusinessEntityID
    INNER JOIN HumanResources.Department d ON edh.DepartmentID = d.DepartmentID
    WHERE edh.EndDate IS NULL -- Departamento actual
        AND e.CurrentFlag = 1 -- Empleado activo
    ORDER BY DaysInDepartment DESC
END

-- Procedimiento almacenado para obtener el top 10 de productos más vendidos
CREATE PROCEDURE sp_Top10ProductosMasVendidos
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP 10
        p.ProductID,
        p.Name AS ProductName,
        SUM(sod.OrderQty) AS TotalQuantitySold,
        SUM(sod.OrderQty * sod.UnitPrice * (1 - sod.UnitPriceDiscount)) AS TotalRevenue
    FROM Production.Product p
    INNER JOIN Sales.SalesOrderDetail sod ON p.ProductID = sod.ProductID
    INNER JOIN Sales.SalesOrderHeader soh ON sod.SalesOrderID = soh.SalesOrderID
    WHERE soh.Status IN (5, 6) -- Solo órdenes completadas o enviadas
    GROUP BY p.ProductID, p.Name
    ORDER BY TotalQuantitySold DESC
END

-- Procedimiento almacenado para obtener productos con bajo inventario
CREATE PROCEDURE sp_ProductosBajoInventario
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        p.ProductID,
        p.Name AS ProductName,
        p.ProductNumber,
        ISNULL(SUM(pi.Quantity), 0) AS TotalQuantity,
        p.ReorderPoint,
        p.SafetyStockLevel
    FROM Production.Product p
    LEFT JOIN Production.ProductInventory pi ON p.ProductID = pi.ProductID
    WHERE p.FinishedGoodsFlag = 1 -- Solo productos terminados
        AND p.SellEndDate IS NULL -- Productos que aún se venden
    GROUP BY p.ProductID, p.Name, p.ProductNumber, p.ReorderPoint, p.SafetyStockLevel
    HAVING ISNULL(SUM(pi.Quantity), 0) < 10 -- Cantidad menor a 10
    ORDER BY TotalQuantity ASC
END