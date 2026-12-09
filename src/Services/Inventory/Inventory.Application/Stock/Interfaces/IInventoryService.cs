using Inventory.Application.Stock.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.Stock.Interfaces
{
    public interface IInventoryService
    {
        Task<StockResponse> AddStockAsync(
            AddStockRequest request,
            CancellationToken cancellationToken);

        Task<StockResponse?> GetStockAsync(
            Guid productId,
            CancellationToken cancellationToken);

        Task<StockResponse> ReserveStockAsync(
            Guid productId,
            int quantity,
            CancellationToken cancellationToken);

        Task<StockResponse> ReleaseStockAsync(
            Guid productId,
            int quantity,
            CancellationToken cancellationToken);
    }
}
