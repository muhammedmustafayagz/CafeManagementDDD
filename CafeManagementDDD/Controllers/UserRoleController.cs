using Application.InterfacesServices;
using Application.ModelDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CafeManagementDDD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {

        private readonly IUserRoleService _service;
        private readonly ILogger<UserRoleController> _logger;
        public UserRoleController(
            IUserRoleService service,
            ILogger<UserRoleController> logger)
        {
            _service = service;
            _logger = logger;
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "GET UserRole isteği alındı.");


            var result =
                await _service.GetAllAsync();



            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "UserRole aranıyor. Id:{Id}",
                id);
            var result =
                await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            _logger.LogInformation(
                "Kullanıcı rolleri getiriliyor. UserId:{UserId}",
                userId);

            var result =
                await _service.GetByUserIdAsync(userId);
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            UserRoleCreateDto dto)
        {
            _logger.LogInformation(
                "UserRole oluşturma isteği alındı. UserId:{UserId} RoleId:{RoleId}",
                dto.User_Id,
                dto.Role_Id);
            var result = await _service.AddAsync(dto);

            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "UserRole silme isteği alındı. Id:{Id}",
                id);
            var result =  await _service.DeleteAsync(id);
            if (!result)
                return NotFound();

            return Ok(new
            {
                message = "Kullanıcı rolü silindi."
            });
        }
    }
}