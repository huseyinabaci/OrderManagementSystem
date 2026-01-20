using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Abstractions.Messaging;
using OrderManagement.Domain.Abstractions.Repositories;
using OrderManagement.Infrastructure.Messaging;
using OrderManagement.Infrastructure.Repositories;
using OrderManagement.Persistence.Contexts.Main;
using System.Text;
using System.Text.Json;

namespace OrderManagement.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=orders.db";

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));

            services.Configure<RabbitMqSettings>(
                configuration.GetSection(RabbitMqSettings.SectionName));

            services.Configure<OrderManagement.Common.Settings.WorkerSettings>(
                configuration.GetSection(OrderManagement.Common.Settings.WorkerSettings.SectionName));

            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddSingleton<IRabbitMqConnectionFactory, RabbitMqConnectionFactory>();

            services.AddSingleton<IMessageProducer, RabbitMqProducer>();

            services.AddHostedService<RabbitMqInitializer>();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(OrderManagement.Application.Features.Order.Commands.CreateOrder.CreateOrderCommand).Assembly));

            return services;
        }

        public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.EnsureCreatedAsync();
        }
    }

}
