using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.Ventas;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<VentasController> _logger;

        public VentasController(AdventureWorksDbContext context, ILogger<VentasController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Ventas/sales-orders
        [HttpGet("sales-orders")]
        public async Task<ActionResult<IEnumerable<SalesOrderDto>>> GetSalesOrders()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de órdenes de venta");

                var salesOrders = await _context.SalesOrderHeaders
                    .Include(so => so.Customer)
                    .Include(so => so.SalesPerson)
                        .ThenInclude(sp => sp.Employee)
                    .Include(so => so.SalesOrderDetails)
                        .ThenInclude(sod => sod.Product)
                    .Select(so => new SalesOrderDto
                    {
                        SalesOrderID = so.SalesOrderID,
                        SalesOrderNumber = $"SO{so.SalesOrderID:D8}", // Generar número de orden
                        OrderDate = so.OrderDate,
                        DueDate = so.DueDate,
                        ShipDate = so.ShipDate,
                        Status = so.Status,
                        PurchaseOrderNumber = so.PurchaseOrderNumber,
                        CustomerID = so.CustomerID,
                        CustomerName = so.Customer != null ? $"Customer {so.Customer.CustomerID}" : "",
                        SalesPersonID = so.SalesPersonID,
                        SalesPersonName = so.SalesPerson != null ? $"Sales Person {so.SalesPerson.BusinessEntityID}" : null,
                        SubTotal = so.SubTotal,
                        TaxAmt = so.TaxAmt,
                        Freight = so.Freight,
                        TotalDue = so.SubTotal + so.TaxAmt + so.Freight,
                        Comment = so.Comment,
                        Details = so.SalesOrderDetails.Select(sod => new SalesOrderDetailDto
                        {
                            SalesOrderDetailID = sod.SalesOrderDetailID,
                            ProductID = sod.ProductID,
                            ProductName = sod.Product.Name,
                            OrderQty = sod.OrderQty,
                            UnitPrice = sod.UnitPrice,
                            UnitPriceDiscount = sod.UnitPriceDiscount,
                            LineTotal = sod.UnitPrice * (1 - sod.UnitPriceDiscount) * sod.OrderQty
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(salesOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de órdenes de venta");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Ventas/sales-orders/{id}
        [HttpGet("sales-orders/{id}")]
        public async Task<ActionResult<SalesOrderDto>> GetSalesOrder(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo orden de venta con ID: {SalesOrderId}", id);

                var salesOrder = await _context.SalesOrderHeaders
                    .Include(so => so.Customer)
                    .Include(so => so.SalesPerson)
                        .ThenInclude(sp => sp.Employee)
                    .Include(so => so.SalesOrderDetails)
                        .ThenInclude(sod => sod.Product)
                    .Where(so => so.SalesOrderID == id)
                    .Select(so => new SalesOrderDto
                    {
                        SalesOrderID = so.SalesOrderID,
                        SalesOrderNumber = $"SO{so.SalesOrderID:D8}", // Generar número de orden
                        OrderDate = so.OrderDate,
                        DueDate = so.DueDate,
                        ShipDate = so.ShipDate,
                        Status = so.Status,
                        PurchaseOrderNumber = so.PurchaseOrderNumber,
                        CustomerID = so.CustomerID,
                        CustomerName = so.Customer != null ? $"Customer {so.Customer.CustomerID}" : "",
                        SalesPersonID = so.SalesPersonID,
                        SalesPersonName = so.SalesPerson != null ? $"Sales Person {so.SalesPerson.BusinessEntityID}" : null,
                        SubTotal = so.SubTotal,
                        TaxAmt = so.TaxAmt,
                        Freight = so.Freight,
                        TotalDue = so.SubTotal + so.TaxAmt + so.Freight,
                        Comment = so.Comment,
                        Details = so.SalesOrderDetails.Select(sod => new SalesOrderDetailDto
                        {
                            SalesOrderDetailID = sod.SalesOrderDetailID,
                            ProductID = sod.ProductID,
                            ProductName = sod.Product.Name,
                            OrderQty = sod.OrderQty,
                            UnitPrice = sod.UnitPrice,
                            UnitPriceDiscount = sod.UnitPriceDiscount,
                            LineTotal = sod.UnitPrice * (1 - sod.UnitPriceDiscount) * sod.OrderQty
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (salesOrder == null)
                {
                    _logger.LogWarning("Orden de venta con ID {SalesOrderId} no encontrada", id);
                    return NotFound($"Orden de venta con ID {id} no encontrada");
                }

                return Ok(salesOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la orden de venta con ID: {SalesOrderId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/Ventas/sales-orders
        [HttpPost("sales-orders")]
        public async Task<ActionResult<SalesOrderDto>> CreateSalesOrder(CreateSalesOrderDto createSalesOrderDto)
        {
            try
            {
                _logger.LogInformation("Creando nueva orden de venta");

                // Validar que el cliente existe
                var customer = await _context.Customers.FindAsync(createSalesOrderDto.CustomerID);
                if (customer == null)
                {
                    return BadRequest($"El cliente con ID {createSalesOrderDto.CustomerID} no existe");
                }

                // Validar vendedor si se proporciona
                SalesPerson? salesPerson = null;
                if (createSalesOrderDto.SalesPersonID.HasValue)
                {
                    salesPerson = await _context.SalesPersons.FindAsync(createSalesOrderDto.SalesPersonID.Value);
                    if (salesPerson == null)
                    {
                        return BadRequest($"El vendedor con ID {createSalesOrderDto.SalesPersonID} no existe");
                    }
                }

                // Validar productos
                foreach (var detail in createSalesOrderDto.Details)
                {
                    var product = await _context.Products.FindAsync(detail.ProductID);
                    if (product == null)
                    {
                        return BadRequest($"El producto con ID {detail.ProductID} no existe");
                    }
                }

                // Calcular subtotal
                decimal subTotal = 0;
                foreach (var detail in createSalesOrderDto.Details)
                {
                    var lineTotal = detail.UnitPrice * (1 - detail.UnitPriceDiscount) * detail.OrderQty;
                    subTotal += lineTotal;
                }

                // Crear orden de venta
                var salesOrder = new SalesOrderHeader
                {
                    OrderDate = DateTime.Now,
                    DueDate = createSalesOrderDto.DueDate,
                    ShipDate = createSalesOrderDto.ShipDate,
                    Status = createSalesOrderDto.Status,
                    PurchaseOrderNumber = createSalesOrderDto.PurchaseOrderNumber,
                    CustomerID = createSalesOrderDto.CustomerID,
                    SalesPersonID = createSalesOrderDto.SalesPersonID,
                    BillToAddressID = createSalesOrderDto.BillToAddressID,
                    ShipToAddressID = createSalesOrderDto.ShipToAddressID,
                    ShipMethodID = createSalesOrderDto.ShipMethodID,
                    SubTotal = subTotal,
                    TaxAmt = createSalesOrderDto.TaxAmt,
                    Freight = createSalesOrderDto.Freight,
                    Comment = createSalesOrderDto.Comment
                };

                _context.SalesOrderHeaders.Add(salesOrder);
                await _context.SaveChangesAsync();

                // Crear detalles
                foreach (var detail in createSalesOrderDto.Details)
                {
                    var salesOrderDetail = new SalesOrderDetail
                    {
                        SalesOrderID = salesOrder.SalesOrderID,
                        ProductID = detail.ProductID,
                        OrderQty = detail.OrderQty,
                        UnitPrice = detail.UnitPrice,
                        UnitPriceDiscount = detail.UnitPriceDiscount,
                        SpecialOfferID = detail.SpecialOfferID
                    };

                    _context.SalesOrderDetails.Add(salesOrderDetail);
                }

                await _context.SaveChangesAsync();

                // Obtener la orden creada con todos los datos
                var result = await GetSalesOrder(salesOrder.SalesOrderID);
                if (result.Result is OkObjectResult okResult)
                {
                    _logger.LogInformation("Orden de venta creada exitosamente con ID: {SalesOrderId}", salesOrder.SalesOrderID);
                    return CreatedAtAction(nameof(GetSalesOrder), new { id = salesOrder.SalesOrderID }, okResult.Value);
                }

                return StatusCode(500, "Error al crear la orden de venta");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la orden de venta");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/Ventas/sales-orders/{id}
        [HttpPut("sales-orders/{id}")]
        public async Task<IActionResult> UpdateSalesOrder(int id, UpdateSalesOrderDto updateSalesOrderDto)
        {
            try
            {
                _logger.LogInformation("Actualizando orden de venta con ID: {SalesOrderId}", id);

                var salesOrder = await _context.SalesOrderHeaders
                    .Include(so => so.SalesOrderDetails)
                    .FirstOrDefaultAsync(so => so.SalesOrderID == id);

                if (salesOrder == null)
                {
                    _logger.LogWarning("Orden de venta con ID {SalesOrderId} no encontrada para actualizar", id);
                    return NotFound($"Orden de venta con ID {id} no encontrada");
                }

                // Actualizar campos básicos
                if (updateSalesOrderDto.DueDate.HasValue)
                    salesOrder.DueDate = updateSalesOrderDto.DueDate.Value;

                if (updateSalesOrderDto.ShipDate.HasValue)
                    salesOrder.ShipDate = updateSalesOrderDto.ShipDate;

                if (updateSalesOrderDto.Status.HasValue)
                    salesOrder.Status = updateSalesOrderDto.Status.Value;

                if (!string.IsNullOrEmpty(updateSalesOrderDto.PurchaseOrderNumber))
                    salesOrder.PurchaseOrderNumber = updateSalesOrderDto.PurchaseOrderNumber;

                if (updateSalesOrderDto.SalesPersonID.HasValue)
                {
                    var salesPerson = await _context.SalesPersons.FindAsync(updateSalesOrderDto.SalesPersonID.Value);
                    if (salesPerson == null)
                    {
                        return BadRequest($"El vendedor con ID {updateSalesOrderDto.SalesPersonID} no existe");
                    }
                    salesOrder.SalesPersonID = updateSalesOrderDto.SalesPersonID;
                }

                if (updateSalesOrderDto.TaxAmt.HasValue)
                    salesOrder.TaxAmt = updateSalesOrderDto.TaxAmt.Value;

                if (updateSalesOrderDto.Freight.HasValue)
                    salesOrder.Freight = updateSalesOrderDto.Freight.Value;

                if (!string.IsNullOrEmpty(updateSalesOrderDto.Comment))
                    salesOrder.Comment = updateSalesOrderDto.Comment;

                salesOrder.ModifiedDate = DateTime.Now;

                // Actualizar detalles si se proporcionan
                if (updateSalesOrderDto.Details != null)
                {
                    // Eliminar detalles existentes
                    _context.SalesOrderDetails.RemoveRange(salesOrder.SalesOrderDetails);

                    decimal subTotal = 0;
                    // Agregar nuevos detalles
                    foreach (var detail in updateSalesOrderDto.Details)
                    {
                        if (detail.ProductID.HasValue && detail.OrderQty.HasValue && detail.UnitPrice.HasValue)
                        {
                            var product = await _context.Products.FindAsync(detail.ProductID.Value);
                            if (product == null)
                            {
                                return BadRequest($"El producto con ID {detail.ProductID} no existe");
                            }

                            var salesOrderDetail = new SalesOrderDetail
                            {
                                SalesOrderID = salesOrder.SalesOrderID,
                                ProductID = detail.ProductID.Value,
                                OrderQty = detail.OrderQty.Value,
                                UnitPrice = detail.UnitPrice.Value,
                                UnitPriceDiscount = detail.UnitPriceDiscount ?? 0,
                                SpecialOfferID = 1 // Default special offer
                            };

                            _context.SalesOrderDetails.Add(salesOrderDetail);

                            var lineTotal = detail.UnitPrice.Value * (1 - (detail.UnitPriceDiscount ?? 0)) * detail.OrderQty.Value;
                            subTotal += lineTotal;
                        }
                    }

                    salesOrder.SubTotal = subTotal;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Orden de venta con ID {SalesOrderId} actualizada exitosamente", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la orden de venta con ID: {SalesOrderId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Ventas/customers
        [HttpGet("customers")]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de clientes");

                var customers = await _context.Customers
                    .Take(50) // Limitar a los primeros 50 para mejor rendimiento
                    .Select(c => new CustomerDto
                    {
                        CustomerID = c.CustomerID,
                        PersonID = c.PersonID,
                        StoreID = c.StoreID,
                        CustomerNumber = $"CU{c.CustomerID:D8}",
                        CompanyName = c.StoreID.HasValue ? $"Store {c.StoreID}" : "Individual",
                        FirstName = "Customer",
                        LastName = c.CustomerID.ToString(),
                        FullName = c.PersonID.HasValue ? 
                            $"Individual Customer {c.CustomerID}" : 
                            $"Store Customer {c.CustomerID}",
                        EmailAddress = $"customer{c.CustomerID}@adventureworks.com",
                        Phone = $"555-{c.CustomerID:D4}"
                    })
                    .ToListAsync();

                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de clientes");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Ventas/sales-persons
        [HttpGet("sales-persons")]
        public async Task<ActionResult<IEnumerable<SalesPersonDto>>> GetSalesPersons()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de vendedores");

                var salesPersons = await _context.SalesPersons
                    .Include(sp => sp.Employee)
                    .Where(sp => sp.Employee.CurrentFlag) // Solo empleados activos
                    .Select(sp => new SalesPersonDto
                    {
                        BusinessEntityID = sp.BusinessEntityID,
                        SalesQuota = sp.SalesQuota,
                        Bonus = sp.Bonus,
                        CommissionPct = sp.CommissionPct,
                        SalesYTD = sp.SalesYTD,
                        SalesLastYear = sp.SalesLastYear,
                        EmployeeName = sp.Employee.LoginID, // Usar LoginID como nombre
                        JobTitle = sp.Employee.JobTitle
                    })
                    .ToListAsync();

                return Ok(salesPersons);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de vendedores");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/Ventas/reports/top-products
        [HttpGet("reports/top-products")]
        public async Task<ActionResult<IEnumerable<TopProductReportDto>>> GetTopProducts()
        {
            try
            {
                _logger.LogInformation("Generando reporte de top 10 productos más vendidos");

                var result = await _context.SalesOrderDetails
                    .Include(sod => sod.Product)
                    .Include(sod => sod.SalesOrderHeader)
                    .Where(sod => sod.SalesOrderHeader.Status == 5 || sod.SalesOrderHeader.Status == 6) // Solo órdenes completadas o enviadas
                    .GroupBy(sod => new { sod.Product.ProductID, sod.Product.Name, sod.Product.ProductNumber })
                    .Select(g => new TopProductReportDto
                    {
                        ProductID = g.Key.ProductID,
                        ProductName = g.Key.Name,
                        ProductNumber = g.Key.ProductNumber,
                        TotalQuantitySold = g.Sum(sod => sod.OrderQty),
                        TotalRevenue = g.Sum(sod => sod.OrderQty * sod.UnitPrice * (1 - sod.UnitPriceDiscount))
                    })
                    .OrderByDescending(p => p.TotalQuantitySold)
                    .Take(10)
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar el reporte de top productos");
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}