using System.ComponentModel.DataAnnotations;

namespace QuotesApp.Application.DTOs;

public class UpdateQuoteDto
{
    [Required(ErrorMessage = "Quote text is required")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Quote text must be between 5 and 1000 characters")]
    public string Text { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Author is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Author name must be between 1 and 200 characters")]
    public string Author { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Mood ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Mood ID must be a positive number")]
    public int MoodId { get; set; }
    
    public List<int> CategoryIds { get; set; } = new();
}
