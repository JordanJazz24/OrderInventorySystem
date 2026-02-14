namespace Order.API.Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }

    // Navegación
    public Order Order { get; set; } = null!;

    // Método de negocio
    public void CalculateSubtotal()
    {
        if (UnitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative", nameof(UnitPrice));

        if (Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(Quantity));

        Subtotal = UnitPrice * Quantity;
    }

    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(newQuantity));

        Quantity = newQuantity;
        CalculateSubtotal();
    }
}
