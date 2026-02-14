namespace Order.API.Application.Interfaces;

public interface IOrderRepository
{
    Task<Domain.Entities.Order?> GetByIdAsync(int id);
    Task<Domain.Entities.Order?> GetByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<Domain.Entities.Order>> GetAllAsync();
    Task<IEnumerable<Domain.Entities.Order>> GetByCustomerEmailAsync(string email);
    Task<Domain.Entities.Order> AddAsync(Domain.Entities.Order order);
    Task UpdateAsync(Domain.Entities.Order order);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
