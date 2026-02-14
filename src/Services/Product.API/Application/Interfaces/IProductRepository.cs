namespace Product.API.Application.Interfaces;

public interface IProductRepository
{
    Task<Domain.Entities.Product?> GetByIdAsync(int id);
    Task<IEnumerable<Domain.Entities.Product>> GetAllAsync();
    Task<IEnumerable<Domain.Entities.Product>> GetByCategoryAsync(string category);
    Task<IEnumerable<Domain.Entities.Product>> GetActiveProductsAsync();
    Task<Domain.Entities.Product> AddAsync(Domain.Entities.Product product);
    Task UpdateAsync(Domain.Entities.Product product);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
