using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockService _service;
        private readonly ILogger<StockController> _logger;



        public StockController(
            IStockService service,
            ILogger<StockController> logger)
        {
            _service = service;
            _logger = logger;
        }








        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Stock isteği alındı.");



            var result =
                await _service.GetAllStocks();



            return Ok(result);
        }








        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            _logger.LogInformation(
                "Stok getiriliyor. Id:{Id}",
                id);



            var result =
                await _service.GetById(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Stok bulunamadı. Id:{Id}",
                    id);


                return NotFound();
            }



            return Ok(result);
        }








        [HttpPost]
        public async Task<IActionResult> Add(
            StockDto dto)
        {
            _logger.LogInformation(
                "Stok ekleme isteği alındı. ProductId:{ProductId}",
                dto.ProductId);



            var result =
                await _service.AddAsync(dto);



            return Ok(result);
        }








        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            StockUpdateDto dto)
        {
            _logger.LogInformation(
                "Stok güncelleme isteği alındı. Id:{Id}",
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
                "Stok silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}