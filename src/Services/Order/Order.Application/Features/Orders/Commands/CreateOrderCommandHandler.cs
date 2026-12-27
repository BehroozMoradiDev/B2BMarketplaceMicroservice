using MediatR;
using Order.Application.Interfaces;
using Order.Application.Services;
using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductCatalogClient _productCatalogClient;

        public CreateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IProductCatalogClient productCatalogClient)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _productCatalogClient = productCatalogClient;
        }
        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // 1. استخراج شناسه محصولات
            var productIds = request.Items.Select(x => x.ProductId).Distinct().ToList();

            // 2. دریافت اطلاعات محصولات از Catalog با یک درخواست gRPC
            var products = await _productCatalogClient.GetProductsByIdsAsync(productIds, cancellationToken);

            // 3. تبدیل محصولات به Dictionary برای دسترسی سریع
            var productsById = products.ToDictionary(x => x.Id);

            // 4. بررسی وجود تمام محصولات
            var missingProductIds = productIds.Where(id => !productsById.ContainsKey(id)).ToList();

            if (missingProductIds.Count > 0)
            {
                throw new InvalidOperationException($"Products not found: {string.Join(", ", missingProductIds)}");
            }

            // 5. بررسی فعال بودن محصولات و یکسان بودن ارز
            foreach (var product in products)
            {
                if (!product.IsActive)
                {
                    throw new InvalidOperationException($"Product '{product.Name}' is inactive.");
                }

                if (!string.Equals(product.Currency, request.Currency, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"Product '{product.Name}' has a different currency.");
                }
            }

            // 6. ساخت سفارش
            var orderModel = Order.Domain.Entities.Order.Create(request.CustomerId, request.Currency);

            // 7. اضافه کردن اقلام با اطلاعات واقعی Catalog
            foreach (var item in request.Items)
            {
                var product = productsById[item.ProductId];

                orderModel.AddItem(product.Id, product.Name, product.Price, item.Quantity);
            }

            // 8. ذخیره سفارش
            await _orderRepository.AddAsync(orderModel, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return orderModel.Id;
        }
    }
}
