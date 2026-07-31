using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class RecipesService : IRecipesService
    {
        private readonly IGenericRepository<Recipes> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RecipesService> _logger;


        public RecipesService(
            IGenericRepository<Recipes> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<RecipesService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }





        public async Task<List<RecipeListDto>> GetAllRecipes()
        {
            _logger.LogInformation(
                "Reçete listesi getiriliyor.");


            var recipes =
                await _repository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet reçete bulundu.",
                recipes.Count);



            return _mapper.Map<List<RecipeListDto>>(recipes);
        }








        public async Task<RecipesDto?> GetById(int id)
        {
            _logger.LogInformation(
                "Reçete aranıyor. Id:{Id}",
                id);



            var recipe =
                await _repository.GetByIdAsync(id);



            if (recipe == null)
            {
                _logger.LogWarning(
                    "Reçete bulunamadı. Id:{Id}",
                    id);


                return null;
            }



            return _mapper.Map<RecipesDto>(recipe);
        }








        public async Task<RecipesDto> AddAsync(
            RecipesDto dto)
        {
            _logger.LogInformation(
                "Yeni reçete oluşturuluyor.");


            var recipe =
                _mapper.Map<Recipes>(dto);



            await _repository.AddAsync(recipe);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Reçete oluşturuldu. Id:{Id}",
                recipe.Id);



            return _mapper.Map<RecipesDto>(recipe);
        }








        public async Task UpdateAsync(
            RecipesUpdateDto dto)
        {
            _logger.LogInformation(
                "Reçete güncelleniyor. Id:{Id}",
                dto.Id);



            var recipe =
                await _repository.GetByIdAsync(dto.Id);



            if (recipe == null)
            {
                _logger.LogWarning(
                    "Güncellenecek reçete bulunamadı. Id:{Id}",
                    dto.Id);



                throw new KeyNotFoundException(
                    "Reçete bulunamadı.");
            }




            _mapper.Map(dto, recipe);



            await _repository.UpdateAsync(recipe);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Reçete güncellendi. Id:{Id}",
                dto.Id);
        }








        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Reçete siliniyor. Id:{Id}",
                id);



            var recipe =
                await _repository.GetByIdAsync(id);



            if (recipe == null)
            {
                _logger.LogWarning(
                    "Silinecek reçete bulunamadı. Id:{Id}",
                    id);



                throw new KeyNotFoundException(
                    "Reçete bulunamadı.");
            }





            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Reçete silindi. Id:{Id}",
                id);
        }
    }
}