using Catalog.Application.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Products.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponse> CreateAsync(
            CreateProductRequest request,
            CancellationToken cancellationToken);

        Task<ProductResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);
    }
}
