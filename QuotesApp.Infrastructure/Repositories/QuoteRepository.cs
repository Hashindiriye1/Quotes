using Microsoft.EntityFrameworkCore;
using QuotesApp.Application.Interfaces;
using QuotesApp.Domain.Entities;
using QuotesApp.Infrastructure.Data;

namespace QuotesApp.Infrastructure.Repositories;

public class QuoteRepository : IQuoteRepository
{
    private readonly QuotesDbContext _context;

    public QuoteRepository(QuotesDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Quote>> GetAllAsync()
    {
        return await _context.Quotes
            .Include(q => q.Mood)
            .Include(q => q.QuoteCategories)
                .ThenInclude(qc => qc.Category)
            .ToListAsync();
    }

    public async Task<Quote?> GetByIdAsync(int id)
    {
        return await _context.Quotes
            .Include(q => q.Mood)
            .Include(q => q.QuoteCategories)
                .ThenInclude(qc => qc.Category)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<IEnumerable<Quote>> GetByMoodIdAsync(int moodId)
    {
        return await _context.Quotes
            .Include(q => q.Mood)
            .Include(q => q.QuoteCategories)
                .ThenInclude(qc => qc.Category)
            .Where(q => q.MoodId == moodId)
            .ToListAsync();
    }

    public async Task<Quote> AddAsync(Quote quote)
    {
        await _context.Quotes.AddAsync(quote);
        await _context.SaveChangesAsync();
        return quote;
    }

    public async Task<Quote> UpdateAsync(Quote quote)
    {
        _context.Quotes.Update(quote);
        await _context.SaveChangesAsync();
        
        // Reload with includes
        return await GetByIdAsync(quote.Id) ?? quote;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote == null)
            return false;

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Quotes.AnyAsync(q => q.Id == id);
    }
}
