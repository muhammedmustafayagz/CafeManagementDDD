using Domain.Entities;
using Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IAuthenticonService
    {
        Task Register(User user); // kayıt olma methodu
        Task<bool> ValidateUser(LoginValueObject loginValueObject); // login olma methodu
        Task<User> GetByUserName(string userName); // kullanıcı adı kontolü methodu
        Task<List<UserRole>> GetAllRoles(int userId); // kullanıcıya ait rolleri getirmme methodu 
        Task<User>AuthenticateUser(LoginValueObject loginValueObject);
        Task<List<Role>> GetRole();
        Task<string?> Login(LoginValueObject loginValueObject);
    } 
}
