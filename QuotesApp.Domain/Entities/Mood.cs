namespace QuotesApp.Domain.Entities;

public class Mood
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // One-to-Many: En mood kan ha många quotes
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
}
