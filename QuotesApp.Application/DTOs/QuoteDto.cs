namespace QuotesApp.Application.DTOs;

public class QuoteDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int MoodId { get; set; }
    public string MoodName { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
}
