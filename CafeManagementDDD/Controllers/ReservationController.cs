using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _service;
        private readonly ILogger<ReservationController> _logger;



        public ReservationController(
            IReservationService service,
            ILogger<ReservationController> logger)
        {
            _service = service;
            _logger = logger;
        }








        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Reservation isteği alındı.");


            var result =
                await _service.GetAllReservations();



            return Ok(result);
        }








        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            _logger.LogInformation(
                "Rezervasyon getiriliyor. Id:{Id}",
                id);



            var result =
                await _service.GetById(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Rezervasyon bulunamadı. Id:{Id}",
                    id);


                return NotFound();
            }



            return Ok(result);
        }








        [HttpPost]
        public async Task<IActionResult> Add(
            ReservationDto dto)
        {
            _logger.LogInformation(
                "Rezervasyon ekleme isteği alındı.");



            var result =
                await _service.AddAsync(dto);



            return Ok(result);
        }








        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            ReservationUpdateDto dto)
        {
            _logger.LogInformation(
                "Rezervasyon güncelleme isteği alındı. Id:{Id}",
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
                "Rezervasyon silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}