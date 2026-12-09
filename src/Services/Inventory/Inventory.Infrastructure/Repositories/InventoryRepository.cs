using Inventory.Application.Stock.Interfaces;
using Inventory.Domain.Stock.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryItem?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
        {
            return await _context.InventoryItems.FirstOrDefaultAsync(
                                                                    x => x.ProductId == productId,
                                                                    cancellationToken);
        }

        public async Task AddAsync(InventoryItem inventoryItem, CancellationToken cancellationToken)
        {
            await _context.InventoryItems.AddAsync(inventoryItem, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
