using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;


namespace Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RoleService> _logger;



        public RoleService(
            IGenericRepository<Role> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<RoleService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }






        public async Task<List<RoleDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Rol listesi getiriliyor.");


            var roles =
                await _repository.GetAllAsync();



            _logger.LogInformation(
                "{Count} adet rol bulundu.",
                roles.Count);



            return _mapper.Map<List<RoleDto>>(roles);
        }







        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Rol aranıyor. Id:{Id}",
                id);



            var role =
                await _repository.GetByIdAsync(id);



            if (role == null)
            {
                _logger.LogWarning(
                    "Rol bulunamadı. Id:{Id}",
                    id);

                return null;
            }



            return _mapper.Map<RoleDto>(role);
        }








        public async Task<RoleDto> AddAsync(RoleDto dto)
        {
            _logger.LogInformation(
                "Yeni rol oluşturuluyor. Name:{Name}",
                dto.Name);



            var role =
                _mapper.Map<Role>(dto);



            await _repository.AddAsync(role);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rol oluşturuldu. Id:{Id}",
                role.Id);



            return _mapper.Map<RoleDto>(role);
        }









        public async Task<bool> UpdateAsync(RoleDto dto)
        {
            _logger.LogInformation(
                "Rol güncelleniyor. Id:{Id}",
                dto.Id);



            var role =
                await _repository.GetByIdAsync(dto.Id);



            if (role == null)
            {
                _logger.LogWarning(
                    "Güncellenecek rol bulunamadı. Id:{Id}",
                    dto.Id);


                return false;
            }




            _mapper.Map(dto, role);



            await _repository.UpdateAsync(role);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rol güncellendi. Id:{Id}",
                dto.Id);



            return true;
        }








        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Rol siliniyor. Id:{Id}",
                id);



            var role =
                await _repository.GetByIdAsync(id);



            if (role == null)
            {
                _logger.LogWarning(
                    "Silinecek rol bulunamadı. Id:{Id}",
                    id);


                return false;
            }



            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "Rol silindi. Id:{Id}",
                id);



            return true;
        }

    }
}