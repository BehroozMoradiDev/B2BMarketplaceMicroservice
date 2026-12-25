using MediatR;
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

        public CreateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var orderModel = Order.Domain.Entities.Order.Create(request.CustomerId, request.Currency);
            foreach (var item in request.Items)
            {
                //TODO: CatalogService
                orderModel.AddItem(item.ProductId, "TestProduct", 100, item.Quantity);
            }
            await _orderRepository.AddAsync(orderModel, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return orderModel.Id;
        }
    }
}
