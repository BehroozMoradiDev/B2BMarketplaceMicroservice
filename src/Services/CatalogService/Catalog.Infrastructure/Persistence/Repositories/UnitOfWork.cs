using Catalog.Application.Services;
using Catalog.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CatalogDbContext _dbContext;

        public UnitOfWork(CatalogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
