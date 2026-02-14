using Order.API.Application.DTOs;
using Order.API.Application.Interfaces;
using Order.API.Domain.Entities;

namespace Order.API.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OrderService> _logger;
    private readonly IConfiguration _configuration;

    public OrderService(
        IOrderRepository orderRepository,
        IHttpClientFactory httpClientFactory,
        ILogger<OrderService> logger,
        IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order != null ? MapToDto(order) : null;
    }

    public async Task<OrderDto?> GetOrderByNumberAsync(string orderNumber)
    {
        var order = await _orderRepository.GetByOrderNumberAsync(orderNumber);
        return order != null ? MapToDto(order) : null;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(MapToDto);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerEmailAsync(string email)
    {
        var orders = await _orderRepository.GetByCustomerEmailAsync(email);
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
    {
        // Validar que haya items
        if (!createOrderDto.OrderItems.Any())
            throw new InvalidOperationException("Order must have at least one item");

        // Crear la orden
        var order = new Domain.Entities.Order
        {
            OrderNumber = GenerateOrderNumber(),
            OrderDate = DateTime.UtcNow,
            CustomerName = createOrderDto.CustomerName,
            CustomerEmail = createOrderDto.CustomerEmail,
            Status = OrderStatus.Pending
        };

        // Obtener información de productos desde Product.API
        var httpClient = _httpClientFactory.CreateClient("ProductAPI");
        
        foreach (var item in createOrderDto.OrderItems)
        {
            try
            {
                // Llamada HTTP a Product.API para obtener info del producto
                var productResponse = await httpClient.GetAsync($"/api/products/{item.ProductId}");
                
                if (!productResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Product {ProductId} not found", item.ProductId);
                    throw new InvalidOperationException($"Product {item.ProductId} not found");
                }

                var product = await productResponse.Content.ReadFromJsonAsync<ProductInfo>();
                
                if (product == null)
                    throw new InvalidOperationException($"Product {item.ProductId} not found");

                // Verificar stock disponible
                if (!product.IsActive || product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

                // Crear OrderItem
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity
                };
                
                orderItem.CalculateSubtotal();
                order.AddItem(orderItem);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error calling Product.API for product {ProductId}", item.ProductId);
                throw new InvalidOperationException("Error connecting to Product service", ex);
            }
        }

        // Guardar la orden
        await _orderRepository.AddAsync(order);
        
        _logger.LogInformation("Order {OrderNumber} created successfully", order.OrderNumber);
        
        return MapToDto(order);
    }

    public async Task ConfirmOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.Confirm();
        await _orderRepository.UpdateAsync(order);
        
        _logger.LogInformation("Order {OrderNumber} confirmed", order.OrderNumber);
    }

    public async Task ProcessOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.Process();
        await _orderRepository.UpdateAsync(order);
        
        _logger.LogInformation("Order {OrderNumber} is being processed", order.OrderNumber);
    }

    public async Task CompleteOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.Complete();
        await _orderRepository.UpdateAsync(order);
        
        _logger.LogInformation("Order {OrderNumber} completed", order.OrderNumber);
    }

    public async Task CancelOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("Order not found");

        order.Cancel();
        await _orderRepository.UpdateAsync(order);
        
        _logger.LogInformation("Order {OrderNumber} cancelled", order.OrderNumber);
    }

    private static OrderDto MapToDto(Domain.Entities.Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            CustomerName = order.CustomerName,
            CustomerEmail = order.CustomerEmail,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            OrderItems = order.OrderItems.Select(item => new OrderItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Subtotal = item.Subtotal
            }).ToList()
        };
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }

    // Clase auxiliar para deserializar respuesta de Product.API
    private class ProductInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
    }
}
