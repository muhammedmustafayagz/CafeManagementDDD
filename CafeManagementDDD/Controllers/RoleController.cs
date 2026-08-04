using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CafeManagementDDD.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {

        private readonly IRoleService _service;
        private readonly ILogger<RoleController> _logger;
        public RoleController(
            IRoleService service,
            ILogger<RoleController> logger)
        {
            _service = service;
            _logger = logger;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET Role isteği alındı.");


            var result =
                await _service.GetAllAsync();


            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "Role aranıyor. Id:{Id}",
                id);

            var result =
                await _service.GetByIdAsync(id);

            if (result == null)
            {
                _logger.LogWarning(
                    "Role bulunamadı. Id:{Id}",
                    id);

                return NotFound();
            }

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(RoleDto dto)
        {
            _logger.LogInformation(
                "Role oluşturma isteği alındı.");
            var result =
                await _service.AddAsync(dto);

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update(RoleDto dto)
        {
            _logger.LogInformation(
                "Role güncelleme isteği alındı. Id:{Id}",
                dto.Id);
            var result =
                await _service.UpdateAsync(dto);

            if (!result)
                return NotFound();

            return Ok("Rol güncellendi");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "Role silme isteği alındı. Id:{Id}",
                id);

            var result =
                await _service.DeleteAsync(id);

            if (!result)
                return NotFound();

            return Ok("Rol silindi");
        }



        [HttpGet("admin-test")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminTest()
        {
            return Ok("Admin yetkisi başarılı");
        }
    }
}