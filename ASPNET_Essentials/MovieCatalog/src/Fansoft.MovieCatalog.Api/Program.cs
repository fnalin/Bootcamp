using Fansoft.MovieCatalog.Api.Data;
using Fansoft.MovieCatalog.Api.Features.Categories;
using Fansoft.MovieCatalog.Api.Features.Movies;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("MovieCatalog");
builder.Services.AddSqlite<MovieCatalogContext>(connString);
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.MapCategories();
app.MapMovies();
await app.InitializeDbAsync();
app.Run();
