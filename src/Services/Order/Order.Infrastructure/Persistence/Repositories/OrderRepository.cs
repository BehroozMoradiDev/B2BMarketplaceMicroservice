using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _orderDbContext;

        public OrderRepository(OrderDbContext orderDbContext)
        {
            this._orderDbContext = orderDbContext;
        }
        public async Task AddAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default)
        {
            await _orderDbContext.AddAsync(order);
        }

        public Task<IReadOnlyList<Domain.Entities.Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Domain.Entities.Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Domain.Entities.Order order, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
