using System;
using Fansoft.MovieCatalog.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Fansoft.MovieCatalog.Api.Features.Movies.GetById;

public static class GetMovieByIdEndpoint
{
    public static void MapGetMovieById(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id}", async (int id, MovieCatalogContext context, CancellationToken cancellationToken) =>
            {
                var movie = await 
                    context
                        .Movies
                        .Include(m => m.Category)
                        .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

                if (movie is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(new MovieResponse(
                    movie.Id,
                    movie.Title,
                    movie.Category!.Name,
                    movie.Description,
                    movie.ReleaseDate));
            })
            .WithName("GetMovieById")
            .Produces<MovieResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }

}