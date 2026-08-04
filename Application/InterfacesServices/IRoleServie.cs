using Application.ModelDTO;

namespace Application.InterfacesServices
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();

        Task<RoleDto?> GetByIdAsync(int id);

        Task<RoleDto> AddAsync(RoleDto dto);

        Task<bool> UpdateAsync(RoleDto dto);

        Task<bool> DeleteAsync(int id);
    }
}