using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.Interfaces;

namespace MovieApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieDbContext _context;

    public MoviesController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
    {
        var movies = await _context.Movies
            .Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.Year,
                m.Genre,
                m.Duration))
            .ToListAsync();

        return Ok(movies);
    }

    // GET: api/movies/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.Year,
                m.Genre,
                m.Duration))
            .FirstOrDefaultAsync();

        if (movie == null)
            return NotFound();

        return Ok(movie);
    }

    [HttpGet("{id:int}/all")]
    public async Task<ActionResult<MovieAllDto>> GetMovieAll(int id)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieAllDto(
                m.Id,
                m.Title,
                m.Year,
                m.Genre,
                m.Duration,

                m.Details == null
                    ? null
                    : new MovieDetailsDto(
                        m.Details.Synopsis,
                        m.Details.Language,
                        m.Details.Budget),

                m.MovieActors.Select(ma => new ActorDto(
                    ma.Actor.Id,
                    ma.Actor.Name,
                    ma.Actor.BirthDate)),

                m.Reviews.Select(r => new ReviewDto(
                    r.Id,
                    r.Reviewer,
                    r.Comment,
                    r.Rating))
            ))
            .FirstOrDefaultAsync();

        if (movie == null)
            return NotFound();

        return Ok(movie);
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> CreateMovie(MovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Genre = dto.Genre,
            Duration = dto.Duration
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        var result = new MovieDto(movie.Id, movie.Title, movie.Year, movie.Genre, movie.Duration);

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, result);
    }

    [HttpPost("{movieId:int}/actors")]
    public async Task<IActionResult> AddActorToMovie(int movieId, AddActorToMovieDto dto)
    {
        // check if movie exists
        var movieExists = await _context.Movies.AnyAsync(m => m.Id == movieId);
        if (!movieExists)
            return NotFound("Movie not found");

        // check if actor exists
        var actorExists = await _context.Actors.AnyAsync(a => a.Id == dto.ActorId);
        if (!actorExists)
            return NotFound("Actor not found");

        // avoid duplicates
        var alreadyLinked = await _context.MovieActors.AnyAsync(ma =>
            ma.MovieId == movieId && ma.ActorId == dto.ActorId);

        if (alreadyLinked)
            return BadRequest("Actor already linked to this movie");

        var link = new MovieActor
        {
            MovieId = movieId,
            ActorId = dto.ActorId
        };

        _context.MovieActors.Add(link);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            movieId,
            actorId = dto.ActorId
        });
    }

    [HttpGet("All")]
    public async Task<ActionResult<IEnumerable<MovieAllDto>>> GetAllData()
    {
        var movies = await _context.Movies
            .Select(m => new MovieAllDto(
                m.Id,
                m.Title,
                m.Year,
                m.Genre,
                m.Duration,

                m.Details == null
                    ? null
                    : new MovieDetailsDto(
                        m.Details.Synopsis,
                        m.Details.Language,
                        m.Details.Budget),

                m.MovieActors.Select(ma => new ActorDto(
                    ma.Actor.Id,
                    ma.Actor.Name,
                    ma.Actor.BirthDate)),

                m.Reviews.Select(r => new ReviewDto(
                    r.Id,
                    r.Reviewer,
                    r.Comment,
                    r.Rating))
            ))
            .ToListAsync();

        return Ok(movies);
    }
}
