using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActorsController : ControllerBase
{
    private readonly MovieDbContext _context;

    public ActorsController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: api/actors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _context.Actors
            .Select(a => new ActorDto(
                a.Id,
                a.Name,
                a.BirthDate))
            .ToListAsync();

        return Ok(actors);
    }

    // GET: api/actors/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _context.Actors
            .Where(a => a.Id == id)
            .Select(a => new ActorDto(
                a.Id,
                a.Name,
                a.BirthDate))
            .FirstOrDefaultAsync();

        if (actor == null)
            return NotFound();

        return Ok(actor);
    }

    // POST: api/actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> CreateActor(CreateActorDto dto)
    {
        var actor = new Actor
        {
            Name = dto.Name,
            BirthDate = dto.BirthDate
        };

        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        var result = new ActorDto(
            actor.Id,
            actor.Name,
            actor.BirthDate);

        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, result);
    }
}
