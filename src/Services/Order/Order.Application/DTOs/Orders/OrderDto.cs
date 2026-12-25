using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.DTOs.Orders
{
    public record OrderDto
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public OrderStatus Status { get; set; }

        public IReadOnlyList<OrderItemDto> Items { get; init; } = [];

        public MoneyDto TotalAmount { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

    }
}
