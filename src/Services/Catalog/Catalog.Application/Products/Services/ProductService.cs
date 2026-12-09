using Catalog.Application.Products.DTOs;
using Catalog.Application.Products.Interfaces;
using Catalog.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Products.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Name,request.Description, request.Price);

            await _repository.AddAsync(product, cancellationToken);

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(product);
        }

        public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);

            if (product is null)
            {
                return null;
            }

            return MapToResponse(product);
        }

        private static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse(product.Id,
                                        product.Name,
                                        product.Description,
                                        product.Price,
                                        product.IsActive,
                                        product.CreatedAtUtc);
        }
    }
}
