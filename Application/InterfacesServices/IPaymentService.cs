using Application.ModelDTO;

namespace Application.InterfacesServices
{
    public interface IPaymentService
    {
        Task<bool> CreateAsync(PaymentCreateDto dto);

        Task<List<PaymentListDto>> GetAllAsync();

        Task<List<PaymentListDto>> GetByTableIdAsync(int tableId);
    }
}