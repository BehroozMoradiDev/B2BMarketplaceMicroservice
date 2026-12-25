using Order.Domain.Enums;
using Order.Domain.Exceptions;
using Order.Domain.ValueObjects;

namespace Order.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public Money TotalAmount { get; private set; } = null!;

    public DateTime CreatedAt { get; private set; }

    private Order()
    {
    }

    private Order(Guid customerId, string currency)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("CustomerId is required.");

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        TotalAmount = Money.Zero(currency);
        CreatedAt = DateTime.UtcNow;
    }

    public static Order Create(Guid customerId, string currency)
    {
        return new Order(customerId, currency);
    }

    public void AddItem(
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException(
                "Cannot modify an order that is not pending.");

        var existingItem = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (existingItem is not null)
            throw new DomainException(
                "Product already exists in the order.");

        var item = new OrderItem(
            productId,
            productName,
            unitPrice,
            quantity);

        _items.Add(item);

        RecalculateTotal();
    }

    public void ReserveInventory()
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException(
                "Order cannot reserve inventory in its current state.");

        if (_items.Count == 0)
            throw new DomainException(
                "Cannot reserve inventory for an empty order.");

        Status = OrderStatus.InventoryReserved;
    }

    public void MarkAsPaid()
    {
        if (Status != OrderStatus.InventoryReserved)
            throw new DomainException(
                "Only orders with reserved inventory can be paid.");

        Status = OrderStatus.Paid;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Paid)
            throw new DomainException(
                "Paid orders cannot be cancelled.");

        if (Status == OrderStatus.Cancelled)
            throw new DomainException(
                "Order is already cancelled.");

        Status = OrderStatus.Cancelled;
    }

    private void RecalculateTotal()
    {
        var total = _items.Sum(x => x.Subtotal);

        TotalAmount = new Money(
            total,
            TotalAmount.Currency);
    }
}