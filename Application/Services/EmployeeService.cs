using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IGenericRepository<Employee> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            IGenericRepository<Employee> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<EmployeeService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            _logger.LogInformation("Çalışan listesi getiriliyor.");

            var employees = await _repository.GetAllAsync();

            _logger.LogInformation("{Count} çalışan bulundu.", employees.Count);

            return _mapper.Map<List<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Çalışan aranıyor. Id:{Id}", id);

            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                _logger.LogWarning("Çalışan bulunamadı. Id:{Id}", id);
                return null;
            }

            _logger.LogInformation("Çalışan bulundu. Id:{Id}", id);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> AddAsync(EmployeeDto dto)
        {
            _logger.LogInformation("Yeni çalışan oluşturuluyor.");

            var employee = _mapper.Map<Employee>(dto);

            await _repository.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Çalışan başarıyla oluşturuldu. Id:{Id}", employee.Id);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task UpdateAsync(int id, EmployeeDto dto)
        {
            _logger.LogInformation("Çalışan güncelleniyor. Id:{Id}", id);

            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                _logger.LogWarning("Güncellenecek çalışan bulunamadı. Id:{Id}", id);
                throw new KeyNotFoundException("Çalışan bulunamadı.");
            }

            _mapper.Map(dto, employee);

            await _repository.UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Çalışan güncellendi. Id:{Id}", id);
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Çalışan siliniyor. Id:{Id}", id);

            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
            {
                _logger.LogWarning("Silinecek çalışan bulunamadı. Id:{Id}", id);
                throw new KeyNotFoundException("Çalışan bulunamadı.");
            }

            await _repository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Çalışan silindi. Id:{Id}", id);
        }
    }
}