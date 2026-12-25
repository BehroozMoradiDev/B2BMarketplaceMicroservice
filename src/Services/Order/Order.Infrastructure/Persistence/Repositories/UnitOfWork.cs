using Order.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OrderDbContext _dbContext;

        public UnitOfWork(OrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
