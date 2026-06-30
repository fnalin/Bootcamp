using System;
using Fansoft.MovieCatalog.Api.Data;
using Fansoft.MovieCatalog.Api.Entities;

namespace Fansoft.MovieCatalog.Api.Features.Movies.Create;

public static class CreateMovieEndpoint
{
    public static void MapCreateMovie(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (CreateMovieRequest request, MovieCatalogContext context, CancellationToken cancellationToken) =>
            {
                var category = await context.Categories.FindAsync(new object?[] { request.CategoryId }, cancellationToken);

                if (category is null)
                {
                    return Results.BadRequest($"Category with id {request.CategoryId} not found.");
                }

                var movie = new Movie()
                {   
                    Title = request.Title,
                    Category = category,
                    Price = request.Price,
                    DurationInMinutes = request.Duration,
                    Description = request.Description,
                    ImageUri = request.ImageUrl,
                    ReleaseDate = request.ReleaseDate
                };

                context.Movies.Add(movie);
                await context.SaveChangesAsync(cancellationToken);

                return Results.Created($"/movies/{movie.Id}", new MovieResponse(
                    movie.Id,
                    movie.Title,
                    movie.Category!.Name,
                    movie.Description,
                    movie.ReleaseDate));
            })
            .WithName("CreateMovie")
            .Produces<MovieResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);
    }
}
