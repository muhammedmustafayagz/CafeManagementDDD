using Application.ModelDTO;

namespace Application.InterfacesServices
{
    public interface IOrderDetailsService
    {
        Task<List<OrderDetailListDto>> GetAllAsync();

        Task<OrderDetailsUpdateDto?> GetByIdAsync(int id);

        Task<bool> AddAsync(OrderDetailsDto dto);

        Task<bool> UpdateAsync(OrderDetailsUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
