using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCategoryController : ControllerBase
    {
        private readonly IProductCategoryService _service;
        private readonly ILogger<ProductCategoryController> _logger;



        public ProductCategoryController(
            IProductCategoryService service,
            ILogger<ProductCategoryController> logger)
        {
            _service = service;
            _logger = logger;
        }







        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET ProductCategory isteği alındı.");



            var result =
                await _service.GetAllProductCategories();



            return Ok(result);
        }







        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id)
        {
            _logger.LogInformation(
                "Kategori getiriliyor. Id:{Id}",
                id);



            var result =
                await _service.GetById(id);



            if (result == null)
            {
                _logger.LogWarning(
                    "Kategori bulunamadı. Id:{Id}",
                    id);


                return NotFound();
            }



            return Ok(result);
        }







        [HttpPost]
        public async Task<IActionResult> Add(
            ProductCategoryDto dto)
        {
            _logger.LogInformation(
                "Kategori ekleme isteği alındı.");



            var result =
                await _service.AddAsync(dto);



            _logger.LogInformation(
                "Kategori başarıyla eklendi. Id:{Id}",
                result.Id);



            return Ok(result);
        }








        [HttpPut]
        public async Task<IActionResult> Update(
            ProductCategoryUpdateDto dto)
        {
            _logger.LogInformation(
                "Kategori güncelleme isteği alındı. Id:{Id}",
                dto.Id);



            await _service.UpdateAsync(dto);



            return NoContent();
        }








        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            _logger.LogInformation(
                "Kategori silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}