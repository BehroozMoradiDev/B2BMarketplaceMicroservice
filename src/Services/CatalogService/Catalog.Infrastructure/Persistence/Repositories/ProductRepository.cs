using Catalog.Application.Services;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _catalogDbContext;

        public ProductRepository(CatalogDbContext catalogDbContext)
        {
            this._catalogDbContext = catalogDbContext;
        }
        public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
        {
            await _catalogDbContext.AddAsync(product);
        }

        public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
        {
            return await _catalogDbContext.Products.FirstOrDefaultAsync(x => x.SKU == sku, cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken = default)
        {
            return await _catalogDbContext.Products.Where(x => productIds.Contains(x.Id)).ToListAsync(cancellationToken);
        }
    }
}
