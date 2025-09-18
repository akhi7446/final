using EmployeeApi.Models;
using EmployeeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmpService _empService;
        public EmployeeController(EmpService empService) => _empService = empService;

        [HttpGet]
        public async Task<ActionResult<List<Employee>>> GetEmployees()
            => Ok(await _empService.GetEmployeesAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> Get(int id)
        {
            var emp = await _empService.GetEmployeeByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Post(Employee emp)
        {
            var added = await _empService.AddEmployeeAsync(emp);
            return CreatedAtAction(nameof(Get), new { id = added.Id }, added);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Employee>> Put(int id, Employee emp)
        {
            if (id != emp.Id) return BadRequest();
            var updated = await _empService.UpdateEmployeeAsync(emp);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var ok = await _empService.DeleteEmployeeAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
