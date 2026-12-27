using System.Globalization;
using Grpc.Core;
using Order.Application.Interfaces;
using Order.Infrastructure.Protos;

namespace Order.Infrastructure.Services;

public class GrpcProductCatalogClient : IProductCatalogClient
{
    private readonly ProductService.ProductServiceClient _client;

    public GrpcProductCatalogClient(
        ProductService.ProductServiceClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<ProductCatalogDto>> GetProductsByIdsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken = default)
    {
        if (productIds == null || productIds.Count == 0)
            return [];

        var request = new GetProductsByIdsRequest();

        request.ProductIds.Add(productIds.Distinct().Select(id => id.ToString()));

        var response = await _client.GetProductsByIdsAsync(request, cancellationToken: cancellationToken);

        var products = response.Products.Select(product =>
            new ProductCatalogDto(
                Guid.Parse(product.Id),
                product.Name,
                product.Sku,
                decimal.Parse(
                    product.Price,
                    CultureInfo.InvariantCulture),
                product.Currency,
                product.IsActive
            )).ToList();

        return products;
    }
}