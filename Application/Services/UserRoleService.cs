using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;


namespace Application.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IGenericRepository<UserRole> _repository;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserRoleService> _logger;



        public UserRoleService(
            IGenericRepository<UserRole> repository,
            IGenericRepository<User> userRepository,
            IGenericRepository<Role> roleRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<UserRoleService> logger)
        {
            _repository = repository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }







        public async Task<List<UserRoleDto>> GetAllAsync()
        {
            _logger.LogInformation(
                "Tüm kullanıcı rolleri getiriliyor.");


            var userRoles =
                await _repository.GetAllAsync(
                    x => x.User,
                    x => x.Role);



            _logger.LogInformation(
                "{Count} adet kullanıcı rolü bulundu.",
                userRoles.Count);



            return _mapper.Map<List<UserRoleDto>>(userRoles);
        }








        public async Task<UserRoleDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "UserRole aranıyor. Id:{Id}",
                id);



            var userRole =
                await _repository.GetByIdAsync(id);



            if (userRole == null)
            {
                _logger.LogWarning(
                    "UserRole bulunamadı. Id:{Id}",
                    id);

                return null;
            }



            return _mapper.Map<UserRoleDto>(userRole);
        }









        public async Task<List<UserRoleDto>> GetByUserIdAsync(int userId)
        {
            _logger.LogInformation(
                "Kullanıcının rolleri getiriliyor. UserId:{UserId}",
                userId);



            var userRoles =
                await _repository.FindAsync(
                    x => x.User_Id == userId);



            return _mapper.Map<List<UserRoleDto>>(userRoles);
        }









        public async Task<UserRoleDto> AddAsync(UserRoleCreateDto dto)
        {
            _logger.LogInformation(
                "Kullanıcıya rol atanıyor. UserId:{UserId} RoleId:{RoleId}",
                dto.User_Id,
                dto.Role_Id);



            var user =
                await _userRepository.GetByIdAsync(dto.User_Id);



            if (user == null)
            {
                _logger.LogWarning(
                    "Kullanıcı bulunamadı. UserId:{UserId}",
                    dto.User_Id);


                throw new KeyNotFoundException(
                    "Kullanıcı bulunamadı.");
            }




            var role =
                await _roleRepository.GetByIdAsync(dto.Role_Id);



            if (role == null)
            {
                _logger.LogWarning(
                    "Rol bulunamadı. RoleId:{RoleId}",
                    dto.Role_Id);


                throw new KeyNotFoundException(
                    "Rol bulunamadı.");
            }






            var exist =
                await _repository.FirstOrDefaultAsync(
                    x => x.User_Id == dto.User_Id &&
                         x.Role_Id == dto.Role_Id);



            if (exist != null)
            {
                _logger.LogWarning(
                    "Kullanıcıda bu rol zaten var. UserId:{UserId} RoleId:{RoleId}",
                    dto.User_Id,
                    dto.Role_Id);


                throw new InvalidOperationException(
                    "Kullanıcıda bu rol zaten mevcut.");
            }






            var userRole = new UserRole
            {
                User_Id = dto.User_Id,
                Role_Id = dto.Role_Id
            };



            await _repository.AddAsync(userRole);


            await _unitOfWork.SaveChangesAsync();




            _logger.LogInformation(
                "UserRole oluşturuldu. Id:{Id}",
                userRole.Id);



            return new UserRoleDto
            {
                Id = userRole.Id,
                User_Id = userRole.User_Id,
                Role_Id = userRole.Role_Id,
                UserName = user.UserName,
                RoleName = role.Name
            };
        }









        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation(
                "UserRole siliniyor. Id:{Id}",
                id);



            var userRole =
                await _repository.GetByIdAsync(id);



            if (userRole == null)
            {
                _logger.LogWarning(
                    "UserRole bulunamadı. Id:{Id}",
                    id);


                return false;
            }



            await _repository.DeleteAsync(id);


            await _unitOfWork.SaveChangesAsync();



            _logger.LogInformation(
                "UserRole silindi. Id:{Id}",
                id);



            return true;
        }
    }
}