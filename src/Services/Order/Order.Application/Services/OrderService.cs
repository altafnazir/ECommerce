using Order.Application.DTOs;
using Order.Application.Interfaces;
using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductCatalogClient _productCatalogClient;

        public OrderService(
            IOrderRepository orderRepository,
            IProductCatalogClient productCatalogClient)
        {
            _orderRepository = orderRepository;
            _productCatalogClient = productCatalogClient;
        }

        public async Task<OrderResponse> CreateAsync(
            CreateOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request.Items.Count == 0)
                throw new InvalidOperationException(
                    "An order must contain at least one item.");

            var order = OrderEntity.Create(request.CustomerId);

            foreach (var item in request.Items)
            {
                var product = await _productCatalogClient.GetProductAsync(
                    item.ProductId,
                    cancellationToken);

                if (product is null)
                    throw new InvalidOperationException(
                        $"Product {item.ProductId} was not found.");

                if (!product.IsActive)
                    throw new InvalidOperationException(
                        $"Product {product.ProductName} is inactive.");

                order.AddItem(
                    product.ProductId,
                    product.ProductName,
                    product.UnitPrice,
                    item.Quantity);
            }

            order.Place();

            await _orderRepository.AddAsync(order, cancellationToken);

            return MapToResponse(order);
        }

        public async Task<OrderResponse?> GetByIdAsync(
            Guid orderId,
            CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(
                orderId,
                cancellationToken);

            return order is null ? null : MapToResponse(order);
        }

        private static OrderResponse MapToResponse(OrderEntity order)
        {
            return new OrderResponse
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CreatedAtUtc = order.CreatedAtUtc,
                PlacedAtUtc = order.PlacedAtUtc,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,

                Items = order.Items.Select(item => new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    LineTotal = item.LineTotal
                }).ToList()
            };
        }
    }
}