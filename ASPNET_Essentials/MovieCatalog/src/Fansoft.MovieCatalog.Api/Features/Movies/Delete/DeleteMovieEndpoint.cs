using System;
using Fansoft.MovieCatalog.Api.Data;

namespace Fansoft.MovieCatalog.Api.Features.Movies.Delete;

public static class DeleteMovieEndpoint
{
    public static void MapDeleteMovieEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:int}", async (int id, MovieCatalogContext db, CancellationToken cancellationToken) =>
        {
            var movie = await db.Movies.FindAsync(id, cancellationToken);

            if (movie is null)
            {
                return Results.NotFound();
            }

            db.Movies.Remove(movie);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .WithName("DeleteMovie");
    }
}
