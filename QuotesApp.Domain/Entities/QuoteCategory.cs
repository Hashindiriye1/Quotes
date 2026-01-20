namespace QuotesApp.Domain.Entities;

// Join table för Many-to-Many relation mellan Quote och Category
public class QuoteCategory
{
    public int QuoteId { get; set; }
    public Quote Quote { get; set; } = null!;
    
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
