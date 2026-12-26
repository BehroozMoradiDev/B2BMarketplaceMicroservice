using Catalog.Application.Features.Products.Command;
using Catalog.Application.Features.Products.DTOs;
using Catalog.Application.Services;
using Catalog.Domain.Entities;
using Catalog.Domain.ValueObjects;
using MediatR;
using Order.Application.DTOs.Orders;

namespace Catalog.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(IProductRepository productRepository , IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        this._unitOfWork = unitOfWork;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Check duplicate SKU
        var existingProduct = await _productRepository.GetBySkuAsync(request.SKU, cancellationToken);

        if (existingProduct is not null)
        {
            throw new InvalidOperationException("A product with this SKU already exists.");
        }

        // Create Money Value Object
        var price = new Money(request.Amount, request.Currency);

        // Create Product Entity
        var product = new Product(request.Name, request.Description, request.SKU, price);

        // Save Product
        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // Map Entity to DTO
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            SKU = product.SKU,
            Price = new MoneyDto
            {
                Amount = product.Price.Amount,
                Currency = product.Price.Currency
            },
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }
}