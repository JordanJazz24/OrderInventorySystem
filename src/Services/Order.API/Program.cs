using Microsoft.EntityFrameworkCore;
using Order.API.Application.Interfaces;
using Order.API.Application.Services;
using Order.API.Infrastructure.Data;
using Order.API.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add DbContext
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Register Services
builder.Services.AddScoped<IOrderService, OrderService>();

// Add HttpClient for Product.API communication
builder.Services.AddHttpClient("ProductAPI", client =>
{
    var productApiUrl = builder.Configuration["ProductAPI:BaseUrl"] ?? "http://localhost:5001";
    client.BaseAddress = new Uri(productApiUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var app = builder.Build();

// Apply migrations automatically
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<OrderDbContext>();
        context.Database.Migrate();
        app.Logger.LogInformation("Database migrated successfully for Order.API");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while migrating the database for Order.API");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Removed UseHttpsRedirection for Docker compatibility

app.MapControllers();

app.MapGet("/", () => new { Service = "Order.API", Status = "Running", Version = "1.0" })
    .WithName("HealthCheck");

app.Run();
