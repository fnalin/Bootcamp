using System;
using Fansoft.MovieCatalog.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Fansoft.MovieCatalog.Api.Features.Movies.GetAll;

public static class GetMoviesEndpoint
{
    public static void MapGetMovies(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (MovieCatalogContext context, CancellationToken cancellationToken) =>
            {
                var movies = await context.Movies
                    .Include(m => m.Category)
                    .Select(m => new MovieResponse(
                        m.Id,
                        m.Title,
                        m.Category!.Name,
                        m.Description,
                        m.ReleaseDate))
                    .ToListAsync(cancellationToken);

                return Results.Ok(movies);
            })
            .WithName("GetMovies")
            .Produces<List<MovieResponse>>(StatusCodes.Status200OK);
    }
}
