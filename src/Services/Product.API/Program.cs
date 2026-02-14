using Microsoft.EntityFrameworkCore;
using Product.API.Application.Interfaces;
using Product.API.Application.Services;
using Product.API.Infrastructure.Data;
using Product.API.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Register Services
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Apply migrations and seed data automatically
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ProductDbContext>();
        context.Database.Migrate();
        app.Logger.LogInformation("Database migrated successfully for Product.API");
        
        // Seed data
        await ProductDbSeeder.SeedAsync(context);
        app.Logger.LogInformation("Seed data applied successfully for Product.API");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while migrating/seeding the database for Product.API");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.MapGet("/", () => new { Service = "Product.API", Status = "Running", Version = "1.0" })
    .WithName("HealthCheck");

app.Run();
