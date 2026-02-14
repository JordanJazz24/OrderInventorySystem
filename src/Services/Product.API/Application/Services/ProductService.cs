using Product.API.Application.DTOs;
using Product.API.Application.Interfaces;

namespace Product.API.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
    {
        var products = await _productRepository.GetByCategoryAsync(category);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetActiveProductsAsync()
    {
        var products = await _productRepository.GetActiveProductsAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        var product = new Domain.Entities.Product
        {
            Name = createProductDto.Name,
            Description = createProductDto.Description,
            Price = createProductDto.Price,
            Stock = createProductDto.Stock,
            Category = createProductDto.Category,
            IsActive = true
        };

        await _productRepository.AddAsync(product);
        
        _logger.LogInformation("Product {ProductName} created with ID {ProductId}", product.Name, product.Id);
        
        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        product.Name = updateProductDto.Name;
        product.Description = updateProductDto.Description;
        product.Category = updateProductDto.Category;
        product.UpdatePrice(updateProductDto.Price);

        await _productRepository.UpdateAsync(product);
        
        _logger.LogInformation("Product {ProductId} updated", product.Id);
        
        return MapToDto(product);
    }

    public async Task DecreaseStockAsync(int id, int quantity)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        product.DecreaseStock(quantity);
        await _productRepository.UpdateAsync(product);
        
        _logger.LogInformation("Stock decreased for product {ProductId}. New stock: {Stock}", product.Id, product.Stock);
    }

    public async Task IncreaseStockAsync(int id, int quantity)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        product.IncreaseStock(quantity);
        await _productRepository.UpdateAsync(product);
        
        _logger.LogInformation("Stock increased for product {ProductId}. New stock: {Stock}", product.Id, product.Stock);
    }

    public async Task ActivateProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        product.Activate();
        await _productRepository.UpdateAsync(product);
        
        _logger.LogInformation("Product {ProductId} activated", product.Id);
    }

    public async Task DeactivateProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            throw new InvalidOperationException("Product not found");

        product.Deactivate();
        await _productRepository.UpdateAsync(product);
        
        _logger.LogInformation("Product {ProductId} deactivated", product.Id);
    }

    public async Task DeleteProductAsync(int id)
    {
        if (!await _productRepository.ExistsAsync(id))
            throw new InvalidOperationException("Product not found");

        await _productRepository.DeleteAsync(id);
        
        _logger.LogInformation("Product {ProductId} deleted", id);
    }

    private static ProductDto MapToDto(Domain.Entities.Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
