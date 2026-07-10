using Application.DTO.Employee;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetAll()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdEmployee = await _employeeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdEmployee.Id }, createdEmployee);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedEmployee = await _employeeService.UpdateAsync(id, dto);
            return Ok(updatedEmployee);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _employeeService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> SearchEmployees([FromQuery] string? query)
        {
            var employees = await _employeeService.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(query))
            {
                employees = employees.Where(e =>
                    e.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    e.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (e.MiddleName != null && e.MiddleName.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                    (e.Email != null && e.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            return Ok(employees);
        }
    }
}