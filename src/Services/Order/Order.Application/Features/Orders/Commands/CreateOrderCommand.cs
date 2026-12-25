using MediatR;
using Order.Application.DTOs.Orders;
using Order.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Features.Orders.Commands
{
    public record CreateOrderCommand : IRequest<Guid>
    {
        public Guid CustomerId { get; init; }

        public string Currency { get; init; } = string.Empty;

        public IReadOnlyList<CreateOrderItemModel> Items { get; init; } = [];
    }
    public record CreateOrderItemModel
    {
        public Guid ProductId { get; init; }

        public int Quantity { get; init; }
    }
}
