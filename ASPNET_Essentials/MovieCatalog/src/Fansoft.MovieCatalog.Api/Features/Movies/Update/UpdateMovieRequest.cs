using System.ComponentModel.DataAnnotations;

namespace Fansoft.MovieCatalog.Api.Features.Movies.Update;

public record UpdateMovieRequest (
    [Required]string Title, 
    [Required] decimal Price,
    [Required] int Duration,
    [Required] string Description,
    [Required] string ImageUrl
);