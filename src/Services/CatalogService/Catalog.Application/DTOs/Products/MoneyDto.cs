using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.DTOs.Orders
{
    public record MoneyDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; init; } = string.Empty;

    }
}
