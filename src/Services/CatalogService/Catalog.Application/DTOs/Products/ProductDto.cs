using Catalog.Application.Features.Products.DTOs;
using Order.Application.DTOs.Orders;

namespace Catalog.Application.Features.Products.DTOs;

public record ProductDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string SKU { get; init; } = string.Empty;

    public MoneyDto Price { get; init; } = null!;

    public bool IsActive { get; init; }

    public DateTime CreatedAt { get; init; }
}