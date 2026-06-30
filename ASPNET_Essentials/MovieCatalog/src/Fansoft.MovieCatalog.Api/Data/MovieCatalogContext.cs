using Fansoft.MovieCatalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fansoft.MovieCatalog.Api.Data;

public class MovieCatalogContext(DbContextOptions<MovieCatalogContext> options)
    : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieCatalogContext).Assembly);
    }
}
