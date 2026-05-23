namespace OrderingService.Domain;

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];
    public ShippingAddress ShippingAddress { get; private set; } = null!;
    public decimal TotalAmount => Items.Sum(i => i.UnitPrice * i.Quantity);
    public DateTime CreatedAt { get; private set; }

    public static Order Create(Guid customerId, ShippingAddress address)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            ShippingAddress = address,
            CreatedAt = DateTime.UtcNow,
        };
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify a confirmed order");

        Items.Add(new OrderItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            ProductName = productName,
            UnitPrice = unitPrice,
            Quantity = quantity,
        });
    }

    public void Confirm()
    {
        if (Items.Count == 0) throw new InvalidOperationException("Cannot confirm empty order");
        Status = OrderStatus.Confirmed;
    }

    public void Ship() => Status = OrderStatus.Shipped;
    public void Deliver() => Status = OrderStatus.Delivered;
    public void Cancel()
    {
        if (Status == OrderStatus.Delivered)
            throw new InvalidOperationException("Cannot cancel delivered order");
        Status = OrderStatus.Cancelled;
    }
}

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public record ShippingAddress(string Street, string City, string State, string ZipCode);

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled,
}
