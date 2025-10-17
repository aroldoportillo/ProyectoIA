# Documentación Técnica - Módulo de Producción
## AdventureWorks Enterprise API

---

### **?? Información General**

| **Campo** | **Valor** |
|-----------|-----------|
| **Módulo** | Producción |
| **Controlador** | ProduccionController |
| **Namespace** | AdventureWorks.Enterprise.Api.Controllers |
| **Esquema BD** | Production |
| **Versión API** | v1 |
| **Framework** | .NET 8 |
| **ORM** | Entity Framework Core |

---

## **??? Arquitectura del Módulo**

### **Diagrama de Componentes**

```
???????????????????????????????????????????????????????????????
?                   MÓDULO DE PRODUCCIÓN                      ?
???????????????????????????????????????????????????????????????
?                                                             ?
?  ???????????????????    ???????????????????                ?
?  ?   Controllers   ?    ?      DTOs       ?                ?
?  ?                 ?    ?                 ?                ?
?  ? ProduccionCtrl  ?????? ProductDto      ?                ?
?  ?                 ?    ? WorkOrderDto    ?                ?
?  ?                 ?    ? InventoryDto    ?                ?
?  ???????????????????    ???????????????????                ?
?           ?                       ?                        ?
?           ?                       ?                        ?
?  ???????????????????    ???????????????????                ?
?  ?     Models      ?    ?    Services     ?                ?
?  ?                 ?    ?                 ?                ?
?  ? Product         ?    ? DbContext       ?                ?
?  ? ProductInventory?    ? ILogger         ?                ?
?  ? WorkOrder       ?    ?                 ?                ?
?  ? ProductSubcat.  ?    ?                 ?                ?
?  ???????????????????    ???????????????????                ?
?           ?                       ?                        ?
?           ?                       ?                        ?
?  ???????????????????????????????????????????               ?
?  ?          Base de Datos                  ?               ?
?  ?      (AdventureWorks2014)               ?               ?
?  ?                                         ?               ?
?  ? Production.Product                      ?               ?
?  ? Production.ProductInventory             ?               ?
?  ? Production.WorkOrder                    ?               ?
?  ? Production.ProductSubcategory           ?               ?
?  ???????????????????????????????????????????               ?
???????????????????????????????????????????????????????????????
```

---

## **?? Endpoints del API**

### **1. Gestión de Productos**

#### **?? Listar Productos**
```http
GET /api/Produccion/products
```
- **Descripción**: Obtiene lista completa de productos con inventarios
- **Respuesta**: `200 OK` - Array de `ProductDto`
- **Incluye**: Subcategoría, inventarios por ubicación
- **Logging**: Registra obtención de lista de productos

#### **?? Obtener Producto Específico**
```http
GET /api/Produccion/products/{id}
```
- **Parámetros**: `id` (int) - ID del producto
- **Respuesta**: 
  - `200 OK` - `ProductDto`
  - `404 Not Found` - Producto no encontrado
- **Incluye**: Detalles completos + inventarios

#### **? Crear Producto**
```http
POST /api/Produccion/products
Content-Type: application/json

{
  "name": "string",
  "productNumber": "string",
  "makeFlag": true,
  "finishedGoodsFlag": true,
  "color": "string",
  "safetyStockLevel": 0,
  "reorderPoint": 0,
  "standardCost": 0,
  "listPrice": 0,
  "sellStartDate": "2024-01-01"
}
```
- **Validaciones**:
  - Número de producto único
  - Subcategoría existente (si aplica)
  - Campos requeridos y rangos
- **Respuesta**: 
  - `201 Created` - Producto creado
  - `400 Bad Request` - Error de validación

#### **?? Actualizar Producto**
```http
PUT /api/Produccion/products/{id}
Content-Type: application/json

{
  "name": "string",
  "color": "string",
  "standardCost": 0,
  "listPrice": 0
}
```
- **Respuesta**: 
  - `204 No Content` - Actualización exitosa
  - `404 Not Found` - Producto no encontrado

