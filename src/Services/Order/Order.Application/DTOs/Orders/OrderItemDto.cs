using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.DTOs.Orders
{
    public record OrderItemDto
    {
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }

        public string ProductName { get; set; } = null!;

        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        public decimal Subtotal => UnitPrice * Quantity;

    }
}
