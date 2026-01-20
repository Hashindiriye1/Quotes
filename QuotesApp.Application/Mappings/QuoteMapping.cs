using QuotesApp.Application.DTOs;
using QuotesApp.Domain.Entities;

namespace QuotesApp.Application.Mappings;

public static class QuoteMapping
{
    public static QuoteDto ToDto(this Quote quote)
    {
        return new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            CreatedAt = quote.CreatedAt,
            MoodId = quote.MoodId,
            MoodName = quote.Mood?.Name ?? string.Empty,
            Categories = quote.QuoteCategories
                .Select(qc => qc.Category.Name)
                .ToList()
        };
    }
    
    public static Quote ToEntity(this CreateQuoteDto dto, Mood mood, IEnumerable<Category> categories)
    {
        var quote = new Quote
        {
            Text = dto.Text,
            Author = dto.Author,
            MoodId = dto.MoodId,
            Mood = mood,
            CreatedAt = DateTime.UtcNow
        };
        
        quote.QuoteCategories = categories
            .Select(c => new QuoteCategory
            {
                Quote = quote,
                Category = c
            })
            .ToList();
        
        return quote;
    }
    
    public static void UpdateEntity(this Quote quote, UpdateQuoteDto dto, Mood mood, IEnumerable<Category> categories)
    {
        quote.Text = dto.Text;
        quote.Author = dto.Author;
        quote.MoodId = dto.MoodId;
        quote.Mood = mood;
        
        // Remove existing categories
        quote.QuoteCategories.Clear();
        
        // Add new categories
        quote.QuoteCategories = categories
            .Select(c => new QuoteCategory
            {
                Quote = quote,
                Category = c
            })
            .ToList();
    }
}
