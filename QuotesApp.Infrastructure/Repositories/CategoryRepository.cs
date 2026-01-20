using Microsoft.EntityFrameworkCore;
using QuotesApp.Application.Interfaces;
using QuotesApp.Domain.Entities;
using QuotesApp.Infrastructure.Data;

namespace QuotesApp.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly QuotesDbContext _context;

    public CategoryRepository(QuotesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Categories.AnyAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Category>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Categories
            .Where(c => ids.Contains(c.Id))
            .ToListAsync();
    }
}
