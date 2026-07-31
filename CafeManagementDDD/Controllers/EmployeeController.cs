using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(
            IEmployeeService service,
            ILogger<EmployeeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetAll()
        {
            _logger.LogInformation("GET /api/Employee isteği alındı.");

            var employees = await _service.GetAllAsync();

            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            _logger.LogInformation("GET /api/Employee/{Id} isteği alındı.", id);

            var employee = await _service.GetByIdAsync(id);

            if (employee == null)
                return NotFound("Çalışan bulunamadı.");

            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(EmployeeDto dto)
        {
            _logger.LogInformation("POST /api/Employee isteği alındı.");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Geçersiz model ile çalışan ekleme denemesi.");
                return BadRequest(ModelState);
            }

            var employee = await _service.AddAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = employee.Id },
                employee);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, EmployeeDto dto)
        {
            _logger.LogInformation("PUT /api/Employee/{Id} isteği alındı.", id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Geçersiz model ile güncelleme denemesi.");
                return BadRequest(ModelState);
            }

            await _service.UpdateAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("DELETE /api/Employee/{Id} isteği alındı.", id);

            await _service.DeleteAsync(id);

            return NoContent();
        }
    }
}