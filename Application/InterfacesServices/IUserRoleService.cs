using Application.ModelDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.InterfacesServices
{
    public interface IUserRoleService
    {

        Task<List<UserRoleDto>> GetAllAsync();

        Task<UserRoleDto?> GetByIdAsync(int id);

        Task<UserRoleDto> AddAsync(UserRoleCreateDto dto);

        Task<bool> DeleteAsync(int id);

        Task<List<UserRoleDto>> GetByUserIdAsync(int userId);

    }
}
