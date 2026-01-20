using QuotesApp.Application.DTOs;
using QuotesApp.Application.Interfaces;
using QuotesApp.Application.Mappings;
using QuotesApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace QuotesApp.Application.Services;

public class QuoteService : IQuoteService
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IMoodRepository _moodRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<QuoteService> _logger;

    public QuoteService(
        IQuoteRepository quoteRepository,
        IMoodRepository moodRepository,
        ICategoryRepository categoryRepository,
        ILogger<QuoteService> logger)
    {
        _quoteRepository = quoteRepository;
        _moodRepository = moodRepository;
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<QuoteDto>> GetAllQuotesAsync()
    {
        _logger.LogInformation("Getting all quotes");
        var quotes = await _quoteRepository.GetAllAsync();
        return quotes.Select(q => q.ToDto());
    }

    public async Task<QuoteDto?> GetQuoteByIdAsync(int id)
    {
        _logger.LogInformation("Getting quote with ID: {QuoteId}", id);
        var quote = await _quoteRepository.GetByIdAsync(id);
        return quote?.ToDto();
    }

    public async Task<IEnumerable<QuoteDto>> GetQuotesByMoodAsync(int moodId)
    {
        _logger.LogInformation("Getting quotes for mood ID: {MoodId}", moodId);
        var quotes = await _quoteRepository.GetByMoodIdAsync(moodId);
        return quotes.Select(q => q.ToDto());
    }

    public async Task<QuoteDto> CreateQuoteAsync(CreateQuoteDto createQuoteDto)
    {
        _logger.LogInformation("Creating new quote");
        
        // Validate mood exists
        var mood = await _moodRepository.GetByIdAsync(createQuoteDto.MoodId);
        if (mood == null)
        {
            _logger.LogWarning("Mood with ID {MoodId} not found", createQuoteDto.MoodId);
            throw new ArgumentException($"Mood with ID {createQuoteDto.MoodId} not found");
        }
        
        // Validate categories exist
        var categories = new List<Category>();
        if (createQuoteDto.CategoryIds.Any())
        {
            categories = (await _categoryRepository.GetByIdsAsync(createQuoteDto.CategoryIds)).ToList();
            if (categories.Count != createQuoteDto.CategoryIds.Count)
            {
                _logger.LogWarning("Some categories not found");
                throw new ArgumentException("One or more categories not found");
            }
        }
        
        var quote = createQuoteDto.ToEntity(mood, categories);
        var createdQuote = await _quoteRepository.AddAsync(quote);
        
        _logger.LogInformation("Quote created with ID: {QuoteId}", createdQuote.Id);
        return createdQuote.ToDto();
    }

    public async Task<QuoteDto?> UpdateQuoteAsync(int id, UpdateQuoteDto updateQuoteDto)
    {
        _logger.LogInformation("Updating quote with ID: {QuoteId}", id);
        
        var quote = await _quoteRepository.GetByIdAsync(id);
        if (quote == null)
        {
            _logger.LogWarning("Quote with ID {QuoteId} not found", id);
            return null;
        }
        
        // Validate mood exists
        var mood = await _moodRepository.GetByIdAsync(updateQuoteDto.MoodId);
        if (mood == null)
        {
            _logger.LogWarning("Mood with ID {MoodId} not found", updateQuoteDto.MoodId);
            throw new ArgumentException($"Mood with ID {updateQuoteDto.MoodId} not found");
        }
        
        // Validate categories exist
        var categories = new List<Category>();
        if (updateQuoteDto.CategoryIds.Any())
        {
            categories = (await _categoryRepository.GetByIdsAsync(updateQuoteDto.CategoryIds)).ToList();
            if (categories.Count != updateQuoteDto.CategoryIds.Count)
            {
                _logger.LogWarning("Some categories not found");
                throw new ArgumentException("One or more categories not found");
            }
        }
        
        quote.UpdateEntity(updateQuoteDto, mood, categories);
        var updatedQuote = await _quoteRepository.UpdateAsync(quote);
        
        _logger.LogInformation("Quote with ID {QuoteId} updated", id);
        return updatedQuote.ToDto();
    }

    public async Task<bool> DeleteQuoteAsync(int id)
    {
        _logger.LogInformation("Deleting quote with ID: {QuoteId}", id);
        var result = await _quoteRepository.DeleteAsync(id);
        
        if (result)
        {
            _logger.LogInformation("Quote with ID {QuoteId} deleted", id);
        }
        else
        {
            _logger.LogWarning("Quote with ID {QuoteId} not found for deletion", id);
        }
        
        return result;
    }
}
