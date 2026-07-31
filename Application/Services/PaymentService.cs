using Application.InterfacesServices;
using Application.ModelDTO;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IGenericRepository<Payments> _paymentRepository;
        private readonly IGenericRepository<Table> _tableRepository;
        private readonly IGenericRepository<Orders> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentService> _logger;


        public PaymentService(
            IGenericRepository<Payments> paymentRepository,
            IGenericRepository<Table> tableRepository,
            IUnitOfWork unitOfWork,
            IGenericRepository<Orders> orderRepository,
            ILogger<PaymentService> logger)
        {
            _paymentRepository = paymentRepository;
            _tableRepository = tableRepository;
            _unitOfWork = unitOfWork;
            _orderRepository = orderRepository;
            _logger = logger;
        }



        public async Task<bool> CreateAsync(PaymentCreateDto dto)
        {
            _logger.LogInformation(
                "Ödeme işlemi başlatıldı. TableId:{TableId}",
                dto.TableId);



            var table =
                await _tableRepository.GetByIdAsync(dto.TableId);



            if (table == null)
            {
                _logger.LogWarning(
                    "Ödeme için masa bulunamadı. TableId:{TableId}",
                    dto.TableId);

                return false;
            }




            var orders =
                await _orderRepository.GetAllAsync();



            var order =
                orders.FirstOrDefault(x =>
                    x.TableId == dto.TableId &&
                    !x.StatusPayment);



            if (order == null)
            {
                _logger.LogWarning(
                    "Ödenmemiş sipariş bulunamadı. TableId:{TableId}",
                    dto.TableId);

                return false;
            }




            if (order.TotalPrice <= 0)
            {
                _logger.LogWarning(
                    "Geçersiz ödeme tutarı. OrderId:{OrderId}",
                    order.Id);

                return false;
            }




            var payment = new Payments
            {
                TableId = dto.TableId,
                Amount = order.TotalPrice,
                PaymentDate = DateTime.Now
            };



            await _paymentRepository.AddAsync(payment);



            order.StatusPayment = true;

            await _orderRepository.UpdateAsync(order);



            // Masa boşaltılıyor
            table.IsOccupied = false;

            await _tableRepository.UpdateAsync(table);



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Ödeme tamamlandı. PaymentId:{PaymentId}, OrderId:{OrderId}",
                payment.Id,
                order.Id);



            return true;
        }






        public async Task<List<PaymentListDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Ödeme listesi getiriliyor.");



            var payments =
                await _paymentRepository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet ödeme bulundu.",
                payments.Count);



            return payments
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new PaymentListDto
                {
                    Id = x.Id,
                    TableId = x.TableId,
                    Amount = x.Amount,
                    PaymentDate = x.PaymentDate
                })
                .ToList();
        }







        public async Task<List<PaymentListDto>> GetByTableIdAsync(
            int tableId)
        {
            _logger.LogInformation(
                "Masa ödeme geçmişi getiriliyor. TableId:{TableId}",
                tableId);



            var payments =
                await _paymentRepository.GetAllAsync();



            var result =
                payments
                .Where(x => x.TableId == tableId)
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new PaymentListDto
                {
                    Id = x.Id,
                    TableId = x.TableId,
                    Amount = x.Amount,
                    PaymentDate = x.PaymentDate
                })
                .ToList();



            _logger.LogInformation(
                "Masa için {Count} ödeme bulundu. TableId:{TableId}",
                result.Count,
                tableId);



            return result;
        }
    }
}