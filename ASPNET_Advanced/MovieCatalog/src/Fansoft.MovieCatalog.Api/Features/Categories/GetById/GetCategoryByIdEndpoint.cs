using System;
using Fansoft.MovieCatalog.Api.Data;

namespace Fansoft.MovieCatalog.Api.Features.Categories.GetById;

public static class GetCategoryByIdEndpoint
{
    public static void MapGetCategoryById(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:int}", async (int id, MovieCatalogContext context, CancellationToken cancellationToken) =>
            {
                var category = await context.Categories.FindAsync(id , cancellationToken);

                if (category is null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(new CategoryResponse(category.Id, category.Name));
            })
            .WithName("GetCategoryById")
            .Produces<CategoryResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }
}
