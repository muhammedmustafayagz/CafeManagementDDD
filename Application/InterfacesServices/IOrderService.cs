using Application.ModelDTO;

namespace Application.InterfacesServices
{
    public interface IOrderService
    {
        Task<List<OrderListDto>> GetAllAsync();

        Task<OrderUpdateDto?> GetByIdAsync(int id);

        Task<bool> CreateAsync(OrderCreateDto dto);

        Task<bool> UpdateAsync(OrderUpdateDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateStatusAsync(OrderUpdateDto dto);

        Task<DailySalesReportDto> GetDailySalesReportAsync(DailySalesReportRequestDto request);
    }
}