using Application.ModelDTO;

public interface IExpenseService
{
    Task<List<ExpenseDto>> GetAllAsync();

    Task<ExpenseDto?> GetByIdAsync(int id);

    Task<ExpenseDto> AddAsync(ExpenseDto dto);

    Task UpdateAsync(int id, ExpenseDto dto);

    Task DeleteAsync(int id);
}