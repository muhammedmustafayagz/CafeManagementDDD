using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ILogger<ProductController> _logger;


        public ProductController(
            IProductService service,
            ILogger<ProductController> logger)
        {
            _service = service;
            _logger = logger;
        }




        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Product isteği alındı.");

            var result = await _service.GetAllProducts();

            return Ok(result);
        }





        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "Ürün getiriliyor. Id:{Id}",
                id);


            var result = await _service.GetById(id);


            if (result == null)
                return NotFound();


            return Ok(result);
        }






        [HttpPost]
        public async Task<IActionResult> Add(ProductDto dto)
        {
            _logger.LogInformation(
                "Ürün ekleme isteği alındı.");


            var result = await _service.AddAsync(dto);


            return Ok(result);
        }







        //[HttpPut("{id:int}")]
        //public async Task<IActionResult> Update(
        //    int id,
        //    ProductDto dto)
        //{
        //    _logger.LogInformation(
        //        "Ürün güncelleme isteği alındı. Id:{Id}",
        //        id);



        //    dto.Id = id;


        //    await _service.UpdateAsync(dto);



        //    return NoContent();
        //}







        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "Ürün silme isteği alındı. Id:{Id}",
                id);



            await _service.DeleteAsync(id);



            return NoContent();
        }
    }
}