using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.Services
{
    public interface IOrderRepository
    {
        Task AddAsync(Order.Domain.Entities.Order order, CancellationToken cancellationToken = default);

        Task<Order.Domain.Entities.Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Order.Domain.Entities.Order>> GetByCustomerIdAsync(Guid customerId,CancellationToken cancellationToken = default);

        Task UpdateAsync(Order.Domain.Entities.Order order, CancellationToken cancellationToken = default);
    }
}
