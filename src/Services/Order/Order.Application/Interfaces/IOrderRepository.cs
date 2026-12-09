using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task AddAsync(
            OrderEntity order,
            CancellationToken cancellationToken = default);

        Task<OrderEntity?> GetByIdAsync(
            Guid orderId,
            CancellationToken cancellationToken = default);
    }
}
