using Application.InterfacesServices;
using Application.ModelDTO;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class OrderDetailsService : IOrderDetailsService
    {
        private readonly IGenericRepository<OrderDetails> _repository;
        private readonly IGenericRepository<Products> _productRepository;
        private readonly IGenericRepository<Orders> _orderRepository;
        private readonly IGenericRepository<Stocks> _stockRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderDetailsService> _logger;


        public OrderDetailsService(
            IGenericRepository<OrderDetails> repository,
            IGenericRepository<Products> productRepository,
            IGenericRepository<Orders> orderRepository,
            IGenericRepository<Stocks> stockRepository,
            IUnitOfWork unitOfWork,
            ILogger<OrderDetailsService> logger)
        {
            _repository = repository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _stockRepository = stockRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        public async Task<List<OrderDetailListDto>> GetAllAsync()
        {
            _logger.LogInformation("Sipariş detayları getiriliyor.");

            var details = await _repository.GetAllAsync(x => x.Products);


            _logger.LogInformation(
                "{Count} adet sipariş detayı bulundu.",
                details.Count);


            return details.Select(x => new OrderDetailListDto
            {
                Id = x.Id,
                OrderId = x.OrderId,
                ProductId = x.ProductId,
                ProductName = x.Products != null ? x.Products.Name : string.Empty,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalPrice = x.TotalPrice
            }).ToList();
        }



        public async Task<OrderDetailsUpdateDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Sipariş detayı aranıyor. Id:{Id}",
                id);


            var detail = await _repository.GetByIdAsync(id);


            if (detail == null)
            {
                _logger.LogWarning(
                    "Sipariş detayı bulunamadı. Id:{Id}",
                    id);

                return null;
            }


            return new OrderDetailsUpdateDto
            {
                Id = detail.Id,
                Quantity = detail.Quantity
            };
        }




        public async Task<bool> AddAsync(OrderDetailsDto dto)
        {
            _logger.LogInformation(
                "Sipariş detay ekleme işlemi başladı. ProductId:{ProductId}, OrderId:{OrderId}",
                dto.ProductId,
                dto.OrderId);


            var product = await _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                _logger.LogWarning(
                    "Ürün bulunamadı. ProductId:{ProductId}",
                    dto.ProductId);

                return false;
            }



            var order = await _orderRepository.GetByIdAsync(dto.OrderId);

            if (order == null)
            {
                _logger.LogWarning(
                    "Sipariş bulunamadı. OrderId:{OrderId}",
                    dto.OrderId);

                return false;
            }



            // Stok kontrolü sadece StockStatus aktif ise yapılır
            Stocks stock = null;

            if (product.StockStatus)
            {
                stock = await GetStockByProductIdAsync(dto.ProductId);


                if (stock == null)
                {
                    _logger.LogWarning(
                        "Stok kaydı bulunamadı. ProductId:{ProductId}",
                        dto.ProductId);

                    throw new InvalidOperationException(
                        "Bu ürün için stok kaydı bulunamadı.");
                }



                if (stock.Quantity < dto.Quantity)
                {
                    _logger.LogWarning(
                        "Yetersiz stok. Mevcut:{Current}, İstenen:{Requested}",
                        stock.Quantity,
                        dto.Quantity);


                    throw new InvalidOperationException(
                        $"Yetersiz stok. Mevcut stok:{stock.Quantity}");
                }
            }



            var detail = new OrderDetails
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
                TotalPrice = dto.Quantity * product.Price
            };



            await _repository.AddAsync(detail);



            order.TotalPrice += detail.TotalPrice;

            await _orderRepository.UpdateAsync(order);



            // Sadece stok takibi açık ürünlerde stok düş
            if (product.StockStatus)
            {
                stock.Quantity -= dto.Quantity;

                await _stockRepository.UpdateAsync(stock);


                await SyncProductActiveStatus(product, stock.Quantity);
            }



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş detayı eklendi. DetailId:{Id}",
                detail.Id);


            return true;
        }





        public async Task<bool> UpdateAsync(OrderDetailsUpdateDto dto)
        {
            _logger.LogInformation(
                "Sipariş detayı güncelleniyor. Id:{Id}",
                dto.Id);


            var detail = await _repository.GetByIdAsync(dto.Id);


            if (detail == null)
            {
                _logger.LogWarning(
                    "Sipariş detayı bulunamadı. Id:{Id}",
                    dto.Id);

                return false;
            }



            var product = await _productRepository.GetByIdAsync(detail.ProductId);


            if (product == null)
            {
                _logger.LogWarning(
                    "Ürün bulunamadı. ProductId:{ProductId}",
                    detail.ProductId);

                return false;
            }



            var order = await _orderRepository.GetByIdAsync(detail.OrderId);


            if (order == null)
            {
                _logger.LogWarning(
                    "Sipariş bulunamadı. OrderId:{OrderId}",
                    detail.OrderId);

                return false;
            }



            Stocks stock = null;



            // Sadece stok takipli ürünlerde stok kontrolü yapılır
            if (product.StockStatus)
            {
                stock = await GetStockByProductIdAsync(detail.ProductId);


                if (stock == null)
                {
                    _logger.LogWarning(
                        "Stok kaydı bulunamadı. ProductId:{ProductId}",
                        detail.ProductId);

                    throw new InvalidOperationException(
                        "Bu ürün için stok kaydı bulunamadı.");
                }



                decimal quantityDiff = dto.Quantity - detail.Quantity;



                // Ürün miktarı artırılıyorsa stok kontrol edilir
                if (quantityDiff > 0 && stock.Quantity < quantityDiff)
                {
                    _logger.LogWarning(
                        "Güncelleme için stok yetersiz. Mevcut:{Current}, İstenen:{Requested}",
                        stock.Quantity,
                        quantityDiff);


                    throw new InvalidOperationException(
                        $"Yetersiz stok. Mevcut stok:{stock.Quantity}");
                }



                // Artışta stok düşer, azalışta stok geri gelir
                stock.Quantity -= quantityDiff;


                await _stockRepository.UpdateAsync(stock);
            }



            decimal oldTotalPrice = detail.TotalPrice;



            detail.Quantity = dto.Quantity;
            detail.TotalPrice = detail.Quantity * detail.UnitPrice;



            await _repository.UpdateAsync(detail);



            order.TotalPrice =
                order.TotalPrice - oldTotalPrice + detail.TotalPrice;



            await _orderRepository.UpdateAsync(order);



            // Sadece stok takipli ürünlerde aktiflik kontrolü yapılır
            if (product.StockStatus && stock != null)
            {
                await SyncProductActiveStatus(product, stock.Quantity);
            }



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş detayı güncellendi. Id:{Id}",
                dto.Id);


            return true;
        }





        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Sipariş detayı siliniyor. Id:{Id}",
                id);



            var detail = await _repository.GetByIdAsync(id);



            if (detail == null)
            {
                _logger.LogWarning(
                    "Silinecek sipariş detayı bulunamadı. Id:{Id}",
                    id);

                return false;
            }



            var order =
                await _orderRepository.GetByIdAsync(detail.OrderId);



            if (order != null)
            {
                order.TotalPrice -= detail.TotalPrice;
                await _orderRepository.UpdateAsync(order);
            }



            var stock =
                await GetStockByProductIdAsync(detail.ProductId);



            if (stock != null)
            {
                stock.Quantity += detail.Quantity;

                await _stockRepository.UpdateAsync(stock);



                var product =
                    await _productRepository.GetByIdAsync(detail.ProductId);



                if (product != null)
                    await SyncProductActiveStatus(product, stock.Quantity);
            }



            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Sipariş detayı silindi. Id:{Id}",
                id);



            return true;
        }




        private async Task<Stocks?> GetStockByProductIdAsync(int productId)
        {
            var stocks = await _stockRepository.GetAllAsync();

            return stocks.FirstOrDefault(
                x => x.ProductId == productId);
        }




        private async Task SyncProductActiveStatus(
            Products product,
            decimal quantity)
        {
            product.IsActive = quantity > 0;

            await _productRepository.UpdateAsync(product);


            _logger.LogInformation(
                "Ürün aktiflik durumu güncellendi. ProductId:{Id}, Active:{Status}",
                product.Id,
                product.IsActive);
        }
    }
}