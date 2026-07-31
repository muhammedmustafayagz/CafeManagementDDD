using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Orders> _orderRepository;
        private readonly IGenericRepository<Table> _tableRepository;
        private readonly IGenericRepository<OrderDetails> _orderDetailsRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderService> _logger;


        public OrderService(
            IGenericRepository<Orders> orderRepository,
            IGenericRepository<Table> tableRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IGenericRepository<OrderDetails> orderDetailsRepository,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _tableRepository = tableRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _orderDetailsRepository = orderDetailsRepository;
            _logger = logger;
        }



        public async Task<List<OrderListDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Sipariş listesi getiriliyor.");


            var orders = await _orderRepository.GetAllAsync(
                x => x.Table,
                x => x.OrderDetails);


            var orderDetails = await _orderDetailsRepository.GetAllAsync(
                x => x.Products);



            _logger.LogInformation(
                "{Count} adet sipariş bulundu.",
                orders.Count);



            return orders.Select(x => new OrderListDto
            {
                Id = x.Id,
                TableId = x.TableId,
                TableNo = x.Table?.TableNo ?? 0,
                OrderDate = x.OrderDate,
                TotalPrice = x.TotalPrice,
                StatusOrder = x.StatusOrder,
                StatusPayment = x.StatusPayment,
                ProductCount = x.OrderDetails?.Count ?? 0,

                Products = orderDetails
                    .Where(d => d.OrderId == x.Id)
                    .Select(d => new OrderProductDto
                    {
                        ProductName = d.Products.Name,
                        Quantity = d.Quantity
                    })
                    .ToList()

            }).ToList();
        }





        public async Task<OrderUpdateDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Sipariş aranıyor. Id:{Id}",
                id);



            var order = await _orderRepository.GetByIdAsync(id);



            if (order == null)
            {
                _logger.LogWarning(
                    "Sipariş bulunamadı. Id:{Id}",
                    id);

                return null;
            }



            return _mapper.Map<OrderUpdateDto>(order);
        }





        public async Task<bool> CreateAsync(OrderCreateDto dto)
        {
            _logger.LogInformation(
                "Yeni sipariş oluşturuluyor. TableId:{TableId}",
                dto.TableId);



            var table =
                await _tableRepository.GetByIdAsync(dto.TableId);



            if (table == null)
            {
                _logger.LogWarning(
                    "Masa bulunamadı. TableId:{TableId}",
                    dto.TableId);

                return false;
            }



            if (table.IsOccupied)
            {
                _logger.LogWarning(
                    "Masa zaten dolu. TableId:{TableId}",
                    dto.TableId);


                throw new InvalidOperationException(
                    "Bu masa zaten dolu, yeni sipariş açılamaz.");
            }




            Orders order = new Orders
            {
                TableId = dto.TableId,
                OrderDate = DateTime.Now,
                TotalPrice = 0,
                StatusOrder = false,
                StatusPayment = false
            };



            await _orderRepository.AddAsync(order);



            table.IsOccupied = true;

            await _tableRepository.UpdateAsync(table);



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş oluşturuldu. OrderId:{Id}",
                order.Id);



            return true;
        }





        public async Task<bool> UpdateAsync(OrderUpdateDto dto)
        {
            _logger.LogInformation(
                "Sipariş güncelleniyor. Id:{Id}",
                dto.Id);



            var order =
                await _orderRepository.GetByIdAsync(dto.Id);



            if (order == null)
            {
                _logger.LogWarning(
                    "Güncellenecek sipariş bulunamadı. Id:{Id}",
                    dto.Id);

                return false;
            }



            _mapper.Map(dto, order);



            await _orderRepository.UpdateAsync(order);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş güncellendi. Id:{Id}",
                dto.Id);



            return true;
        }





        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Sipariş siliniyor. Id:{Id}",
                id);



            var order =
                await _orderRepository.GetByIdAsync(id);



            if (order == null)
            {
                _logger.LogWarning(
                    "Silinecek sipariş bulunamadı. Id:{Id}",
                    id);

                return false;
            }



            await _orderRepository.DeleteAsync(id);


            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş silindi. Id:{Id}",
                id);



            return true;
        }





        public async Task<bool> UpdateStatusAsync(OrderUpdateDto dto)
        {
            _logger.LogInformation(
                "Sipariş durumu güncelleniyor. Id:{Id}",
                dto.Id);



            var order =
                await _orderRepository.GetByIdAsync(dto.Id);



            if (order == null)
            {
                _logger.LogWarning(
                    "Sipariş bulunamadı. Id:{Id}",
                    dto.Id);

                return false;
            }



            order.StatusOrder = dto.StatusOrder;
            order.StatusPayment = dto.StatusPayment;



            await _orderRepository.UpdateAsync(order);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş durumu güncellendi. Id:{Id}",
                dto.Id);



            return true;
        }





        public async Task<DailySalesReportDto> GetDailySalesReportAsync(
            DailySalesReportRequestDto request)
        {
            _logger.LogInformation(
                "Günlük satış raporu hazırlanıyor. Start:{Start}, End:{End}",
                request.StartDateTime,
                request.EndDateTime);



            var orderDetails =
                await _orderDetailsRepository.GetAllAsync(
                    x => x.Products,
                    x => x.Orders);



            var filteredData =
                orderDetails.Where(x =>
                    x.Orders.OrderDate >= request.StartDateTime &&
                    x.Orders.OrderDate <= request.EndDateTime &&
                    x.Orders.StatusPayment);



            var products =
                filteredData
                .GroupBy(x => new
                {
                    x.ProductId,
                    ProductName = x.Products.Name
                })
                .Select(g => new DailyProductReportDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Quantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.TotalPrice)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToList();



            _logger.LogInformation(
                "Satış raporu hazırlandı. Toplam:{Total}",
                products.Sum(x => x.TotalAmount));



            return new DailySalesReportDto
            {
                DailyTotalAmount =
                    products.Sum(x => x.TotalAmount),

                Products = products
            };
        }
    }
}