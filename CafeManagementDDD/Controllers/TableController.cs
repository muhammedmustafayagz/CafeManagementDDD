using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly ITableService _service;
        private readonly ILogger<TableController> _logger;



        public TableController(
            ITableService service,
            ILogger<TableController> logger)
        {
            _service = service;
            _logger = logger;
        }








        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Table isteği alındı.");


            var result =
                await _service.GetAllAsync();



            return Ok(result);
        }








        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            _logger.LogInformation(
                "Masa getiriliyor. Id:{Id}",
                id);



            var result =
                await _service.GetByIdAsync(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Masa bulunamadı. Id:{Id}",
                    id);


                return NotFound();
            }



            return Ok(result);
        }








        [HttpPost]
        public async Task<IActionResult> Create(
            TableCreateDto dto)
        {
            _logger.LogInformation(
                "Masa oluşturma isteği alındı.");



            var result =
                await _service.AddAsync(dto);

            return Ok();
;
        }








        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            TableUpdateDto dto)
        {
            _logger.LogInformation(
                "Masa güncelleme isteği alındı. Id:{Id}",
                id);



            dto.Id = id;



            await _service.UpdateAsync(dto);



            return NoContent();
        }








        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            _logger.LogInformation(
                "Masa silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}