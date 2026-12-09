using Inventory.Application.Stock.DTOs;
using Inventory.Application.Stock.Interfaces;
using Inventory.Domain.Stock.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.Stock.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<StockResponse> AddStockAsync(AddStockRequest request, CancellationToken cancellationToken)
        {
            var inventory = await _repository.GetByProductIdAsync(request.ProductId, cancellationToken);

            if (inventory is null)
            {
                inventory = new InventoryItem(request.ProductId, request.Quantity);

                await _repository.AddAsync(inventory, cancellationToken);
            }
            else
            {
                inventory.AddStock(request.Quantity);
            }

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(inventory);
        }

        public async Task<StockResponse?> GetStockAsync(Guid productId, CancellationToken cancellationToken)
        {
            var inventory = await _repository.GetByProductIdAsync(productId, cancellationToken);

            return inventory is null ? null : MapToResponse(inventory);
        }

        public async Task<StockResponse> ReserveStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
        {
            var inventory = await GetInventoryOrThrowAsync(productId, cancellationToken);

            inventory.ReserveStock(quantity);

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(inventory);
        }

        public async Task<StockResponse> ReleaseStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
        {
            var inventory = await GetInventoryOrThrowAsync(productId,cancellationToken);

            inventory.ReleaseStock(quantity);

            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(inventory);
        }

        private async Task<InventoryItem> GetInventoryOrThrowAsync(Guid productId, CancellationToken cancellationToken)
        {
            var inventory = await _repository.GetByProductIdAsync(productId, cancellationToken);

            return inventory ?? throw new KeyNotFoundException($"Inventory not found for product {productId}.");
        }

        private static StockResponse MapToResponse(InventoryItem inventory)
        {
            return new StockResponse(inventory.ProductId, inventory.AvailableQuantity, inventory.ReservedQuantity);
        }
    }
}