### **2. Gestión de Inventario**

#### **?? Listar Inventario**
```http
GET /api/Produccion/product-inventory
```
- **Descripción**: Obtiene inventario de todos los productos por ubicación
- **Respuesta**: `200 OK` - Array de `ProductInventoryDto`

#### **? Crear Inventario**
```http
POST /api/Produccion/product-inventory
Content-Type: application/json

{
  "productID": 0,
  "locationID": 0,
  "shelf": "string",
  "bin": 0,
  "quantity": 0
}
```
- **Validaciones**:
  - Producto existente
  - Combinación única (ProductID + LocationID)
- **Respuesta**: 
  - `201 Created` - Inventario creado
  - `400 Bad Request` - Validación fallida

#### **?? Actualizar Inventario**
```http
PUT /api/Produccion/product-inventory/{productId}/{locationId}
Content-Type: application/json

{
  "shelf": "string",
  "bin": 0,
  "quantity": 0
}
```
- **Respuesta**: 
  - `204 No Content` - Actualización exitosa
  - `404 Not Found` - Inventario no encontrado

### **3. Gestión de Órdenes de Trabajo**

#### **?? Listar Órdenes de Trabajo**
```http
GET /api/Produccion/work-orders
```
- **Descripción**: Obtiene todas las órdenes de trabajo
- **Respuesta**: `200 OK` - Array de `WorkOrderDto`
- **Incluye**: Nombre del producto, cantidades calculadas

#### **? Crear Orden de Trabajo**
```http
POST /api/Produccion/work-orders
Content-Type: application/json

{
  "productID": 0,
  "orderQty": 0,
  "scrappedQty": 0,
  "startDate": "2024-01-01",
  "endDate": "2024-01-10",
  "dueDate": "2024-01-15"
}
```
- **Validaciones**:
  - Producto existente
  - Fechas válidas (fin >= inicio, vencimiento >= inicio)
- **Respuesta**: 
  - `201 Created` - Orden creada
  - `400 Bad Request` - Error de validación

#### **?? Actualizar Orden de Trabajo**
```http
PUT /api/Produccion/work-orders/{id}
Content-Type: application/json

{
  "orderQty": 0,
  "scrappedQty": 0,
  "endDate": "2024-01-10",
  "dueDate": "2024-01-15"
}
```

### **4. Servicios Auxiliares**

#### **?? Subcategorías de Productos**
```http
GET /api/Produccion/product-subcategories
```
- **Descripción**: Lista todas las subcategorías con conteo de productos
- **Respuesta**: `200 OK` - Array de `ProductSubcategoryDto`

#### **?? Reporte de Bajo Inventario**
```http
GET /api/Produccion/reports/low-inventory
```
- **Descripción**: Productos con inventario ? 10 unidades
- **Respuesta**: `200 OK` - Array de `LowInventoryReportDto`
- **Ordenamiento**: Por cantidad total ascendente

---

## **?? Modelos de Datos**

### **??? Product**
```csharp
[Table("Product", Schema = "Production")]
public class Product
{
    [Key]
    public int ProductID { get; set; }
    
    [Required, StringLength(50)]
    public string Name { get; set; }
    
    [Required, StringLength(25)]
    public string ProductNumber { get; set; }
    
    public bool MakeFlag { get; set; } = true;
    public bool FinishedGoodsFlag { get; set; } = true;
    
    [StringLength(15)]
    public string? Color { get; set; }
    
    public short SafetyStockLevel { get; set; }
    public short ReorderPoint { get; set; }
    
    [Column(TypeName = "money")]
    public decimal StandardCost { get; set; }
    
    [Column(TypeName = "money")]
    public decimal ListPrice { get; set; }
    
    [StringLength(5)]
    public string? Size { get; set; }
    
    [Column(TypeName = "decimal(8, 2)")]
    public decimal? Weight { get; set; }
    
    public int DaysToManufacture { get; set; }
    
    [StringLength(2)]
    public string? ProductLine { get; set; }
    
    [StringLength(2)]
    public string? Class { get; set; }
    
    [StringLength(2)]
    public string? Style { get; set; }
    
    public int? ProductSubcategoryID { get; set; }
    public DateTime SellStartDate { get; set; }
    public DateTime? SellEndDate { get; set; }
    
    // Metadatos
    public Guid RowGuid { get; set; } = Guid.NewGuid();
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
    
    // Navegación
    public virtual ProductSubcategory? ProductSubcategory { get; set; }
    public virtual ICollection<ProductInventory> ProductInventories { get; set; }
    public virtual ICollection<WorkOrder> WorkOrders { get; set; }
}
```

