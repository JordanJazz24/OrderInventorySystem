using Order.API.Application.DTOs;

namespace Order.API.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto?> GetOrderByIdAsync(int id);
    Task<OrderDto?> GetOrderByNumberAsync(string orderNumber);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<IEnumerable<OrderDto>> GetOrdersByCustomerEmailAsync(string email);
    Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
    Task ConfirmOrderAsync(int orderId);
    Task ProcessOrderAsync(int orderId);
    Task CompleteOrderAsync(int orderId);
    Task CancelOrderAsync(int orderId);
}
