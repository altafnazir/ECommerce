using Order.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateAsync(
            CreateOrderRequest request,
            CancellationToken cancellationToken = default);

        Task<OrderResponse?> GetByIdAsync(
            Guid orderId,
            CancellationToken cancellationToken = default);
    }
}
