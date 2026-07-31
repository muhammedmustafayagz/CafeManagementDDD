using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Products> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProductService> _logger;


        public ProductService(
            IGenericRepository<Products> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<ProductService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }





        public async Task<List<ProductListDto>> GetAllProducts()
        {
            _logger.LogInformation(
                "Ürün listesi getiriliyor.");


            var products =
                await _repository.GetAllAsync(
                    x => x.ProductCategories);



            _logger.LogInformation(
                "{Count} adet ürün bulundu.",
                products.Count);



            return _mapper.Map<List<ProductListDto>>(products);
        }







        public async Task<ProductDto?> GetById(int id)
        {
            _logger.LogInformation(
                "Ürün aranıyor. Id:{Id}",
                id);



            var product =
                await _repository.GetByIdAsync(id);



            if (product == null)
            {
                _logger.LogWarning(
                    "Ürün bulunamadı. Id:{Id}",
                    id);

                return null;
            }



            return _mapper.Map<ProductDto>(product);
        }








        public async Task<ProductDto> AddAsync(
            ProductDto dto)
        {
            _logger.LogInformation(
                "Yeni ürün oluşturuluyor. Name:{Name}",
                dto.Name);



            var product =
                _mapper.Map<Products>(dto);



            await _repository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Ürün oluşturuldu. Id:{Id}",
                product.Id);



            return _mapper.Map<ProductDto>(product);
        }








        //public async Task UpdateAsync(
        //    ProductDto dto)
        //{
        //    _logger.LogInformation(
        //        "Ürün güncelleniyor. Id:{Id}",
        //        dto.Id);



        //    var product =
        //        await _repository.GetByIdAsync(dto.Id);



        //    if (product == null)W
        //    {
        //        _logger.LogWarning(
        //            "Güncellenecek ürün bulunamadı. Id:{Id}",
        //            dto.Id);



        //        throw new KeyNotFoundException(
        //            "Ürün bulunamadı.");
        //    }





        //    _mapper.Map(dto, product);



        //    await _repository.UpdateAsync(product);

        //    await _unitOfWork.SaveChangesAsync();



        //    _logger.LogInformation(
        //        "Ürün güncellendi. Id:{Id}",
        //        dto.Id);
        //}








        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Ürün siliniyor. Id:{Id}",
                id);



            var product =
                await _repository.GetByIdAsync(id);



            if (product == null)
            {
                _logger.LogWarning(
                    "Silinecek ürün bulunamadı. Id:{Id}",
                    id);



                throw new KeyNotFoundException(
                    "Ürün bulunamadı.");
            }




            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Ürün silindi. Id:{Id}",
                id);
        }

        public Task UpdateAsync(ProductDto dto)
        {
            throw new NotImplementedException();
        }
    }
}