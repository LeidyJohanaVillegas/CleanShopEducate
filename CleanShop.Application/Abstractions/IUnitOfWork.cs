using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Application.Abstractions
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        // Task<int> SaveAsynkc();

        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task ExecuteTransactionAsync(Func<CancellationToken , Task> operation, CancellationToken ct = default);
    }
}