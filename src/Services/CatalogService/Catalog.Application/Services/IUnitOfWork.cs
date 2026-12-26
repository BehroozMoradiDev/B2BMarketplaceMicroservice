using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Services
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
