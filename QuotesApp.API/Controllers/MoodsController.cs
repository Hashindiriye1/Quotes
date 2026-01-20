using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuotesApp.Application.DTOs;
using QuotesApp.Application.Interfaces;
using QuotesApp.Infrastructure.Data;

namespace QuotesApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoodsController : ControllerBase
{
    private readonly IMoodRepository _moodRepository;
    private readonly ILogger<MoodsController> _logger;

    public MoodsController(IMoodRepository moodRepository, ILogger<MoodsController> logger)
    {
        _moodRepository = moodRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all moods
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MoodDto>>> GetAllMoods()
    {
        try
        {
            var moods = await _moodRepository.GetAllAsync();
            var moodDtos = moods.Select(m => new MoodDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description
            });
            return Ok(moodDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all moods");
            return StatusCode(500, "An error occurred while retrieving moods");
        }
    }

    /// <summary>
    /// Get a mood by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MoodDto>> GetMoodById(int id)
    {
        try
        {
            var mood = await _moodRepository.GetByIdAsync(id);
            if (mood == null)
            {
                return NotFound($"Mood with ID {id} not found");
            }
            
            var moodDto = new MoodDto
            {
                Id = mood.Id,
                Name = mood.Name,
                Description = mood.Description
            };
            return Ok(moodDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting mood with ID {MoodId}", id);
            return StatusCode(500, "An error occurred while retrieving the mood");
        }
    }
}
