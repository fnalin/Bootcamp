using System;

namespace Fansoft.MovieCatalog.Api.Entities;

public class Movie
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public decimal Price { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public int DurationInMinutes { get; set; }
    public required string Description { get; set; }
    public required string ImageUri { get; set; }
}
