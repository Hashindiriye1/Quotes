using QuotesApp.Domain.Entities;

namespace QuotesApp.Application.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<IEnumerable<Category>> GetByIdsAsync(IEnumerable<int> ids);
}
