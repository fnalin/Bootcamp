using Fansoft.MovieCatalog.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Fansoft.MovieCatalog.Api.Features.Categories.GetCategories;

public static class GetCategoriesEndpoint
{
    public static void MapGetCategories(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (MovieCatalogContext context, CancellationToken cancellationToken) =>
            Results.Ok(await context.Categories
                .Select(c => new CategoryResponse(c.Id, c.Name))
                .ToListAsync(cancellationToken)))
            .WithName("GetCategories")
            .Produces<List<CategoryResponse>>(StatusCodes.Status200OK);
    }
}
