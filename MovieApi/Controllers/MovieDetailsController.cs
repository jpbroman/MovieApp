using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovieDetailsController : ControllerBase
{
    private readonly MovieDbContext _context;

    public MovieDetailsController(MovieDbContext context)
    {
        _context = context;
    }

    [HttpGet("{movieId:int}")]
    public async Task<ActionResult<MovieDetails>> Get(int movieId)
    {
        var details = await _context.MovieDetails
            .FirstOrDefaultAsync(d => d.MovieId == movieId);

        return details == null ? NotFound() : Ok(details);
    }

    // [HttpPost]
    // public async Task<ActionResult<MovieDetails>> Create(MovieDetails details)
    // {
    //     _context.MovieDetails.Add(details);
    //     await _context.SaveChangesAsync();

    //     return Ok(details);
    // }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMovieDetailsDto dto)
    {
        var exists = await _context.Movies.AnyAsync(m => m.Id == dto.MovieId);
        if (!exists)
            return NotFound("Movie not found");

        var details = new MovieDetails
        {
            MovieId = dto.MovieId,
            Synopsis = dto.Synopsis,
            Language = dto.Language,
            Budget = dto.Budget
        };

        _context.MovieDetails.Add(details);
        await _context.SaveChangesAsync();

        return Ok(details);
    }
}
