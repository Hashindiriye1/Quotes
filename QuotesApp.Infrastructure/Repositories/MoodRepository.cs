using Microsoft.EntityFrameworkCore;
using QuotesApp.Application.Interfaces;
using QuotesApp.Domain.Entities;
using QuotesApp.Infrastructure.Data;

namespace QuotesApp.Infrastructure.Repositories;

public class MoodRepository : IMoodRepository
{
    private readonly QuotesDbContext _context;

    public MoodRepository(QuotesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Mood>> GetAllAsync()
    {
        return await _context.Moods.ToListAsync();
    }

    public async Task<Mood?> GetByIdAsync(int id)
    {
        return await _context.Moods.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Moods.AnyAsync(m => m.Id == id);
    }
}
