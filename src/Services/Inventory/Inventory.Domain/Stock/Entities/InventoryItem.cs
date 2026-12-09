using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Stock.Entities
{
    public class InventoryItem
    {
        private InventoryItem()
        {
        }

        public InventoryItem(Guid productId, int quantity)
        {
            if (productId == Guid.Empty)
                throw new ArgumentException("Invalid product ID.");

            if (quantity < 0)
                throw new ArgumentException(
                    "Quantity cannot be negative.");

            Id = Guid.NewGuid();
            ProductId = productId;
            AvailableQuantity = quantity;
            ReservedQuantity = 0;
        }

        public Guid Id { get; private set; }

        public Guid ProductId { get; private set; }

        public int AvailableQuantity { get; private set; }

        public int ReservedQuantity { get; private set; }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            AvailableQuantity += quantity;
        }

        public void ReserveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (AvailableQuantity < quantity)
                throw new InvalidOperationException(
                    "Insufficient stock available.");

            AvailableQuantity -= quantity;
            ReservedQuantity += quantity;
        }

        public void ReleaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (ReservedQuantity < quantity)
                throw new InvalidOperationException(
                    "Insufficient reserved stock.");

            ReservedQuantity -= quantity;
            AvailableQuantity += quantity;
        }
    }
}
