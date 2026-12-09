using Order.Application.DTOs;
using Order.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.ExternalServices.Catalog
{
    public class ProductCatalogHttpClient : IProductCatalogClient
    {
        private readonly HttpClient _httpClient;

        public ProductCatalogHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProductDetailsDto?> GetProductAsync(
            Guid productId,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetAsync(
                $"api/Products/{productId}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var product = await response.Content
                .ReadFromJsonAsync<ProductCatalogResponse>(
                    cancellationToken: cancellationToken);

            if (product is null)
                throw new InvalidOperationException(
                    "Catalog Service returned an empty product response.");

            return new ProductDetailsDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                IsActive = product.IsActive
            };
        }
    }
}
