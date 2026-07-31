using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderDetailsService _service;
        private readonly ILogger<OrderDetailsController> _logger;


        public OrderDetailsController(
            IOrderDetailsService service,
            ILogger<OrderDetailsController> logger)
        {
            _service = service;
            _logger = logger;
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET OrderDetails isteği alındı.");


            var result = await _service.GetAllAsync();


            return Ok(result);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "OrderDetail aranıyor. Id:{Id}",
                id);



            var result =
                await _service.GetByIdAsync(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "OrderDetail bulunamadı. Id:{Id}",
                    id);

                return NotFound();
            }



            return Ok(result);
        }





        [HttpPost]
        public async Task<IActionResult> Add(OrderDetailsDto dto)
        {
            _logger.LogInformation(
                "OrderDetail ekleme isteği alındı.");



            var result =
                await _service.AddAsync(dto);



            if (!result)
                return BadRequest(
                    "Ürün veya sipariş bulunamadı.");



            return Ok(
                "Ürün siparişe eklendi.");
        }






        [HttpPut]
        public async Task<IActionResult> Update(
            OrderDetailsUpdateDto dto)
        {
            _logger.LogInformation(
                "OrderDetail güncelleme isteği alındı. Id:{Id}",
                dto.Id);



            var result =
                await _service.UpdateAsync(dto);



            if (!result)
                return NotFound();



            return Ok(new
            {
                message = "Order detail updated"
            });
        }





        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "OrderDetail silme isteği alındı. Id:{Id}",
                id);



            var result =
                await _service.DeleteAsync(id);



            if (!result)
                return NotFound();



            return Ok(new
            {
                message = "Order detail deleted"
            });
        }
    }
}