### **?? ProductInventory**
```csharp
[Table("ProductInventory", Schema = "Production")]
public class ProductInventory
{
    [Key, Column(Order = 0)]
    public int ProductID { get; set; }
    
    [Key, Column(Order = 1)]
    public short LocationID { get; set; }
    
    [Required, StringLength(10)]
    public string Shelf { get; set; }
    
    public byte Bin { get; set; }
    public short Quantity { get; set; } = 0;
    
    // Metadatos
    public Guid RowGuid { get; set; } = Guid.NewGuid();
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
    
    // Navegación
    public virtual Product Product { get; set; } = null!;
}
```

### **?? WorkOrder**
```csharp
[Table("WorkOrder", Schema = "Production")]
public class WorkOrder
{
    [Key]
    public int WorkOrderID { get; set; }
    
    [Required]
    public int ProductID { get; set; }
    
    [Required]
    public int OrderQty { get; set; }
    
    public short ScrappedQty { get; set; } = 0;
    
    [Required]
    public DateTime StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    [Required]
    public DateTime DueDate { get; set; }
    
    // Metadatos
    public Guid RowGuid { get; set; } = Guid.NewGuid();
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
    
    // Navegación
    public virtual Product Product { get; set; } = null!;
}
```

### **?? ProductSubcategory**
```csharp
[Table("ProductSubcategory", Schema = "Production")]
public class ProductSubcategory
{
    [Key]
    public int ProductSubcategoryID { get; set; }
    
    public int ProductCategoryID { get; set; }
    
    [Required, StringLength(50)]
    public string Name { get; set; }
    
    // Metadatos
    public Guid RowGuid { get; set; } = Guid.NewGuid();
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
    
    // Navegación
    public virtual ICollection<Product> Products { get; set; }
}
```

---

## **?? DTOs (Data Transfer Objects)**

### **?? DTOs de Productos**

#### **ProductDto** (Respuesta)
```csharp
public class ProductDto
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public string ProductNumber { get; set; }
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
    public List<ProductInventoryDto> Inventories { get; set; }
}
```

#### **CreateProductDto** (Entrada)
```csharp
public class CreateProductDto
{
    [Required(ErrorMessage = "El nombre del producto es requerido")]
    [StringLength(50)]
    public string Name { get; set; }
    
    [Required(ErrorMessage = "El número del producto es requerido")]
    [StringLength(25)]
    public string ProductNumber { get; set; }
    
    public bool MakeFlag { get; set; } = true;
    public bool FinishedGoodsFlag { get; set; } = true;
    
    [StringLength(15)]
    public string? Color { get; set; }
    
    [Range(1, short.MaxValue)]
    public short SafetyStockLevel { get; set; }
    
    [Range(1, short.MaxValue)]
    public short ReorderPoint { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal StandardCost { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal ListPrice { get; set; }
    
    [Required]
    public DateTime SellStartDate { get; set; }
    
    // ... otros campos opcionales
}
```

#### **UpdateProductDto** (Actualización)
```csharp
public class UpdateProductDto
{
    [StringLength(50)]
    public string? Name { get; set; }
    
    [StringLength(15)]
    public string? Color { get; set; }
    
    [Range(1, short.MaxValue)]
    public short? SafetyStockLevel { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? StandardCost { get; set; }
    
    // ... otros campos opcionales para actualización
}
```

