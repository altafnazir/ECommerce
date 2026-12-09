using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Application.Products.DTOs
{
    public record ProductResponse(
                                    Guid Id,
                                    string Name,
                                    string Description,
                                    decimal Price,
                                    bool IsActive,
                                    DateTime CreatedAtUtc);
}
