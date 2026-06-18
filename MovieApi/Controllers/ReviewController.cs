using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.Models;

namespace MovieApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly MovieDbContext _context;

    public ReviewsController(MovieDbContext context)
    {
        _context = context;
    }

    [HttpGet("{movieId:int}")]
    public async Task<ActionResult<IEnumerable<Review>>> GetForMovie(int movieId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpPost]
    public async Task<ActionResult<Review>> Create(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return Ok(review);
    }
}

