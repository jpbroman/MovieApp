namespace MovieApi.DTOs;

public record ActorDto(
    int Id,
    string Name,
    DateTime BirthDate);

public class CreateActorDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
}

public record ReviewDto(
    int Id,
    string Reviewer,
    string Comment,
    int Rating);

public record MovieDetailsDto(
    string Synopsis,
    string Language,
    int Budget);

public record MovieDto(
    int Id,
    string Title,
    int Year,
    string Genre,
    int Duration); 

public record MovieAllDto(
    int Id,
    string Title,
    int Year,
    string Genre,
    int Duration,
    MovieDetailsDto? Details,
    IEnumerable<ActorDto> Actors,
    IEnumerable<ReviewDto> Reviews);

public class CreateMovieDetailsDto
{
    public int MovieId { get; set; }
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Budget { get; set; }
}

public class CreateMovieDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int Duration { get; set; }
}

public class AddActorToMovieDto
{
    public int ActorId { get; set; }
}

