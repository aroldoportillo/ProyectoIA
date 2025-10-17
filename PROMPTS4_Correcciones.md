______________________________________________________________________________________________________________________________
  /fix al cargar la pagina, me muestra los menus, pero al dar click al menu produccion, no muestra nada
______________________________________________________________________________________________________________________________
  
  al dar click en los 3 botones de reportes, no funciona ni uno, me muestra: 
  Error al cargar reporte de empleados: Response status code does not indicate success: 404 (Not Found).
  Error al cargar reporte de productos: Response status code does not indicate success: 500 (Internal Server Error).
  Error al cargar reporte de inventario: Response status code does not indicate success: 500 (Internal Server Error).
 
______________________________________________________________________________________________________________________________ 
  
  error en  el metodo GetLowInventoryProducts al ejecutar: 
   var result = await _context.Database.SqlQueryRaw<LowInventoryReportDto>(@"
     EXEC sp_ProductosBajoInventario")
     .ToListAsync();
error:	 
  System.InvalidCastException: 'Unable to cast object of type 'System.Int32' to type 'System.Int16'.'
  
______________________________________________________________________________________________________________________________  
  
 oma como contexto los procedimientos almacenados y verifica
  use AdventureWorks2014
-- Procedimiento almacenado para obtener empleados con más tiempo en su departamento actual
alter PROCEDURE sp_EmpleadosMasTiempoEnDepartamento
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
alter PROCEDURE sp_ProductosBajoInventario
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

el reporte de ventas sp_Top10ProductosMasVendidos, en la pagina no muestra los valores de ventas totales, toma como referencia el codigo del procedimiento
el reporte de recursos humanos sp_EmpleadosMasTiempoEnDepartamento en la pagina muestra valor 0 en la colunna "Años en Departamento" y en empleado me sale en blanco 

______________________________________________________________________________________________________________________________
puedes agregar paginado en todos los grid(listas usadas) en el proyecto AdventureWorks.Enterprise.WebApp para mostrar un maximo de 40 registros por pagina,
 que tenga los botones para navegar entre las paginas. tambien para los reportes y limpia el espacio donde se muestran los datos de los reportes, antes de mostrarlo, 
 para que no aparezcan los datos de los 3 reportes juntos

______________________________________________________________________________________________________________________________
en la lista de ordenes de ventas en la columna Numero Orden me aparece en blanco para todos los registros y
en el listado de empleados, en la columna Nombre  Completo me aparece en blanco, coloca el valor de LoginId en vez del nombre completo al igual en el reporte de recursos humanos, cambia la columna empleado por el valor de LoginId del empleado

______________________________________________________________________________________________________________________________

coloca en la pantalla de inicio el mensaje: "Bienvenido al sistema AdventureWorks Enterprise" en vez del mensaje de Hello, World¡

______________________________________________________________________________________________________________________________
al crear una nueva orden de venta el combo cliente no muestra informacion y el combo vendedor tampoco, revisa para crear una orden y modificar

______________________________________________________________________________________________________________________________

Genera pruebas unitarias en el proyecto AdventureWorks.Enterprise.Api.Tests, con un caso de exito y error para cada metodo, los metodos deben de ser de todos los controller del proyecto AdventureWorks.Enterprise.Api