using System;
using Fansoft.MovieCatalog.Api.Data;

namespace Fansoft.MovieCatalog.Api.Features.Movies.Update;

public static class UpdateMovieEndpoint
{
    public static void MapUpdateMovieEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:int}", async (int id, UpdateMovieRequest request, MovieCatalogContext db, CancellationToken cancellationToken) =>
        {
            var movie = await db.Movies.FindAsync(id, cancellationToken);

            if (movie is null)
            {
                return Results.NotFound();
            }

            movie.Title = request.Title;
            movie.Price = request.Price;
            movie.DurationInMinutes = request.Duration;
            movie.Description = request.Description;
            movie.ImageUri = request.ImageUrl;

            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
           
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .WithName("UpdateMovie");
    }
}
