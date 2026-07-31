using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipesService _service;
        private readonly ILogger<RecipesController> _logger;


        public RecipesController(
            IRecipesService service,
            ILogger<RecipesController> logger)
        {
            _service = service;
            _logger = logger;
        }






        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Recipes isteği alındı.");


            var result =
                await _service.GetAllRecipes();



            return Ok(result);
        }








        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            _logger.LogInformation(
                "Reçete getiriliyor. Id:{Id}",
                id);



            var result =
                await _service.GetById(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Reçete bulunamadı. Id:{Id}",
                    id);


                return NotFound();
            }



            return Ok(result);
        }








        [HttpPost]
        public async Task<IActionResult> Add(
            RecipesDto dto)
        {
            _logger.LogInformation(
                "Reçete ekleme isteği alındı.");



            var result =
                await _service.AddAsync(dto);



            return Ok(result);
        }








        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            RecipesUpdateDto dto)
        {
            _logger.LogInformation(
                "Reçete güncelleme isteği alındı. Id:{Id}",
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
                "Reçete silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}