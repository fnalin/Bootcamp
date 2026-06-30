namespace Fansoft.MovieCatalog.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public IEnumerable<Movie>? Movies { get; set; } = null;
}