### **?? DTOs de Inventario**

#### **ProductInventoryDto**
```csharp
public class ProductInventoryDto
{
    public int ProductID { get; set; }
    public short LocationID { get; set; }
    public string Shelf { get; set; }
    public byte Bin { get; set; }
    public short Quantity { get; set; }
    public string LocationName { get; set; }
}
```

#### **CreateProductInventoryDto**
```csharp
public class CreateProductInventoryDto
{
    [Required]
    public int ProductID { get; set; }
    
    [Required]
    public short LocationID { get; set; }
    
    [Required, StringLength(10)]
    public string Shelf { get; set; }
    
    [Range(0, 100)]
    public byte Bin { get; set; }
    
    [Range(0, short.MaxValue)]
    public short Quantity { get; set; }
}
```

### **?? DTOs de Órdenes de Trabajo**

#### **WorkOrderDto**
```csharp
public class WorkOrderDto
{
    public int WorkOrderID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public int OrderQty { get; set; }
    public int StockedQty { get; set; } // Calculado: OrderQty - ScrappedQty
    public short ScrappedQty { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime DueDate { get; set; }
}
```

#### **CreateWorkOrderDto**
```csharp
public class CreateWorkOrderDto
{
    [Required]
    public int ProductID { get; set; }
    
    [Range(1, int.MaxValue)]
    public int OrderQty { get; set; }
    
    [Range(0, short.MaxValue)]
    public short ScrappedQty { get; set; } = 0;
    
    [Required]
    public DateTime StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    [Required]
    public DateTime DueDate { get; set; }
}
```

### **?? DTOs de Reportes**

#### **LowInventoryReportDto**
```csharp
public class LowInventoryReportDto
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string ProductNumber { get; set; }
    public int TotalQuantity { get; set; }
    public short ReorderPoint { get; set; }
    public short SafetyStockLevel { get; set; }
}
```

#### **ProductSubcategoryDto**
```csharp
public class ProductSubcategoryDto
{
    public int ProductSubcategoryID { get; set; }
    public int ProductCategoryID { get; set; }
    public string Name { get; set; }
    public int ProductCount { get; set; } // Calculado
}
```

---

## **?? Lógica de Negocio Principal**

### **1. ??? Gestión de Productos**

#### **Reglas de Negocio:**
- **Unicidad**: El `ProductNumber` debe ser único en todo el sistema
- **Subcategorías**: Si se especifica una subcategoría, debe existir en el sistema
- **Fechas**: `SellStartDate` es obligatorio, `SellEndDate` opcional
- **Costos**: `StandardCost` y `ListPrice` deben ser ? 0
- **Stock**: `SafetyStockLevel` y `ReorderPoint` deben ser > 0

#### **Algoritmos Clave:**
```csharp
// Validación de producto único
var existingProduct = await _context.Products
    .FirstOrDefaultAsync(p => p.ProductNumber == createProductDto.ProductNumber);
if (existingProduct != null)
    return BadRequest($"Ya existe un producto con el número {createProductDto.ProductNumber}");

// Validación de subcategoría
if (createProductDto.ProductSubcategoryID.HasValue)
{
    var subcategory = await _context.ProductSubcategories
        .FindAsync(createProductDto.ProductSubcategoryID.Value);
    if (subcategory == null)
        return BadRequest($"La subcategoría con ID {createProductDto.ProductSubcategoryID} no existe");
}
```

### **2. ?? Gestión de Inventario**

#### **Reglas de Negocio:**
- **Clave Compuesta**: Combinación única de `ProductID` + `LocationID`
- **Producto Válido**: El producto debe existir antes de crear inventario
- **Cantidades**: `Quantity` puede ser 0 o positivo
- **Ubicación**: `Shelf` es requerido, `Bin` tiene rango 0-100

