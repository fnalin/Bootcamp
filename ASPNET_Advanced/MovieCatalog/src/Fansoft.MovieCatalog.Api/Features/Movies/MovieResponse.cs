using System;

namespace Fansoft.MovieCatalog.Api.Features.Movies;

public record MovieResponse(
    int Id, 
    string Title, 
    string Category,
    string Description, 
    DateOnly ReleaseDate);    
