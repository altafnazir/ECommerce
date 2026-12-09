using Order.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Domain.Entities
{
    public class OrderEntity
    {
        private readonly List<OrderItem> _items = [];

        public Guid Id { get; private set; }

        public Guid CustomerId { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime? PlacedAtUtc { get; private set; }

        public OrderStatus Status { get; private set; }

        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        public decimal TotalAmount => _items.Sum(x => x.LineTotal);

        private OrderEntity()
        {
        }

        private OrderEntity(Guid customerId)
        {
            Id = Guid.NewGuid();
            CustomerId = customerId;
            CreatedAtUtc = DateTime.UtcNow;
            Status = OrderStatus.Draft;
        }

        public static OrderEntity Create(Guid customerId)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("Invalid customer ID.");

            return new OrderEntity(customerId);
        }

        public void AddItem(
            Guid productId,
            string productName,
            decimal unitPrice,
            int quantity)
        {
            if (Status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Items can only be added to draft orders.");

            if (_items.Any(x => x.ProductId == productId))
                throw new InvalidOperationException(
                    "Product already exists in this order.");

            var item = new OrderItem(
                productId,
                productName,
                unitPrice,
                quantity);

            _items.Add(item);
        }

        public void Place()
        {
            if (Status != OrderStatus.Draft)
                throw new InvalidOperationException(
                    "Only draft orders can be placed.");

            if (_items.Count == 0)
                throw new InvalidOperationException(
                    "Cannot place an empty order.");

            Status = OrderStatus.Placed;
            PlacedAtUtc = DateTime.UtcNow;
        }

        public void Confirm()
        {
            if (Status != OrderStatus.Placed)
                throw new InvalidOperationException(
                    "Only placed orders can be confirmed.");

            Status = OrderStatus.Confirmed;
        }

        public void Cancel()
        {
            if (Status != OrderStatus.Draft &&
                Status != OrderStatus.Placed)
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            Status = OrderStatus.Cancelled;
        }
    }

}
