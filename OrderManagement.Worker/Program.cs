using OrderManagement.Worker.Services;
using OrderManagement.Infrastructure.Extensions;
using OrderManagement.Common.Helpers;
using OrderManagement.Application.Mappings;
using OrderManagement.Infrastructure.Services;

SQLitePCL.Batteries.Init();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddScoped<IServiceResponseHelper, ServiceResponseHelper>();

builder.Services.AddAutoMapper(typeof(OrderProfile));

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<OrderProcessingWorker>();

builder.Services.AddHostedService<OutboxPublisherBackgroundService>();

var host = builder.Build();

host.Run();
