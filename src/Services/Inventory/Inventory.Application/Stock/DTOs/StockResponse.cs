using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.Stock.DTOs
{
    public record StockResponse(Guid ProductId, int AvailableQuantity, int ReservedQuantity);
}
