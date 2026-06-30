using Fansoft.MovieCatalog.Api.Features.Movies.Create;
using Fansoft.MovieCatalog.Api.Features.Movies.Delete;
using Fansoft.MovieCatalog.Api.Features.Movies.GetAll;
using Fansoft.MovieCatalog.Api.Features.Movies.GetById;
using Fansoft.MovieCatalog.Api.Features.Movies.Update;

namespace Fansoft.MovieCatalog.Api.Features.Movies;

public static class MoviesEndpoints
{
    public static void MapMovies(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/movies");
        group.MapGetMovies();
        group.MapGetMovieById();
        group.MapCreateMovie();
        group.MapUpdateMovieEndpoint();
        group.MapDeleteMovieEndpoint();
    }
}
