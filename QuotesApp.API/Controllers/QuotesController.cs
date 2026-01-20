using Microsoft.AspNetCore.Mvc;
using QuotesApp.Application.DTOs;
using QuotesApp.Application.Interfaces;

namespace QuotesApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController : ControllerBase
{
    private readonly IQuoteService _quoteService;
    private readonly ILogger<QuotesController> _logger;

    public QuotesController(IQuoteService quoteService, ILogger<QuotesController> logger)
    {
        _quoteService = quoteService;
        _logger = logger;
    }

    /// <summary>
    /// Get all quotes
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetAllQuotes()
    {
        try
        {
            var quotes = await _quoteService.GetAllQuotesAsync();
            return Ok(quotes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all quotes");
            return StatusCode(500, "An error occurred while retrieving quotes");
        }
    }

    /// <summary>
    /// Get a quote by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<QuoteDto>> GetQuoteById(int id)
    {
        try
        {
            var quote = await _quoteService.GetQuoteByIdAsync(id);
            if (quote == null)
            {
                return NotFound($"Quote with ID {id} not found");
            }
            return Ok(quote);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting quote with ID {QuoteId}", id);
            return StatusCode(500, "An error occurred while retrieving the quote");
        }
    }

    /// <summary>
    /// Get quotes by mood ID
    /// </summary>
    [HttpGet("mood/{moodId}")]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetQuotesByMood(int moodId)
    {
        try
        {
            var quotes = await _quoteService.GetQuotesByMoodAsync(moodId);
            return Ok(quotes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting quotes for mood {MoodId}", moodId);
            return StatusCode(500, "An error occurred while retrieving quotes");
        }
    }

    /// <summary>
    /// Create a new quote
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<QuoteDto>> CreateQuote([FromBody] CreateQuoteDto createQuoteDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var quote = await _quoteService.CreateQuoteAsync(createQuoteDto);
            return CreatedAtAction(nameof(GetQuoteById), new { id = quote.Id }, quote);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error creating quote");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating quote");
            return StatusCode(500, "An error occurred while creating the quote");
        }
    }

    /// <summary>
    /// Update an existing quote
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<QuoteDto>> UpdateQuote(int id, [FromBody] UpdateQuoteDto updateQuoteDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var quote = await _quoteService.UpdateQuoteAsync(id, updateQuoteDto);
            if (quote == null)
            {
                return NotFound($"Quote with ID {id} not found");
            }
            return Ok(quote);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error updating quote {QuoteId}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating quote {QuoteId}", id);
            return StatusCode(500, "An error occurred while updating the quote");
        }
    }

    /// <summary>
    /// Delete a quote
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuote(int id)
    {
        try
        {
            var result = await _quoteService.DeleteQuoteAsync(id);
            if (!result)
            {
                return NotFound($"Quote with ID {id} not found");
            }
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting quote {QuoteId}", id);
            return StatusCode(500, "An error occurred while deleting the quote");
        }
    }
}
