using FinanceControl.Domain;
using FinanceControl.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Services;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext _db;
    public ExpenseService(AppDbContext db) => _db = db;

    public Task<List<Expense>> GetAllAsync() =>
        _db.Expenses.Include(e => e.Category)
            .AsNoTracking()
            .OrderByDescending(e => e.Date)
            .ToListAsync();

    public Task<Expense?> GetByIdAsync(int id) =>
        _db.Expenses.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Expense> CreateAsync(Expense e)
    {
        _db.Expenses.Add(e);
        await _db.SaveChangesAsync();
        return e;
    }

    public async Task<bool> UpdateAsync(Expense e)
    {
        _db.Expenses.Update(e);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var e = await _db.Expenses.FindAsync(id);
        if (e is null) return false;
        _db.Expenses.Remove(e);
        return await _db.SaveChangesAsync() > 0;
    }

    public Task<List<Expense>> GetByCategoryAsync(int categoryId) =>
        _db.Expenses.Where(e => e.CategoryId == categoryId)
            .Include(e => e.Category)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
}
