using Product.API.Application.DTOs;

namespace Product.API.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category);
    Task<IEnumerable<ProductDto>> GetActiveProductsAsync();
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
    Task DecreaseStockAsync(int id, int quantity);
    Task IncreaseStockAsync(int id, int quantity);
    Task ActivateProductAsync(int id);
    Task DeactivateProductAsync(int id);
    Task DeleteProductAsync(int id);
}
