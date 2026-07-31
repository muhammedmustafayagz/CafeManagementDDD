using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IGenericRepository<ProductCategories> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProductCategoryService> _logger;


        public ProductCategoryService(
            IGenericRepository<ProductCategories> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<ProductCategoryService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }





        public async Task<List<ProductCategoryDto>> GetAllProductCategories()
        {
            _logger.LogInformation(
                "Ürün kategorileri getiriliyor.");


            var categories =
                await _repository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet kategori bulundu.",
                categories.Count);



            return _mapper.Map<List<ProductCategoryDto>>(categories);
        }






        public async Task<ProductCategoryDto?> GetById(int id)
        {
            _logger.LogInformation(
                "Kategori aranıyor. Id:{Id}",
                id);



            var category =
                await _repository.GetByIdAsync(id);



            if (category == null)
            {
                _logger.LogWarning(
                    "Kategori bulunamadı. Id:{Id}",
                    id);

                return null;
            }



            return _mapper.Map<ProductCategoryDto>(category);
        }







        public async Task<ProductCategoryDto> AddAsync(
            ProductCategoryDto dto)
        {
            _logger.LogInformation(
                "Yeni kategori oluşturuluyor. Name:{Name}",
                dto.Name);



            var category =
                _mapper.Map<ProductCategories>(dto);



            await _repository.AddAsync(category);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Kategori oluşturuldu. Id:{Id}",
                category.Id);



            return _mapper.Map<ProductCategoryDto>(category);
        }








        public async Task UpdateAsync(
            ProductCategoryUpdateDto updateDto)
        {
            _logger.LogInformation(
                "Kategori güncelleniyor. Id:{Id}",
                updateDto.Id);



            var category =
                await _repository.GetByIdAsync(updateDto.Id);



            if (category == null)
            {
                _logger.LogWarning(
                    "Güncellenecek kategori bulunamadı. Id:{Id}",
                    updateDto.Id);


                throw new KeyNotFoundException(
                    "Kategori bulunamadı.");
            }




            _mapper.Map(updateDto, category);



            await _repository.UpdateAsync(category);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Kategori güncellendi. Id:{Id}",
                updateDto.Id);
        }








        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Kategori siliniyor. Id:{Id}",
                id);



            var category =
                await _repository.GetByIdAsync(id);



            if (category == null)
            {
                _logger.LogWarning(
                    "Silinecek kategori bulunamadı. Id:{Id}",
                    id);


                throw new KeyNotFoundException(
                    "Kategori bulunamadı.");
            }




            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Kategori silindi. Id:{Id}",
                id);
        }
    }
}