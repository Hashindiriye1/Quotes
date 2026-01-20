using QuotesApp.Application.DTOs;

namespace QuotesApp.Application.Interfaces;

public interface IQuoteService
{
    Task<IEnumerable<QuoteDto>> GetAllQuotesAsync();
    Task<QuoteDto?> GetQuoteByIdAsync(int id);
    Task<IEnumerable<QuoteDto>> GetQuotesByMoodAsync(int moodId);
    Task<QuoteDto> CreateQuoteAsync(CreateQuoteDto createQuoteDto);
    Task<QuoteDto?> UpdateQuoteAsync(int id, UpdateQuoteDto updateQuoteDto);
    Task<bool> DeleteQuoteAsync(int id);
}
