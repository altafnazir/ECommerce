using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.ExternalServices.Catalog
{
    internal record ProductCatalogResponse(
                                            Guid Id,
                                            string Name,
                                            string Description,
                                            decimal Price,
                                            bool IsActive,
                                            DateTime CreatedAtUtc);
}
