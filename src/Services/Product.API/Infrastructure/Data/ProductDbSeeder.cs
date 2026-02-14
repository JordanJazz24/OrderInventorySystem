using Product.API.Infrastructure.Data;

namespace Product.API.Infrastructure.Data;

public static class ProductDbSeeder
{
    public static async Task SeedAsync(ProductDbContext context)
    {
        // Si ya hay productos, no hacer nada
        if (context.Products.Any())
        {
            return;
        }

        var products = new List<Domain.Entities.Product>
        {
            new Domain.Entities.Product
            {
                Name = "Laptop Dell XPS 15",
                Description = "High-performance laptop with 16GB RAM and 512GB SSD",
                Price = 1499.99m,
                Stock = 25,
                Category = "Electronics",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "iPhone 14 Pro",
                Description = "Latest Apple smartphone with A16 chip",
                Price = 999.99m,
                Stock = 50,
                Category = "Electronics",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Samsung 4K TV 55\"",
                Description = "Smart TV with HDR and built-in streaming apps",
                Price = 799.99m,
                Stock = 15,
                Category = "Electronics",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Wireless Mechanical Keyboard",
                Description = "RGB backlit mechanical keyboard with blue switches",
                Price = 129.99m,
                Stock = 100,
                Category = "Accessories",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Gaming Mouse",
                Description = "Ergonomic gaming mouse with 16000 DPI sensor",
                Price = 59.99m,
                Stock = 75,
                Category = "Accessories",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "USB-C Hub 7-in-1",
                Description = "Multi-port adapter with HDMI, USB 3.0, and SD card reader",
                Price = 49.99m,
                Stock = 200,
                Category = "Accessories",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Noise-Cancelling Headphones",
                Description = "Premium wireless headphones with active noise cancellation",
                Price = 299.99m,
                Stock = 40,
                Category = "Audio",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Portable Bluetooth Speaker",
                Description = "Waterproof speaker with 20-hour battery life",
                Price = 89.99m,
                Stock = 60,
                Category = "Audio",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "External SSD 1TB",
                Description = "Ultra-fast external storage with USB 3.2 Gen 2",
                Price = 149.99m,
                Stock = 80,
                Category = "Storage",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Webcam 1080p",
                Description = "Full HD webcam with built-in microphone",
                Price = 79.99m,
                Stock = 120,
                Category = "Accessories",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Office Chair Ergonomic",
                Description = "Adjustable office chair with lumbar support",
                Price = 249.99m,
                Stock = 30,
                Category = "Furniture",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Standing Desk Converter",
                Description = "Height-adjustable desk riser for ergonomic workspace",
                Price = 199.99m,
                Stock = 20,
                Category = "Furniture",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Monitor 27\" 4K",
                Description = "Ultra HD monitor with IPS panel and HDR support",
                Price = 449.99m,
                Stock = 35,
                Category = "Electronics",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "USB Charging Cable 6ft",
                Description = "Durable braided cable with fast charging support",
                Price = 14.99m,
                Stock = 300,
                Category = "Accessories",
                IsActive = true
            },
            new Domain.Entities.Product
            {
                Name = "Power Bank 20000mAh",
                Description = "High-capacity portable charger with dual USB ports",
                Price = 39.99m,
                Stock = 150,
                Category = "Accessories",
                IsActive = true
            },
            // Productos inactivos para pruebas
            new Domain.Entities.Product
            {
                Name = "Old Laptop Model",
                Description = "Discontinued laptop model",
                Price = 299.99m,
                Stock = 5,
                Category = "Electronics",
                IsActive = false
            },
            new Domain.Entities.Product
            {
                Name = "Vintage Keyboard",
                Description = "Out of production keyboard",
                Price = 49.99m,
                Stock = 0,
                Category = "Accessories",
                IsActive = false
            }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
