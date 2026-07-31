using Application.InterfacesServices;
using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;
using Domain.InterfacesRepository;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IGenericRepository<Expense> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ExpenseService> _logger;


        public ExpenseService(
            IGenericRepository<Expense> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<ExpenseService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        public async Task<List<ExpenseDto>> GetAllAsync()
        {
            _logger.LogInformation("Gider listesi getiriliyor.");

            var expenses = await _repository.GetAllAsync();

            _logger.LogInformation(
                "{Count} adet gider bulundu.",
                expenses.Count);

            return _mapper.Map<List<ExpenseDto>>(expenses);
        }


        public async Task<ExpenseDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation(
                "Gider aranıyor. Id:{Id}",
                id);


            var expense = await _repository.GetByIdAsync(id);


            if (expense == null)
            {
                _logger.LogWarning(
                    "Gider bulunamadı. Id:{Id}",
                    id);

                return null;
            }


            _logger.LogInformation(
                "Gider bulundu. Id:{Id}",
                id);


            return _mapper.Map<ExpenseDto>(expense);
        }


        public async Task<ExpenseDto> AddAsync(ExpenseDto dto)
        {
            _logger.LogInformation(
                "Yeni gider oluşturuluyor.");


            var expense = _mapper.Map<Expense>(dto);


            await _repository.AddAsync(expense);

            await _unitOfWork.SaveChangesAsync();


            _logger.LogInformation(
                "Gider başarıyla oluşturuldu. Id:{Id}",
                expense.Id);


            return _mapper.Map<ExpenseDto>(expense);
        }


        public async Task UpdateAsync(int id, ExpenseDto dto)
        {
            _logger.LogInformation(
                "Gider güncelleniyor. Id:{Id}",
                id);


            var existingExpense = await _repository.GetByIdAsync(id);


            if (existingExpense == null)
            {
                _logger.LogWarning(
                    "Güncellenecek gider bulunamadı. Id:{Id}",
                    id);

                throw new KeyNotFoundException(
                    "Gider bulunamadı.");
            }


            _mapper.Map(dto, existingExpense);


            await _repository.UpdateAsync(existingExpense);

            await _unitOfWork.SaveChangesAsync();


            _logger.LogInformation(
                "Gider güncellendi. Id:{Id}",
                id);
        }


        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation(
                "Gider siliniyor. Id:{Id}",
                id);


            var expense = await _repository.GetByIdAsync(id);


            if (expense == null)
            {
                _logger.LogWarning(
                    "Silinecek gider bulunamadı. Id:{Id}",
                    id);

                throw new KeyNotFoundException(
                    "Gider bulunamadı.");
            }


            await _repository.DeleteAsync(id);

            await _unitOfWork.SaveChangesAsync();


            _logger.LogInformation(
                "Gider silindi. Id:{Id}",
                id);
        }
    }
}