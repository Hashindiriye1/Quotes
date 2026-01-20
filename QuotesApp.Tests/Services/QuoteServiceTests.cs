using Moq;
using Microsoft.Extensions.Logging;
using QuotesApp.Application.DTOs;
using QuotesApp.Application.Interfaces;
using QuotesApp.Application.Services;
using QuotesApp.Domain.Entities;
using Xunit;

namespace QuotesApp.Tests.Services;

public class QuoteServiceTests
{
    private readonly Mock<IQuoteRepository> _quoteRepositoryMock;
    private readonly Mock<IMoodRepository> _moodRepositoryMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<ILogger<QuoteService>> _loggerMock;
    private readonly QuoteService _quoteService;

    public QuoteServiceTests()
    {
        _quoteRepositoryMock = new Mock<IQuoteRepository>();
        _moodRepositoryMock = new Mock<IMoodRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _loggerMock = new Mock<ILogger<QuoteService>>();
        _quoteService = new QuoteService(
            _quoteRepositoryMock.Object,
            _moodRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task GetAllQuotesAsync_ReturnsAllQuotes()
    {
        // Arrange
        var quotes = new List<Quote>
        {
            new Quote { Id = 1, Text = "Test quote 1", Author = "Author 1", MoodId = 1, Mood = new Mood { Id = 1, Name = "Glad" } },
            new Quote { Id = 2, Text = "Test quote 2", Author = "Author 2", MoodId = 2, Mood = new Mood { Id = 2, Name = "Ledsen" } }
        };
        _quoteRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(quotes);

        // Act
        var result = await _quoteService.GetAllQuotesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _quoteRepositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetQuoteByIdAsync_ExistingId_ReturnsQuote()
    {
        // Arrange
        var quote = new Quote
        {
            Id = 1,
            Text = "Test quote",
            Author = "Test Author",
            MoodId = 1,
            Mood = new Mood { Id = 1, Name = "Glad" }
        };
        _quoteRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);

        // Act
        var result = await _quoteService.GetQuoteByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test quote", result.Text);
        Assert.Equal("Test Author", result.Author);
        _quoteRepositoryMock.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetQuoteByIdAsync_NonExistingId_ReturnsNull()
    {
        // Arrange
        _quoteRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Quote?)null);

        // Act
        var result = await _quoteService.GetQuoteByIdAsync(999);

        // Assert
        Assert.Null(result);
        _quoteRepositoryMock.Verify(r => r.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task CreateQuoteAsync_ValidData_CreatesQuote()
    {
        // Arrange
        var mood = new Mood { Id = 1, Name = "Glad", Description = "Happy mood" };
        var category = new Category { Id = 1, Name = "Motivation" };
        var createDto = new CreateQuoteDto
        {
            Text = "New quote",
            Author = "New Author",
            MoodId = 1,
            CategoryIds = new List<int> { 1 }
        };

        _moodRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(mood);
        _categoryRepositoryMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new List<Category> { category });

        var savedQuote = new Quote
        {
            Id = 1,
            Text = "New quote",
            Author = "New Author",
            MoodId = 1,
            Mood = mood
        };

        _quoteRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Quote>())).ReturnsAsync(savedQuote);

        // Act
        var result = await _quoteService.CreateQuoteAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New quote", result.Text);
        Assert.Equal("New Author", result.Author);
        _moodRepositoryMock.Verify(r => r.GetByIdAsync(1), Times.Once);
        _quoteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Quote>()), Times.Once);
    }

    [Fact]
    public async Task CreateQuoteAsync_InvalidMoodId_ThrowsArgumentException()
    {
        // Arrange
        var createDto = new CreateQuoteDto
        {
            Text = "New quote",
            Author = "New Author",
            MoodId = 999,
            CategoryIds = new List<int>()
        };

        _moodRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Mood?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _quoteService.CreateQuoteAsync(createDto));
        _moodRepositoryMock.Verify(r => r.GetByIdAsync(999), Times.Once);
        _quoteRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Quote>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuoteAsync_ExistingQuote_UpdatesQuote()
    {
        // Arrange
        var existingQuote = new Quote
        {
            Id = 1,
            Text = "Old text",
            Author = "Old Author",
            MoodId = 1,
            Mood = new Mood { Id = 1, Name = "Glad" }
        };

        var mood = new Mood { Id = 2, Name = "Ledsen", Description = "Sad mood" };
        var updateDto = new UpdateQuoteDto
        {
            Text = "Updated text",
            Author = "Updated Author",
            MoodId = 2,
            CategoryIds = new List<int>()
        };

        _quoteRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingQuote);
        _moodRepositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(mood);
        _categoryRepositoryMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new List<Category>());

        var updatedQuote = new Quote
        {
            Id = 1,
            Text = "Updated text",
            Author = "Updated Author",
            MoodId = 2,
            Mood = mood
        };

        _quoteRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Quote>())).ReturnsAsync(updatedQuote);

        // Act
        var result = await _quoteService.UpdateQuoteAsync(1, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated text", result.Text);
        Assert.Equal("Updated Author", result.Author);
        _quoteRepositoryMock.Verify(r => r.GetByIdAsync(1), Times.Once);
        _quoteRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Quote>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuoteAsync_NonExistingQuote_ReturnsNull()
    {
        // Arrange
        var updateDto = new UpdateQuoteDto
        {
            Text = "Updated text",
            Author = "Updated Author",
            MoodId = 1,
            CategoryIds = new List<int>()
        };

        _quoteRepositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Quote?)null);

        // Act
        var result = await _quoteService.UpdateQuoteAsync(999, updateDto);

        // Assert
        Assert.Null(result);
        _quoteRepositoryMock.Verify(r => r.GetByIdAsync(999), Times.Once);
        _quoteRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Quote>()), Times.Never);
    }

    [Fact]
    public async Task DeleteQuoteAsync_ExistingQuote_ReturnsTrue()
    {
        // Arrange
        _quoteRepositoryMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _quoteService.DeleteQuoteAsync(1);

        // Assert
        Assert.True(result);
        _quoteRepositoryMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteQuoteAsync_NonExistingQuote_ReturnsFalse()
    {
        // Arrange
        _quoteRepositoryMock.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);

        // Act
        var result = await _quoteService.DeleteQuoteAsync(999);

        // Assert
        Assert.False(result);
        _quoteRepositoryMock.Verify(r => r.DeleteAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetQuotesByMoodAsync_ReturnsQuotesForMood()
    {
        // Arrange
        var quotes = new List<Quote>
        {
            new Quote { Id = 1, Text = "Quote 1", Author = "Author 1", MoodId = 1, Mood = new Mood { Id = 1, Name = "Glad" } },
            new Quote { Id = 2, Text = "Quote 2", Author = "Author 2", MoodId = 1, Mood = new Mood { Id = 1, Name = "Glad" } }
        };
        _quoteRepositoryMock.Setup(r => r.GetByMoodIdAsync(1)).ReturnsAsync(quotes);

        // Act
        var result = await _quoteService.GetQuotesByMoodAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.All(result, q => Assert.Equal(1, q.MoodId));
        _quoteRepositoryMock.Verify(r => r.GetByMoodIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task CreateQuoteAsync_InvalidCategoryId_ThrowsArgumentException()
    {
        // Arrange
        var mood = new Mood { Id = 1, Name = "Glad", Description = "Happy mood" };
        var createDto = new CreateQuoteDto
        {
            Text = "New quote",
            Author = "New Author",
            MoodId = 1,
            CategoryIds = new List<int> { 999 }
        };

        _moodRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(mood);
        _categoryRepositoryMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(new List<Category>()); // Return empty list (category not found)

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _quoteService.CreateQuoteAsync(createDto));
        _categoryRepositoryMock.Verify(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()), Times.Once);
    }
}
