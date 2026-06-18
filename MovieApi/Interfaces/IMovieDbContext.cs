using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Interfaces;

public interface IMovieDbContext
{
    DbSet<Movie> Movies { get; }
    DbSet<Actor> Actors { get; }
    DbSet<MovieDetails> MovieDetails { get; }
    DbSet<Review> Reviews { get; }
    DbSet<MovieActor> MovieActors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

