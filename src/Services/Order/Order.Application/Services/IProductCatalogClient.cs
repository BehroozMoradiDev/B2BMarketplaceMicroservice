namespace Order.Application.Interfaces;

public interface IProductCatalogClient
{
    Task<IReadOnlyList<ProductCatalogDto>> GetProductsByIdsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken = default);
}

public record ProductCatalogDto(
    Guid Id,
    string Name,
    string SKU,
    decimal Price,
    string Currency,
    bool IsActive);