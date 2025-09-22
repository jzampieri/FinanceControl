using FinanceControl.Domain;

namespace FinanceControl.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> CreateAsync(Category c);
    Task<bool> UpdateAsync(Category c);
    Task<bool> DeleteAsync(int id);
}
