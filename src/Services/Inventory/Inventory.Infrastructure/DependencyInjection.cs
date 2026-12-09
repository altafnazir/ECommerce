using Inventory.Application.Stock.Interfaces;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
                                            this IServiceCollection services,
                                            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("InventoryDb");

            services.AddDbContext<InventoryDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IInventoryRepository, InventoryRepository>();

            return services;
        }
    }
}
