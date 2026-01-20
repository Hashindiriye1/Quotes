using QuotesApp.Domain.Entities;

namespace QuotesApp.Application.Interfaces;

public interface IQuoteRepository
{
    Task<IEnumerable<Quote>> GetAllAsync();
    Task<Quote?> GetByIdAsync(int id);
    Task<IEnumerable<Quote>> GetByMoodIdAsync(int moodId);
    Task<Quote> AddAsync(Quote quote);
    Task<Quote> UpdateAsync(Quote quote);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
