using Catalog.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Products.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(
            Product product,
            CancellationToken cancellationToken);

        Task<Product?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);
    }
}
