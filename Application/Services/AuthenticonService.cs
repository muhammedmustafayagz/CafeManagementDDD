using Application.InterfacesServices;
using Domain.Entities;
using Domain.InterfacesRepository;
using Domain.ValueObject;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Application.Services
{
    public class AuthenticonService : IAuthenticonService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AuthenticonService> _logger;


        public AuthenticonService(
            IUnitOfWork unitOfWork,
            ILogger<AuthenticonService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }



        public async Task<User?> AuthenticateUser(
            LoginValueObject loginValueObject)
        {
            _logger.LogInformation(
                "Kullanıcı giriş yapmaya çalışıyor. UserName:{UserName}",
                loginValueObject.UserName);


            var user = await _unitOfWork
                .GetRepository<User>()
                .FirstOrDefaultAsync(x =>
                    x.UserName == loginValueObject.UserName &&
                    x.Password == loginValueObject.Password);



            if (user == null)
            {
                _logger.LogWarning(
                    "Giriş başarısız. UserName:{UserName}",
                    loginValueObject.UserName);

                return null;
            }



            return user;
        }





        public async Task<bool> ValidateUser(
            LoginValueObject loginValueObject)
        {
            return await _unitOfWork
                .GetRepository<User>()
                .AnyAsync(x =>
                    x.UserName == loginValueObject.UserName &&
                    x.Password == loginValueObject.Password);
        }





        public async Task<User?> GetByUserName(string userName)
        {
            return await _unitOfWork
                .GetRepository<User>()
                .FirstOrDefaultAsync(x =>
                    x.UserName == userName);
        }





        public async Task Register(User user)
        {
            await _unitOfWork
                .GetRepository<User>()
                .AddAsync(user);


            await _unitOfWork.SaveChangesAsync();
        }





        public async Task<List<Role>> GetRole()
        {
            return await _unitOfWork
                .GetRepository<Role>()
                .GetAllAsync();
        }





        public async Task<List<UserRole>> GetAllRoles(int userId)
        {
            return await _unitOfWork
                .GetRepository<UserRole>()
                .FindAsync(x =>
                    x.User_Id == userId);
        }







        public async Task<string?> Login(
        LoginValueObject loginValueObject)
        {
            _logger.LogInformation(
                "JWT login işlemi başladı. UserName:{UserName}",
                loginValueObject.UserName);



            // Kullanıcı kontrolü

            var user = await _unitOfWork
                .GetRepository<User>()
                .FirstOrDefaultAsync(x =>
                    x.UserName == loginValueObject.UserName &&
                    x.Password == loginValueObject.Password);



            if (user == null)
            {
                _logger.LogWarning(
                    "Login başarısız. Kullanıcı bulunamadı. UserName:{UserName}",
                    loginValueObject.UserName);

                return null;
            }




            _logger.LogInformation(
                "Kullanıcı bulundu. UserId:{UserId}",
                user.Id);





            // Kullanıcının rollerini getir

            var userRoles = await _unitOfWork
                .GetRepository<UserRole>()
                .FindAsync(x =>
                    x.User_Id == user.Id);




            if (userRoles == null || userRoles.Count == 0)
            {
                _logger.LogWarning(
                    "Kullanıcıya atanmış rol bulunamadı. UserId:{UserId}",
                    user.Id);

                return null;
            }






            // Claim listesi oluştur

            var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.Name,
            user.UserName)
    };






            // Rolleri JWT içine ekle

            foreach (var userRole in userRoles)
            {
                var role = await _unitOfWork
                    .GetRepository<Role>()
                    .FirstOrDefaultAsync(x =>
                        x.Id == userRole.Role_Id);



                if (role != null)
                {
                    claims.Add(
                        new Claim(
                            ClaimTypes.Role,
                            role.Name));


                    _logger.LogInformation(
                        "JWT Role eklendi. Role:{Role}",
                        role.Name);
                }
            }






            // Eğer hiçbir rol bulunamadıysa

            if (!claims.Any(x => x.Type == ClaimTypes.Role))
            {
                _logger.LogWarning(
                    "JWT için geçerli rol bulunamadı. UserId:{UserId}",
                    user.Id);

                return null;
            }






            // JWT Key

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    "CafeManagementDDD_SuperSecret_JWT_Key_2026!")
            );






            // Token oluştur

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials:
                    new SigningCredentials(
                        key,
                        SecurityAlgorithms.HmacSha256)
            );





            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);




            _logger.LogInformation(
                "JWT başarıyla oluşturuldu. UserId:{UserId}",
                user.Id);



            return tokenString;
        }

    }
}