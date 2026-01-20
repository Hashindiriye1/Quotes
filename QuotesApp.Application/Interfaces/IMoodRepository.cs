using QuotesApp.Domain.Entities;

namespace QuotesApp.Application.Interfaces;

public interface IMoodRepository
{
    Task<IEnumerable<Mood>> GetAllAsync();
    Task<Mood?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
}
