using FinanceControl.Domain;

namespace FinanceControl.Services;

public interface IExpenseService
{
    Task<List<Expense>> GetAllAsync();
    Task<Expense?> GetByIdAsync(int id);
    Task<Expense> CreateAsync(Expense e);
    Task<bool> UpdateAsync(Expense e);
    Task<bool> DeleteAsync(int id);
    Task<List<Expense>> GetByCategoryAsync(int categoryId);
}
