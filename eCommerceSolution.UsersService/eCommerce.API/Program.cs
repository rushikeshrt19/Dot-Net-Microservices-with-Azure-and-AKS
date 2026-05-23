using eCommerce.API.Middleware;
using eCommerce.Core;
using eCommerce.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

//Add Infracstructure services to the depedency injection container
builder.Services.AddInfrastructure();

// Add Core services to the depedency injection container
builder.Services.AddCoreDependency();

// Add Controllers
builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandlingMiddleware();

//app.MapGet("/", () => "Hello World!");

//Routing Middleware
app.UseRouting();

//Authentication and Authorization Middleware
app.UseAuthorization();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
