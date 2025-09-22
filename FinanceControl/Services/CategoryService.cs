using FinanceControl.Domain;
using FinanceControl.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    public CategoryService(AppDbContext db) => _db = db;

    public Task<List<Category>> GetAllAsync() =>
        _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _db.Categories.Include(c => c.Expenses).FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Category> CreateAsync(Category c)
    {
        _db.Categories.Add(c);
        await _db.SaveChangesAsync();
        return c;
    }

    public async Task<bool> UpdateAsync(Category c)
    {
        _db.Categories.Update(c);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return false;
        _db.Categories.Remove(c);
        return await _db.SaveChangesAsync() > 0;
    }
}
