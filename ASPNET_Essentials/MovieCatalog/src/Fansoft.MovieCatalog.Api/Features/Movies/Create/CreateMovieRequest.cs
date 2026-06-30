using System;
using System.ComponentModel.DataAnnotations;

namespace Fansoft.MovieCatalog.Api.Features.Movies.Create;

public record CreateMovieRequest(
    [Required]string Title, 
    [Required] int CategoryId,
    [Required] decimal Price,
    [Required] int Duration,
    [Required] string Description,
    [Required] string ImageUrl, 
    [Required] DateOnly ReleaseDate
    );