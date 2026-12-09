using Microsoft.EntityFrameworkCore;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using Order.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Repositories
{
    public class OrderRepository: IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            OrderEntity order,
            CancellationToken cancellationToken = default)
        {
            await _context.Orders.AddAsync(order, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<OrderEntity?> GetByIdAsync(
            Guid orderId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(
                    x => x.Id == orderId,
                    cancellationToken);
        }
    }
}
