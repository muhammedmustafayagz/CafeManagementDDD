using Application.ModelDTO;

namespace Application.InterfacesServices
{

    public interface ITableService
    {
        Task<List<TableListDto>> GetAllAsync();

        Task<TableUpdateDto?> GetByIdAsync(int id);

        Task<bool> AddAsync(TableCreateDto dto);

        Task<bool> UpdateAsync(TableUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}