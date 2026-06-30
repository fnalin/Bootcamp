using System;
using Fansoft.MovieCatalog.Api.Features.Categories.GetById;
using Fansoft.MovieCatalog.Api.Features.Categories.GetCategories;

namespace Fansoft.MovieCatalog.Api.Features.Categories;

public static class CategoriesEndpoints
{
    public static void MapCategories(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories");
        group.MapGetCategories();
        group.MapGetCategoryById();
    }
}
