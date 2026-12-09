using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Interfaces;
using Order.Infrastructure.ExternalServices.Catalog;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
                                                            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("OrderDb");
            services.AddDbContext<OrderDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddHttpClient<IProductCatalogClient, ProductCatalogHttpClient>(
            client =>
            {
                var catalogBaseUrl =
                    configuration["Services:Catalog:BaseUrl"];

                if (string.IsNullOrWhiteSpace(catalogBaseUrl))
                {
                    throw new InvalidOperationException(
                        "Catalog Service BaseUrl is not configured.");
                }

                client.BaseAddress = new Uri(catalogBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            return services;
        }
    }
}
