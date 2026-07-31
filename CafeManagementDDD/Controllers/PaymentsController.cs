using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;



        public PaymentsController(
            IPaymentService paymentService,
            ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }





        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] PaymentCreateDto dto)
        {
            _logger.LogInformation(
                "Ödeme oluşturma isteği alındı. TableId:{TableId}",
                dto.TableId);



            var result =
                await _paymentService.CreateAsync(dto);



            if (!result)
            {
                _logger.LogWarning(
                    "Ödeme oluşturulamadı. TableId:{TableId}",
                    dto.TableId);


                return BadRequest(
                    "Masa bulunamadı, ödenmemiş sipariş yok veya tutar geçersiz.");
            }




            _logger.LogInformation(
                "Ödeme başarıyla tamamlandı. TableId:{TableId}",
                dto.TableId);



            return Ok(
                "Ödeme başarıyla alındı");
        }








        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "Tüm ödemeler getiriliyor.");



            var result =
                await _paymentService.GetAllAsync();



            return Ok(result);
        }








        [HttpGet("table/{tableId}")]
        public async Task<IActionResult> GetByTableId(
            int tableId)
        {
            _logger.LogInformation(
                "Masa ödeme geçmişi istendi. TableId:{TableId}",
                tableId);



            var result =
                await _paymentService.GetByTableIdAsync(tableId);



            return Ok(result);
        }
    }
}