using Catalog.Api.Protos;
using Catalog.Application.Services;
using Grpc.Core;
using System.Globalization;

namespace Catalog.Api.GrpcServices;

public class ProductGrpcService : ProductService.ProductServiceBase
{
    private readonly IProductRepository _productRepository;

    public ProductGrpcService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public override async Task<GetProductsByIdsResponse> GetProductsByIds(
        GetProductsByIdsRequest request,
        ServerCallContext context)
    {
        var productIds = request.ProductIds
            .Select(Guid.Parse)
            .Distinct()
            .ToList();

        var products = await _productRepository.GetByIdsAsync(
            productIds,
            context.CancellationToken);

        var response = new GetProductsByIdsResponse();

        foreach (var product in products)
        {
            response.Products.Add(new ProductInfo
            {
                Id = product.Id.ToString(),
                Name = product.Name,
                Sku = product.SKU,
                Price = product.Price.Amount.ToString(CultureInfo.InvariantCulture),
                Currency = product.Price.Currency,
                IsActive = product.IsActive
            });
        }

        return response;
    }
}