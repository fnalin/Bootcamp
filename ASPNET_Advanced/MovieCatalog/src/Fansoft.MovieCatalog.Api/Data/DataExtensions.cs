using System;
using Fansoft.MovieCatalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fansoft.MovieCatalog.Api.Data;

public static class DataExtensions
{
    public static async Task InitializeDbAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        await app.MigrateDbAsync(cancellationToken);
        await app.SeedDbAsync(cancellationToken);
    }

    private static async Task MigrateDbAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MovieCatalogContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    private static async Task SeedDbAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MovieCatalogContext>();
        
        if (!await dbContext.Categories.AnyAsync(cancellationToken))
        {
            var categories = new List<Category>
            {
                new Category { Name = "Action" },
                new Category { Name = "Comedy" },
                new Category { Name = "Drama" },
                new Category { Name = "Horror" },
                new Category { Name = "Science Fiction" }
            };

            await dbContext.Categories.AddRangeAsync(categories, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.Movies.AnyAsync(cancellationToken))
        {
            var actionCategory = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Action", cancellationToken);
            var comedyCategory = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Comedy", cancellationToken);
            var dramaCategory = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Drama", cancellationToken);
            var horrorCategory = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Horror", cancellationToken);
            var sciFiCategory = await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == "Science Fiction", cancellationToken);

            var movies = new List<Movie>
            {
                new Movie { Title = "Inception", CategoryId = sciFiCategory!.Id, Description = "A mind-bending thriller.", ReleaseDate = new DateOnly(2010, 7, 16), ImageUri = "https://m.media-amazon.com/images/I/51s+6Z1g5-L._AC_.jpg" },
                new Movie { Title = "The Dark Knight", CategoryId = actionCategory!.Id, Description = "Batman faces the Joker.", ReleaseDate = new DateOnly(2008, 7, 18), ImageUri = "https://m.media-amazon.com/images/I/51s+6Z1g5-L._AC_.jpg" },
                new Movie { Title = "Forrest Gump", CategoryId = dramaCategory!.Id, Description = "Life is like a box of chocolates.", ReleaseDate = new DateOnly(1994, 7, 6), ImageUri = "https://m.media-amazon.com/images/I/51s+6Z1g5-L._AC_.jpg" },
                new Movie { Title = "The Hangover", CategoryId = comedyCategory!.Id, Description = "A wild bachelor party in Las Vegas.", ReleaseDate = new DateOnly(2009, 6, 5), ImageUri = "https://m.media-amazon.com/images/I/51s+6Z1g5-L._AC_.jpg" },
                new Movie { Title = "Get Out", CategoryId = horrorCategory!.Id, Description = "A psychological thriller with social commentary.", ReleaseDate = new DateOnly(2017, 2, 24), ImageUri = "https://m.media-amazon.com/images/I/51s+6Z1g5-L._AC_.jpg" }
            };

            await dbContext.Movies.AddRangeAsync(movies, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }


    }
}