#### **Algoritmos Clave:**
```csharp
// Validación de producto existente
var product = await _context.Products.FindAsync(createInventoryDto.ProductID);
if (product == null)
    return BadRequest($"El producto con ID {createInventoryDto.ProductID} no existe");

// Validación de unicidad
var existingInventory = await _context.ProductInventories
    .FirstOrDefaultAsync(pi => pi.ProductID == createInventoryDto.ProductID && 
                              pi.LocationID == createInventoryDto.LocationID);
if (existingInventory != null)
    return BadRequest($"Ya existe inventario para el producto {createInventoryDto.ProductID} en la ubicación {createInventoryDto.LocationID}");
```

### **3. ?? Gestión de Órdenes de Trabajo**

#### **Reglas de Negocio:**
- **Producto Válido**: El producto debe existir
- **Fechas Coherentes**: 
  - `EndDate` ? `StartDate` (si se especifica)
  - `DueDate` ? `StartDate`
- **Cantidades**: `OrderQty` > 0, `ScrappedQty` ? 0
- **Cálculos**: `StockedQty` = `OrderQty` - `ScrappedQty`

#### **Algoritmos Clave:**
```csharp
// Validación de fechas
if (createWorkOrderDto.EndDate.HasValue && createWorkOrderDto.EndDate < createWorkOrderDto.StartDate)
    return BadRequest("La fecha de fin no puede ser anterior a la fecha de inicio");

if (createWorkOrderDto.DueDate < createWorkOrderDto.StartDate)
    return BadRequest("La fecha de vencimiento no puede ser anterior a la fecha de inicio");

// Cálculo de cantidad almacenada
StockedQty = wo.OrderQty - wo.ScrappedQty
```

### **4. ?? Lógica de Reportes**

#### **Reporte de Bajo Inventario:**
```csharp
// Query LINQ para productos con bajo inventario
var result = await _context.Products
    .Select(p => new
    {
        p.ProductID,
        p.Name,
        p.ProductNumber,
        p.ReorderPoint,
        p.SafetyStockLevel,
        TotalQuantity = p.ProductInventories.Sum(pi => pi.Quantity)
    })
    .Where(p => p.TotalQuantity <= 10) // Umbral de bajo inventario
    .OrderBy(p => p.TotalQuantity)     // Ordenar por criticidad
    .ToListAsync();
```

#### **Criterios de Bajo Inventario:**
- **Umbral**: Productos con cantidad total ? 10 unidades
- **Cálculo**: Suma de cantidades en todas las ubicaciones
- **Ordenamiento**: Por cantidad total ascendente (más críticos primero)

---

## **??? Manejo de Errores y Validaciones**

### **Tipos de Errores:**

| **Código HTTP** | **Escenario** | **Respuesta** |
|-----------------|---------------|---------------|
| `400 Bad Request` | Validación fallida | Mensaje descriptivo del error |
| `404 Not Found` | Recurso no encontrado | "Recurso con ID X no encontrado" |
| `500 Internal Server Error` | Error interno | "Error interno del servidor" |

### **Validaciones Implementadas:**

#### **A Nivel de Modelo (Data Annotations):**
```csharp
[Required(ErrorMessage = "El nombre del producto es requerido")]
[StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
public string Name { get; set; }

[Range(1, short.MaxValue, ErrorMessage = "El nivel de stock debe ser mayor a 0")]
public short SafetyStockLevel { get; set; }
```

#### **A Nivel de Controlador (Lógica de Negocio):**
```csharp
// Validación de integridad referencial
var product = await _context.Products.FindAsync(createInventoryDto.ProductID);
if (product == null)
    return BadRequest($"El producto con ID {createInventoryDto.ProductID} no existe");

// Validación de reglas de negocio
if (createWorkOrderDto.DueDate < createWorkOrderDto.StartDate)
    return BadRequest("La fecha de vencimiento no puede ser anterior a la fecha de inicio");
```

---

## **?? Logging y Auditoría**

