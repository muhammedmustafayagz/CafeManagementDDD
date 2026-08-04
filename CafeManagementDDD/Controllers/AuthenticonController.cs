using Application.InterfacesServices;
using Domain.Entities;
using Domain.ValueObject;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyGenericDDDArchitectur.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthenticonController : ControllerBase
    {
        private readonly IAuthenticonService _authenticonService;

        public AuthenticonController(IAuthenticonService authenticonService)
        {
            _authenticonService = authenticonService;
        }

        [Authorize(Roles = "Admin")]
        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            await _authenticonService.Register(user);
            return Ok("Kullanıcı başarıyla oluşturuldu");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
     [FromBody] LoginValueObject loginValue)
        {
            var token = await _authenticonService.Login(loginValue);


            if (token == null)
                return Unauthorized(
                    "Kullanıcı adı veya şifre hatalı");


            return Ok(new
            {
                token
            });
        }

        //// LOGIN
        //[HttpPost("login")]
        //public async Task<IActionResult> Login([FromBody] LoginValueObject loginValue)
        //{
        //    bool isValid = await _authenticonService.ValidateUser(loginValue);


        //    if (!isValid)
        //        return Unauthorized("Kullanıcı adı veya şifre hatalı");

        //    var user = await _authenticonService.AuthenticateUser(loginValue);
        //    if (user != null)
        //    {
        //        var testclaims = new[]
        //        {
        //            new Claim(ClaimTypes.Name, user.UserName),
        //            new Claim(ClaimTypes.Role,"Admin")

        //        };


        //        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("CafeManagementDDD_SuperSecret_JWT_Key_2026!"));

        //        var token = new JwtSecurityToken(
        //            claims: testclaims,
        //            expires: DateTime.Now.AddHours(1),
        //            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        //        return Ok

        //            (
        //            new
        //            {
        //                token = new JwtSecurityTokenHandler().WriteToken(token)
        //            });
        //    }

        //    return Unauthorized("Kullanıcı adı veya şifre hatalı");


        //}


        // USER ROLES
        [Authorize(Roles = "Admin")]
        [HttpGet("{userId}/roles")]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            var roles = await _authenticonService.GetAllRoles(userId);
            return Ok(roles);
        }
    }
}
