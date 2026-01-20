namespace QuotesApp.Domain.Entities;

public class Quote
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Many-to-One: En quote tillhör en mood
    public int MoodId { get; set; }
    public Mood Mood { get; set; } = null!;
    
    // Many-to-Many: En quote kan ha flera kategorier
    public ICollection<QuoteCategory> QuoteCategories { get; set; } = new List<QuoteCategory>();
}