### **Estrategia de Logging:**

#### **Niveles Implementados:**
- **Information**: Operaciones exitosas
- **Warning**: Recursos no encontrados
- **Error**: Excepciones y errores internos

#### **Ejemplos de Logs:**
```csharp
// Inicio de operación
_logger.LogInformation("Obteniendo lista de productos");

// Recurso no encontrado
_logger.LogWarning("Producto con ID {ProductId} no encontrado", id);

// Operación exitosa
_logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", product.ProductID);

// Error de excepción
_logger.LogError(ex, "Error al crear el producto");
```

### **Auditoría Automática:**
- **ModifiedDate**: Se actualiza automáticamente en todas las operaciones
- **RowGuid**: GUID único para cada registro
- **Metadatos**: Timestamp de creación y modificación

---

## **?? Consideraciones Técnicas**

### **Rendimiento:**
- **Eager Loading**: Se cargan subcategorías e inventarios con `.Include()`
- **Proyección**: Se usan `.Select()` para optimizar queries
- **Async/Await**: Todas las operaciones de BD son asíncronas

### **Transacciones:**
- **Entity Framework**: Manejo automático de transacciones por operación
- **SaveChanges**: Commit automático al final de cada operación

### **Escalabilidad:**
- **Paginación**: Recomendado implementar en endpoints de listado
- **Caché**: Considerar para subcategorías (datos relativamente estáticos)
- **Índices**: Asegurar índices en `ProductNumber` para búsquedas rápidas

### **Seguridad:**
- **Validación de Entrada**: Data Annotations + validación manual
- **SQL Injection**: Protegido por Entity Framework y LINQ
- **Autorización**: Preparado para implementar atributos `[Authorize]`

---

## **?? Dependencias y Referencias**

### **Paquetes NuGet:**
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
```

### **Namespaces Utilizados:**
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.Produccion;
using System.ComponentModel.DataAnnotations;
```

---

## **?? Casos de Uso Principales**

### **1. Crear Nuevo Producto**
```
Usuario ? POST /api/Produccion/products
       ? Validar datos de entrada
       ? Verificar número de producto único
       ? Validar subcategoría (si existe)
       ? Crear producto en BD
       ? Retornar producto creado
```

### **2. Gestionar Inventario**
```
Usuario ? POST /api/Produccion/product-inventory
       ? Validar producto existente
       ? Verificar ubicación única
       ? Crear registro de inventario
       ? Retornar inventario creado
```

### **3. Generar Orden de Trabajo**
```
Usuario ? POST /api/Produccion/work-orders
       ? Validar producto existente
       ? Validar fechas coherentes
       ? Crear orden de trabajo
       ? Retornar orden creada
```

### **4. Reporte de Bajo Inventario**
```
Usuario ? GET /api/Produccion/reports/low-inventory
       ? Calcular inventario total por producto
       ? Filtrar productos con cantidad ? 10
       ? Ordenar por criticidad
       ? Retornar reporte
```

---

## **?? Checklist de Implementación**

### **? Implementado:**
- [x] CRUD completo de productos
- [x] CRUD completo de inventario
- [x] CRUD completo de órdenes de trabajo
- [x] Validaciones de entrada
- [x] Manejo de errores
- [x] Logging comprehensivo
- [x] DTOs con validaciones
- [x] Reporte de bajo inventario
- [x] Gestión de subcategorías

### **?? Mejoras Futuras:**
- [ ] Paginación en endpoints de listado
- [ ] Filtros y búsqueda avanzada
- [ ] Versionado de API
- [ ] Caché para datos estáticos
- [ ] Autorización y autenticación
- [ ] Documentación OpenAPI/Swagger
- [ ] Pruebas de integración
- [ ] Métricas y monitoreo

---

**?? Última Actualización:** Diciembre 2024  
**????? Autor:** Equipo de Desarrollo AdventureWorks Enterprise  
**?? Contacto:** desarrollo@adventureworks.com