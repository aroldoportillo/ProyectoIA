using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Models;
using AdventureWorks.Enterprise.Api.DTOs.RecursosHumanos;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecursosHumanosController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;
        private readonly ILogger<RecursosHumanosController> _logger;

        public RecursosHumanosController(AdventureWorksDbContext context, ILogger<RecursosHumanosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/RecursosHumanos/employees
        [HttpGet("employees")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de empleados");

                var employees = await _context.Employees
                    .Select(e => new EmployeeDto
                    {
                        BusinessEntityID = e.BusinessEntityID,
                        NationalIDNumber = e.NationalIDNumber,
                        LoginID = e.LoginID,
                        JobTitle = e.JobTitle,
                        BirthDate = e.BirthDate,
                        MaritalStatus = e.MaritalStatus,
                        Gender = e.Gender,
                        HireDate = e.HireDate,
                        SalariedFlag = e.SalariedFlag,
                        VacationHours = e.VacationHours,
                        SickLeaveHours = e.SickLeaveHours,
                        CurrentFlag = e.CurrentFlag,
                        CurrentDepartment = e.EmployeeDepartmentHistories
                            .Where(edh => edh.EndDate == null)
                            .Select(edh => edh.Department.Name)
                            .FirstOrDefault(),
                        CurrentDepartmentId = e.EmployeeDepartmentHistories
                            .Where(edh => edh.EndDate == null)
                            .Select(edh => edh.DepartmentID)
                            .FirstOrDefault()
                    })
                    .ToListAsync();

                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de empleados");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/RecursosHumanos/employees/{id}
        [HttpGet("employees/{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            try
            {
                _logger.LogInformation("Obteniendo empleado con ID: {EmployeeId}", id);

                var employee = await _context.Employees
                    .Where(e => e.BusinessEntityID == id)
                    .Select(e => new EmployeeDto
                    {
                        BusinessEntityID = e.BusinessEntityID,
                        NationalIDNumber = e.NationalIDNumber,
                        LoginID = e.LoginID,
                        JobTitle = e.JobTitle,
                        BirthDate = e.BirthDate,
                        MaritalStatus = e.MaritalStatus,
                        Gender = e.Gender,
                        HireDate = e.HireDate,
                        SalariedFlag = e.SalariedFlag,
                        VacationHours = e.VacationHours,
                        SickLeaveHours = e.SickLeaveHours,
                        CurrentFlag = e.CurrentFlag,
                        CurrentDepartment = e.EmployeeDepartmentHistories
                            .Where(edh => edh.EndDate == null)
                            .Select(edh => edh.Department.Name)
                            .FirstOrDefault(),
                        CurrentDepartmentId = e.EmployeeDepartmentHistories
                            .Where(edh => edh.EndDate == null)
                            .Select(edh => edh.DepartmentID)
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                if (employee == null)
                {
                    _logger.LogWarning("Empleado con ID {EmployeeId} no encontrado", id);
                    return NotFound($"Empleado con ID {id} no encontrado");
                }

                return Ok(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el empleado con ID: {EmployeeId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/RecursosHumanos/employees
        [HttpPost("employees")]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            try
            {
                _logger.LogInformation("Creando nuevo empleado");

                // Validar que el departamento existe
                var department = await _context.Departments.FindAsync(createEmployeeDto.DepartmentId);
                if (department == null)
                {
                    return BadRequest($"El departamento con ID {createEmployeeDto.DepartmentId} no existe");
                }

                // Validar fecha de nacimiento (debe ser mayor de 18 años)
                var minBirthDate = DateTime.Today.AddYears(-18);
                if (createEmployeeDto.BirthDate > minBirthDate)
                {
                    return BadRequest("El empleado debe ser mayor de 18 años");
                }

                // Validar fecha de contratación
                if (createEmployeeDto.HireDate < new DateTime(1996, 7, 1) || createEmployeeDto.HireDate > DateTime.Today.AddDays(1))
                {
                    return BadRequest("La fecha de contratación debe estar entre 1996-07-01 y mañana");
                }

                // Crear empleado
                var employee = new Employee
                {
                    NationalIDNumber = createEmployeeDto.NationalIDNumber,
                    LoginID = createEmployeeDto.LoginID,
                    JobTitle = createEmployeeDto.JobTitle,
                    BirthDate = createEmployeeDto.BirthDate,
                    MaritalStatus = createEmployeeDto.MaritalStatus,
                    Gender = createEmployeeDto.Gender,
                    HireDate = createEmployeeDto.HireDate,
                    SalariedFlag = createEmployeeDto.SalariedFlag,
                    VacationHours = createEmployeeDto.VacationHours,
                    SickLeaveHours = createEmployeeDto.SickLeaveHours,
                    CurrentFlag = createEmployeeDto.CurrentFlag
                };

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                // Crear historial de departamento
                var departmentHistory = new EmployeeDepartmentHistory
                {
                    BusinessEntityID = employee.BusinessEntityID,
                    DepartmentID = createEmployeeDto.DepartmentId,
                    ShiftID = createEmployeeDto.ShiftId,
                    StartDate = createEmployeeDto.HireDate
                };

                _context.EmployeeDepartmentHistories.Add(departmentHistory);
                await _context.SaveChangesAsync();

                var result = new EmployeeDto
                {
                    BusinessEntityID = employee.BusinessEntityID,
                    NationalIDNumber = employee.NationalIDNumber,
                    LoginID = employee.LoginID,
                    JobTitle = employee.JobTitle,
                    BirthDate = employee.BirthDate,
                    MaritalStatus = employee.MaritalStatus,
                    Gender = employee.Gender,
                    HireDate = employee.HireDate,
                    SalariedFlag = employee.SalariedFlag,
                    VacationHours = employee.VacationHours,
                    SickLeaveHours = employee.SickLeaveHours,
                    CurrentFlag = employee.CurrentFlag,
                    CurrentDepartment = department.Name,
                    CurrentDepartmentId = department.DepartmentID
                };

                _logger.LogInformation("Empleado creado exitosamente con ID: {EmployeeId}", employee.BusinessEntityID);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.BusinessEntityID }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el empleado");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/RecursosHumanos/employees/{id}
        [HttpPut("employees/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto updateEmployeeDto)
        {
            try
            {
                _logger.LogInformation("Actualizando empleado con ID: {EmployeeId}", id);

                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                {
                    _logger.LogWarning("Empleado con ID {EmployeeId} no encontrado para actualizar", id);
                    return NotFound($"Empleado con ID {id} no encontrado");
                }

                // Actualizar campos si se proporcionan
                if (!string.IsNullOrEmpty(updateEmployeeDto.LoginID))
                    employee.LoginID = updateEmployeeDto.LoginID;

                if (!string.IsNullOrEmpty(updateEmployeeDto.JobTitle))
                    employee.JobTitle = updateEmployeeDto.JobTitle;

                if (!string.IsNullOrEmpty(updateEmployeeDto.MaritalStatus))
                    employee.MaritalStatus = updateEmployeeDto.MaritalStatus;

                if (updateEmployeeDto.VacationHours.HasValue)
                    employee.VacationHours = updateEmployeeDto.VacationHours.Value;

                if (updateEmployeeDto.SickLeaveHours.HasValue)
                    employee.SickLeaveHours = updateEmployeeDto.SickLeaveHours.Value;

                if (updateEmployeeDto.CurrentFlag.HasValue)
                    employee.CurrentFlag = updateEmployeeDto.CurrentFlag.Value;

                employee.ModifiedDate = DateTime.Now;

                // Si se cambia el departamento, cerrar el historial actual y crear uno nuevo
                if (updateEmployeeDto.DepartmentId.HasValue)
                {
                    var department = await _context.Departments.FindAsync(updateEmployeeDto.DepartmentId.Value);
                    if (department == null)
                    {
                        return BadRequest($"El departamento con ID {updateEmployeeDto.DepartmentId} no existe");
                    }

                    // Cerrar historial actual
                    var currentHistory = await _context.EmployeeDepartmentHistories
                        .Where(edh => edh.BusinessEntityID == id && edh.EndDate == null)
                        .FirstOrDefaultAsync();

                    if (currentHistory != null)
                    {
                        currentHistory.EndDate = DateTime.Today;
                    }

                    // Crear nuevo historial
                    var newHistory = new EmployeeDepartmentHistory
                    {
                        BusinessEntityID = id,
                        DepartmentID = updateEmployeeDto.DepartmentId.Value,
                        ShiftID = updateEmployeeDto.ShiftId ?? 1,
                        StartDate = DateTime.Today
                    };

                    _context.EmployeeDepartmentHistories.Add(newHistory);
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Empleado con ID {EmployeeId} actualizado exitosamente", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el empleado con ID: {EmployeeId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/RecursosHumanos/departments
        [HttpGet("departments")]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
        {
            try
            {
                _logger.LogInformation("Obteniendo lista de departamentos");

                var departments = await _context.Departments
                    .Select(d => new DepartmentDto
                    {
                        DepartmentID = d.DepartmentID,
                        Name = d.Name,
                        GroupName = d.GroupName,
                        EmployeeCount = d.EmployeeDepartmentHistories
                            .Count(edh => edh.EndDate == null)
                    })
                    .ToListAsync();

                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de departamentos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/RecursosHumanos/reports/top-employees
        [HttpGet("reports/top-employees")]
        public async Task<ActionResult<IEnumerable<EmployeeReportDto>>> GetTopEmployees()
        {
            try
            {
                _logger.LogInformation("Generando reporte de empleados con más tiempo en departamento actual");

                // Usar consulta LINQ en lugar del stored procedure para mayor compatibilidad
                var result = await _context.EmployeeDepartmentHistories
                    .Include(edh => edh.Employee)
                    .Include(edh => edh.Department)
                    .Where(edh => edh.EndDate == null && edh.Employee.CurrentFlag) // Departamento actual y empleado activo
                    .Select(edh => new EmployeeReportDto
                    {
                        BusinessEntityID = edh.BusinessEntityID,
                        FullName = edh.Employee.LoginID, // Usar LoginID en lugar de FullName
                        JobTitle = edh.Employee.JobTitle,
                        DepartmentName = edh.Department.Name,
                        StartDate = edh.StartDate,
                        DaysInDepartment = EF.Functions.DateDiffDay(edh.StartDate, DateTime.Now)
                    })
                    .OrderByDescending(e => e.DaysInDepartment)
                    .ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar el reporte de empleados con más tiempo en departamento");
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}