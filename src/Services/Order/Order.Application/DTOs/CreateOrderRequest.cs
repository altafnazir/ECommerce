using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Application.DTOs
{
    public class CreateOrderRequest
    {
        public Guid CustomerId { get; set; }

        public List<CreateOrderItemRequest> Items { get; set; } = [];
    }
}
