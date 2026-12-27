using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Interfaces;
using Order.Application.Services;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Persistence.Repositories;
using Order.Infrastructure.Protos;
using Order.Infrastructure.Services;

namespace Order.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<OrderDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("OrderDatabase")));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddGrpcClient<ProductService.ProductServiceClient>(options =>
            {
                options.Address = new Uri(
                    configuration["GrpcServices:Catalog"]!);
            });

            services.AddScoped<IProductCatalogClient, GrpcProductCatalogClient>();

            return services;
        }
    }
}