using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;


namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly ILogger<OrderController> _logger;


        public OrderController(
            IOrderService service,
            ILogger<OrderController> logger)
        {
            _service = service;
            _logger = logger;
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Order isteği alındı.");


            var result =
                await _service.GetAllAsync();


            return Ok(result);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "Order aranıyor. Id:{Id}",
                id);



            var result =
                await _service.GetByIdAsync(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Order bulunamadı. Id:{Id}",
                    id);

                return NotFound();
            }



            return Ok(result);
        }





        [HttpPost]
        public async Task<IActionResult> Create(OrderCreateDto dto)
        {
            _logger.LogInformation(
                "Order oluşturma isteği alındı.");


            var result =
                await _service.CreateAsync(dto);



            if (!result)
                return BadRequest(
                    "Masa bulunamadı.");



            return Ok(
                "Sipariş oluşturuldu.");
        }





        [HttpPut]
        public async Task<IActionResult> Update(OrderUpdateDto dto)
        {
            _logger.LogInformation(
                "Order güncelleme isteği alındı. Id:{Id}",
                dto.Id);



            var result =
                await _service.UpdateAsync(dto);



            if (!result)
                return NotFound();



            return Ok(new
            {
                message = "Order updated"
            });
        }





        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "Order silme isteği alındı. Id:{Id}",
                id);



            var result =
                await _service.DeleteAsync(id);



            if (!result)
                return NotFound();



            return Ok(new
            {
                message = "Order deleted"
            });
        }





        [HttpPost("daily-sales-report")]
        public async Task<IActionResult> GetDailySalesReport(
            DailySalesReportRequestDto request)
        {
            _logger.LogInformation(
                "Satış raporu isteği alındı.");


            var result =
                await _service.GetDailySalesReportAsync(request);


            return Ok(result);
        }
    }
}