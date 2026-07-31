using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;
        private readonly ILogger<ExpenseController> _logger;


        public ExpenseController(
            IExpenseService expenseService,
            ILogger<ExpenseController> logger)
        {
            _expenseService = expenseService;
            _logger = logger;
        }



        [HttpGet]
        public async Task<ActionResult<List<ExpenseDto>>> GetAll()
        {
            _logger.LogInformation(
                "GET /api/Expense isteği alındı.");


            var expenses = await _expenseService.GetAllAsync();


            return Ok(expenses);
        }



        [HttpGet("{id:int}")]
        public async Task<ActionResult<ExpenseDto>> GetById(int id)
        {
            _logger.LogInformation(
                "GET /api/Expense/{Id} isteği alındı.",
                id);


            var expense = await _expenseService.GetByIdAsync(id);


            if (expense == null)
            {
                _logger.LogWarning(
                    "Gider bulunamadı. Id:{Id}",
                    id);

                return NotFound(
                    "Gider bulunamadı.");
            }


            return Ok(expense);
        }



        [HttpPost]
        public async Task<ActionResult<ExpenseDto>> Create(
            [FromBody] ExpenseDto dto)
        {
            _logger.LogInformation(
                "POST /api/Expense isteği alındı.");


            if (!ModelState.IsValid)
            {
                _logger.LogWarning(
                    "Geçersiz gider modeli gönderildi.");

                return BadRequest(ModelState);
            }


            var expense =
                await _expenseService.AddAsync(dto);


            _logger.LogInformation(
                "Yeni gider oluşturuldu. Id:{Id}",
                expense.Id);


            return CreatedAtAction(
                nameof(GetById),
                new { id = expense.Id },
                expense);
        }



        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ExpenseDto dto)
        {
            _logger.LogInformation(
                "PUT /api/Expense/{Id} isteği alındı.",
                id);


            if (!ModelState.IsValid)
            {
                _logger.LogWarning(
                    "Geçersiz gider güncelleme modeli.");

                return BadRequest(ModelState);
            }


            await _expenseService.UpdateAsync(id, dto);


            _logger.LogInformation(
                "Gider güncellendi. Id:{Id}",
                id);


            return NoContent();
        }



        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "DELETE /api/Expense/{Id} isteği alındı.",
                id);


            await _expenseService.DeleteAsync(id);


            _logger.LogInformation(
                "Gider silindi. Id:{Id}",
                id);


            return NoContent();
        }
    }
}