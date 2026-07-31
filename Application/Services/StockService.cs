using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class StockService : IStockService
    {
        private readonly IGenericRepository<Stocks> _repository;
        private readonly IGenericRepository<Products> _productRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StockService> _logger;


        public StockService(
            IGenericRepository<Stocks> repository,
            IGenericRepository<Products> productRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<StockService> logger)
        {
            _repository = repository;
            _productRepository = productRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }







        public async Task<List<StockListDto>> GetAllStocks()
        {
            _logger.LogInformation(
                "Stok listesi getiriliyor.");


            var stocks =
                await _repository.GetAllAsync(
                    x => x.Products);



            _logger.LogInformation(
                "{Count} adet stok kaydı bulundu.",
                stocks.Count);



            return _mapper.Map<List<StockListDto>>(stocks);
        }








        public async Task<StockDto?> GetById(int id)
        {
            _logger.LogInformation(
                "Stok kaydı aranıyor. Id:{Id}",
                id);



            var stock =
                await _repository.GetByIdAsync(id);



            if (stock == null)
            {
                _logger.LogWarning(
                    "Stok kaydı bulunamadı. Id:{Id}",
                    id);


                return null;
            }



            return _mapper.Map<StockDto>(stock);
        }








        public async Task<StockDto> AddAsync(
            StockDto dto)
        {
            _logger.LogInformation(
                "Stok ekleme işlemi başladı. ProductId:{ProductId}",
                dto.ProductId);



            var product =
                await _productRepository.GetByIdAsync(dto.ProductId);



            if (product == null)
            {
                _logger.LogWarning(
                    "Stok eklenecek ürün bulunamadı. ProductId:{ProductId}",
                    dto.ProductId);



                throw new KeyNotFoundException(
                    "Ürün bulunamadı.");
            }






            if (!product.StockStatus)
            {
                _logger.LogWarning(
                    "Ürün stok işlemine kapalı. ProductId:{ProductId}",
                    dto.ProductId);



                throw new InvalidOperationException(
                    "Bu ürün için stok girişi yapılamaz.");
            }






            var stock =
                _mapper.Map<Stocks>(dto);



            await _repository.AddAsync(stock);



            await SyncProductActiveStatus(
                product,
                dto.Quantity);



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Stok oluşturuldu. StockId:{Id}",
                stock.Id);



            return _mapper.Map<StockDto>(stock);
        }








        public async Task UpdateAsync(
            StockUpdateDto dto)
        {
            _logger.LogInformation(
                "Stok güncelleniyor. Id:{Id}",
                dto.Id);



            var stock =
                await _repository.GetByIdAsync(dto.Id);



            if (stock == null)
            {
                _logger.LogWarning(
                    "Güncellenecek stok bulunamadı. Id:{Id}",
                    dto.Id);



                throw new KeyNotFoundException(
                    "Stok kaydı bulunamadı.");
            }





            stock.Quantity = dto.Quantity;
            stock.ProductId = dto.ProductId;



            await _repository.UpdateAsync(stock);



            var product =
                await _productRepository.GetByIdAsync(dto.ProductId);



            if (product != null)
            {
                await SyncProductActiveStatus(
                    product,
                    dto.Quantity);
            }



            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Stok güncellendi. Id:{Id}",
                dto.Id);
        }








        public async Task DeleteAsync(
            int id)
        {
            _logger.LogInformation(
                "Stok siliniyor. Id:{Id}",
                id);



            var stock =
                await _repository.GetByIdAsync(id);



            if (stock == null)
            {
                _logger.LogWarning(
                    "Silinecek stok bulunamadı. Id:{Id}",
                    id);



                throw new KeyNotFoundException(
                    "Stok kaydı bulunamadı.");
            }






            var productId = stock.ProductId;



            await _repository.DeleteAsync(id);



            var product =
                await _productRepository.GetByIdAsync(productId);



            if (product != null)
            {
                product.IsActive = false;

                await _productRepository.UpdateAsync(product);
            }




            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Stok silindi. Id:{Id}",
                id);
        }








        private async Task SyncProductActiveStatus(
            Products product,
            decimal quantity)
        {
            product.IsActive = quantity > 0;

            await _productRepository.UpdateAsync(product);
        }
    }
}