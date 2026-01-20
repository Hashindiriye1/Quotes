namespace QuotesApp.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Many-to-Many: En kategori kan ha många quotes
    public ICollection<QuoteCategory> QuoteCategories { get; set; } = new List<QuoteCategory>();
}
