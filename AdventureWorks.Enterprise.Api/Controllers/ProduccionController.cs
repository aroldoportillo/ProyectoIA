using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.Produccion;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProduccionController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<ProduccionController> _logger;

        public ProduccionController(AdventureWorksDbContext context, ILogger<ProduccionController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Produccion/products
        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de productos");

                var products = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Include(p => p.ProductInventories)
                    .Select(p => new ProductDto
                    {
                        ProductID = p.ProductID,
                        Name = p.Name,
                        ProductNumber = p.ProductNumber,
                        MakeFlag = p.MakeFlag,
                        FinishedGoodsFlag = p.FinishedGoodsFlag,
                        Color = p.Color,
                        SafetyStockLevel = p.SafetyStockLevel,
                        ReorderPoint = p.ReorderPoint,
                        StandardCost = p.StandardCost,
                        ListPrice = p.ListPrice,
                        Size = p.Size,
                        Weight = p.Weight,
                        DaysToManufacture = p.DaysToManufacture,
                        ProductLine = p.ProductLine,
                        Class = p.Class,
                        Style = p.Style,
                        ProductSubcategoryID = p.ProductSubcategoryID,
                        SubcategoryName = p.ProductSubcategory != null ? p.ProductSubcategory.Name : null,
                        SellStartDate = p.SellStartDate,
                        SellEndDate = p.SellEndDate,
                        Inventories = p.ProductInventories.Select(pi => new ProductInventoryDto
                        {
                            ProductID = pi.ProductID,
                            LocationID = pi.LocationID,
                            Shelf = pi.Shelf,
                            Bin = pi.Bin,
                            Quantity = pi.Quantity,
                            LocationName = $"Location {pi.LocationID}"
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de productos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Produccion/products/{id}
        [HttpGet("products/{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo producto con ID: {ProductId}", id);

                var product = await _context.Products
                    .Include(p => p.ProductSubcategory)
                    .Include(p => p.ProductInventories)
                    .Where(p => p.ProductID == id)
                    .Select(p => new ProductDto
                    {
                        ProductID = p.ProductID,
                        Name = p.Name,
                        ProductNumber = p.ProductNumber,
                        MakeFlag = p.MakeFlag,
                        FinishedGoodsFlag = p.FinishedGoodsFlag,
                        Color = p.Color,
                        SafetyStockLevel = p.SafetyStockLevel,
                        ReorderPoint = p.ReorderPoint,
                        StandardCost = p.StandardCost,
                        ListPrice = p.ListPrice,
                        Size = p.Size,
                        Weight = p.Weight,
                        DaysToManufacture = p.DaysToManufacture,
                        ProductLine = p.ProductLine,
                        Class = p.Class,
                        Style = p.Style,
                        ProductSubcategoryID = p.ProductSubcategoryID,
                        SubcategoryName = p.ProductSubcategory != null ? p.ProductSubcategory.Name : null,
                        SellStartDate = p.SellStartDate,
                        SellEndDate = p.SellEndDate,
                        Inventories = p.ProductInventories.Select(pi => new ProductInventoryDto
                        {
                            ProductID = pi.ProductID,
                            LocationID = pi.LocationID,
                            Shelf = pi.Shelf,
                            Bin = pi.Bin,
                            Quantity = pi.Quantity,
                            LocationName = $"Location {pi.LocationID}"
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado", id);
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Produccion/products
        [HttpPost("products")]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createProductDto)
        {
            try
            {
                _logger.LogInformation("Creando nuevo producto");

                // Validar subcategoría si se proporciona
                if (createProductDto.ProductSubcategoryID.HasValue)
                {
                    var subcategory = await _context.ProductSubcategories.FindAsync(createProductDto.ProductSubcategoryID.Value);
                    if (subcategory == null)
                    {
                        return BadRequest($"La subcategoría con ID {createProductDto.ProductSubcategoryID} no existe");
                    }
                }

                // Validar que el número de producto sea único
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductNumber == createProductDto.ProductNumber);
                if (existingProduct != null)
                {
                    return BadRequest($"Ya existe un producto con el número {createProductDto.ProductNumber}");
                }

                // Crear producto
                var product = new Product
                {
                    Name = createProductDto.Name,
                    ProductNumber = createProductDto.ProductNumber,
                    MakeFlag = createProductDto.MakeFlag,
                    FinishedGoodsFlag = createProductDto.FinishedGoodsFlag,
                    Color = createProductDto.Color,
                    SafetyStockLevel = createProductDto.SafetyStockLevel,
                    ReorderPoint = createProductDto.ReorderPoint,
                    StandardCost = createProductDto.StandardCost,
                    ListPrice = createProductDto.ListPrice,
                    Size = createProductDto.Size,
                    Weight = createProductDto.Weight,
                    DaysToManufacture = createProductDto.DaysToManufacture,
                    ProductLine = createProductDto.ProductLine,
                    Class = createProductDto.Class,
                    Style = createProductDto.Style,
                    ProductSubcategoryID = createProductDto.ProductSubcategoryID,
                    SellStartDate = createProductDto.SellStartDate,
                    SellEndDate = createProductDto.SellEndDate
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                // Obtener el producto creado con todos los datos
                var result = await GetProduct(product.ProductID);
                if (result.Result is OkObjectResult okResult)
                {
                    _logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", product.ProductID);
                    return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, okResult.Value);
                }

                return StatusCode(500, "Error al crear el producto");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el producto");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/Produccion/products/{id}
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
        {
            try
            {
                _logger.LogInformation("Actualizando producto con ID: {ProductId}", id);

                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar", id);
                    return NotFound($"Producto con ID {id} no encontrado");
                }

                // Validar subcategoría si se proporciona
                if (updateProductDto.ProductSubcategoryID.HasValue)
                {
                    var subcategory = await _context.ProductSubcategories.FindAsync(updateProductDto.ProductSubcategoryID.Value);
                    if (subcategory == null)
                    {
                        return BadRequest($"La subcategoría con ID {updateProductDto.ProductSubcategoryID} no existe");
                    }
                    product.ProductSubcategoryID = updateProductDto.ProductSubcategoryID.Value;
                }

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrEmpty(updateProductDto.Name))
                    product.Name = updateProductDto.Name;

                if (!string.IsNullOrEmpty(updateProductDto.Color))
                    product.Color = updateProductDto.Color;

                if (updateProductDto.SafetyStockLevel.HasValue)
                    product.SafetyStockLevel = updateProductDto.SafetyStockLevel.Value;

                if (updateProductDto.ReorderPoint.HasValue)
                    product.ReorderPoint = updateProductDto.ReorderPoint.Value;

                if (updateProductDto.StandardCost.HasValue)
                    product.StandardCost = updateProductDto.StandardCost.Value;

                if (updateProductDto.ListPrice.HasValue)
                    product.ListPrice = updateProductDto.ListPrice.Value;

                if (!string.IsNullOrEmpty(updateProductDto.Size))
                    product.Size = updateProductDto.Size;

                if (updateProductDto.Weight.HasValue)
                    product.Weight = updateProductDto.Weight.Value;

                if (updateProductDto.DaysToManufacture.HasValue)
                    product.DaysToManufacture = updateProductDto.DaysToManufacture.Value;

                if (updateProductDto.SellEndDate.HasValue)
                    product.SellEndDate = updateProductDto.SellEndDate;

                product.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Producto con ID {ProductId} actualizado exitosamente", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Produccion/product-inventory
        [HttpGet("product-inventory")]
        public async Task<ActionResult<IEnumerable<ProductInventoryDto>>> GetProductInventory()
        {
            try
            {
                _logger.LogInformation("Obteniendo inventario de productos");

                var inventory = await _context.ProductInventories
                    .Include(pi => pi.Product)
                    .Select(pi => new ProductInventoryDto
                    {
                        ProductID = pi.ProductID,
                        LocationID = pi.LocationID,
                        Shelf = pi.Shelf,
                        Bin = pi.Bin,
                        Quantity = pi.Quantity,
                        LocationName = $"Location {pi.LocationID}"
                    })
                    .ToListAsync();

                return Ok(inventory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el inventario de productos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Produccion/product-inventory
        [HttpPost("product-inventory")]
        public async Task<ActionResult<ProductInventoryDto>> CreateProductInventory(CreateProductInventoryDto createInventoryDto)
        {
            try
            {
                _logger.LogInformation("Creando nuevo inventario de producto");

                // Validar que el producto existe
                var product = await _context.Products.FindAsync(createInventoryDto.ProductID);
                if (product == null)
                {
                    return BadRequest($"El producto con ID {createInventoryDto.ProductID} no existe");
                }

                // Validar que no existe ya inventario para esa combinación
                var existingInventory = await _context.ProductInventories
                    .FirstOrDefaultAsync(pi => pi.ProductID == createInventoryDto.ProductID && 
                                             pi.LocationID == createInventoryDto.LocationID);
                if (existingInventory != null)
                {
                    return BadRequest($"Ya existe inventario para el producto {createInventoryDto.ProductID} en la ubicación {createInventoryDto.LocationID}");
                }

                var inventory = new ProductInventory
                {
                    ProductID = createInventoryDto.ProductID,
                    LocationID = createInventoryDto.LocationID,
                    Shelf = createInventoryDto.Shelf,
                    Bin = createInventoryDto.Bin,
                    Quantity = createInventoryDto.Quantity
                };

                _context.ProductInventories.Add(inventory);
                await _context.SaveChangesAsync();

                var result = new ProductInventoryDto
                {
                    ProductID = inventory.ProductID,
                    LocationID = inventory.LocationID,
                    Shelf = inventory.Shelf,
                    Bin = inventory.Bin,
                    Quantity = inventory.Quantity,
                    LocationName = $"Location {inventory.LocationID}"
                };

                _logger.LogInformation("Inventario creado exitosamente para producto {ProductId} en ubicación {LocationId}", 
                    inventory.ProductID, inventory.LocationID);
                return CreatedAtAction(nameof(GetProductInventory), result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el inventario de producto");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/Produccion/product-inventory/{productId}/{locationId}
        [HttpPut("product-inventory/{productId}/{locationId}")]
        public async Task<IActionResult> UpdateProductInventory(int productId, short locationId, UpdateProductInventoryDto updateInventoryDto)
        {
            try
            {
                _logger.LogInformation("Actualizando inventario de producto {ProductId} en ubicación {LocationId}", productId, locationId);

                var inventory = await _context.ProductInventories
                    .FirstOrDefaultAsync(pi => pi.ProductID == productId && pi.LocationID == locationId);

                if (inventory == null)
                {
                    _logger.LogWarning("Inventario no encontrado para producto {ProductId} en ubicación {LocationId}", productId, locationId);
                    return NotFound($"Inventario no encontrado para producto {productId} en ubicación {locationId}");
                }

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrEmpty(updateInventoryDto.Shelf))
                    inventory.Shelf = updateInventoryDto.Shelf;

                if (updateInventoryDto.Bin.HasValue)
                    inventory.Bin = updateInventoryDto.Bin.Value;

                if (updateInventoryDto.Quantity.HasValue)
                    inventory.Quantity = updateInventoryDto.Quantity.Value;

                inventory.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Inventario actualizado exitosamente para producto {ProductId} en ubicación {LocationId}", productId, locationId);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el inventario de producto {ProductId} en ubicación {LocationId}", productId, locationId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Produccion/work-orders
        [HttpGet("work-orders")]
        public async Task<ActionResult<IEnumerable<WorkOrderDto>>> GetWorkOrders()
        {
            try
            {
                _logger.LogInformation("Obteniendo órdenes de trabajo");

                var workOrders = await _context.WorkOrders
                    .Include(wo => wo.Product)
                    .Select(wo => new WorkOrderDto
                    {
                        WorkOrderID = wo.WorkOrderID,
                        ProductID = wo.ProductID,
                        ProductName = wo.Product.Name,
                        OrderQty = wo.OrderQty,
                        StockedQty = wo.OrderQty - wo.ScrappedQty,
                        ScrappedQty = wo.ScrappedQty,
                        StartDate = wo.StartDate,
                        EndDate = wo.EndDate,
                        DueDate = wo.DueDate
                    })
                    .ToListAsync();

                return Ok(workOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las órdenes de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Produccion/work-orders
        [HttpPost("work-orders")]
        public async Task<ActionResult<WorkOrderDto>> CreateWorkOrder(CreateWorkOrderDto createWorkOrderDto)
        {
            try
            {
                _logger.LogInformation("Creando nueva orden de trabajo");

                // Validar que el producto existe
                var product = await _context.Products.FindAsync(createWorkOrderDto.ProductID);
                if (product == null)
                {
                    return BadRequest($"El producto con ID {createWorkOrderDto.ProductID} no existe");
                }

                // Validar fechas
                if (createWorkOrderDto.EndDate.HasValue && createWorkOrderDto.EndDate < createWorkOrderDto.StartDate)
                {
                    return BadRequest("La fecha de fin no puede ser anterior a la fecha de inicio");
                }

                if (createWorkOrderDto.DueDate < createWorkOrderDto.StartDate)
                {
                    return BadRequest("La fecha de vencimiento no puede ser anterior a la fecha de inicio");
                }

                var workOrder = new WorkOrder
                {
                    ProductID = createWorkOrderDto.ProductID,
                    OrderQty = createWorkOrderDto.OrderQty,
                    ScrappedQty = createWorkOrderDto.ScrappedQty,
                    StartDate = createWorkOrderDto.StartDate,
                    EndDate = createWorkOrderDto.EndDate,
                    DueDate = createWorkOrderDto.DueDate
                };

                _context.WorkOrders.Add(workOrder);
                await _context.SaveChangesAsync();

                var result = new WorkOrderDto
                {
                    WorkOrderID = workOrder.WorkOrderID,
                    ProductID = workOrder.ProductID,
                    ProductName = product.Name,
                    OrderQty = workOrder.OrderQty,
                    StockedQty = workOrder.OrderQty - workOrder.ScrappedQty,
                    ScrappedQty = workOrder.ScrappedQty,
                    StartDate = workOrder.StartDate,
                    EndDate = workOrder.EndDate,
                    DueDate = workOrder.DueDate
                };

                _logger.LogInformation("Orden de trabajo creada exitosamente con ID: {WorkOrderId}", workOrder.WorkOrderID);
                return CreatedAtAction(nameof(GetWorkOrders), result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la orden de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/Produccion/work-orders/{id}
        [HttpPut("work-orders/{id}")]
        public async Task<IActionResult> UpdateWorkOrder(int id, UpdateWorkOrderDto updateWorkOrderDto)
        {
            try
            {
                _logger.LogInformation("Actualizando orden de trabajo con ID: {WorkOrderId}", id);

                var workOrder = await _context.WorkOrders.FindAsync(id);
                if (workOrder == null)
                {
                    _logger.LogWarning("Orden de trabajo con ID {WorkOrderId} no encontrada para actualizar", id);
                    return NotFound($"Orden de trabajo con ID {id} no encontrada");
                }

                // Actualizar campos si se proporcionan
                if (updateWorkOrderDto.OrderQty.HasValue)
                    workOrder.OrderQty = updateWorkOrderDto.OrderQty.Value;

                if (updateWorkOrderDto.ScrappedQty.HasValue)
                    workOrder.ScrappedQty = updateWorkOrderDto.ScrappedQty.Value;

                if (updateWorkOrderDto.EndDate.HasValue)
                    workOrder.EndDate = updateWorkOrderDto.EndDate;

                if (updateWorkOrderDto.DueDate.HasValue)
                    workOrder.DueDate = updateWorkOrderDto.DueDate.Value;

                workOrder.ModifiedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Orden de trabajo con ID {WorkOrderId} actualizada exitosamente", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la orden de trabajo con ID: {WorkOrderId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Produccion/product-subcategories
        [HttpGet("product-subcategories")]
        public async Task<ActionResult<IEnumerable<ProductSubcategoryDto>>> GetProductSubcategories()
        {
            try
            {
                _logger.LogInformation("Obteniendo subcategorías de productos");

                var subcategories = await _context.ProductSubcategories
                    .Select(ps => new ProductSubcategoryDto
                    {
                        ProductSubcategoryID = ps.ProductSubcategoryID,
                        ProductCategoryID = ps.ProductCategoryID,
                        Name = ps.Name,
                        ProductCount = ps.Products.Count
                    })
                    .ToListAsync();

                return Ok(subcategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las subcategorías de productos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Produccion/reports/low-inventory
        [HttpGet("reports/low-inventory")]
        public async Task<ActionResult<IEnumerable<LowInventoryReportDto>>> GetLowInventoryProducts()
        {
            try
            {
                _logger.LogInformation("Generando reporte de productos con bajo inventario");

                // Crear consulta LINQ para productos con bajo inventario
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
                    .Where(p => p.TotalQuantity <= 10) // Productos con cantidad menor o igual a 10
                    .OrderBy(p => p.TotalQuantity)
                    .Select(p => new LowInventoryReportDto
                    {
                        ProductID = p.ProductID,
                        ProductName = p.Name,
                        ProductNumber = p.ProductNumber,
                        TotalQuantity = p.TotalQuantity,
                        ReorderPoint = p.ReorderPoint,
                        SafetyStockLevel = p.SafetyStockLevel
                    })
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar el reporte de productos con bajo inventario");
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}