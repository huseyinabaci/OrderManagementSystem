using FluentValidation;
using OrderManagement.Infrastructure.Middleware;
using OrderManagement.Application.DTOs;
using OrderManagement.Infrastructure.Extensions;
using OrderManagement.Common.Helpers;
using MediatR;
using OrderManagement.Application.Behaviors;
using OrderManagement.Application.Features.Order.Commands.CreateOrder;

var builder = WebApplication.CreateBuilder(args);

SQLitePCL.Batteries.Init();

builder.Services.AddControllers();

builder.Services.AddScoped<IServiceResponseHelper, ServiceResponseHelper>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderCommandValidator>();

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddAutoMapper(typeof(OrderManagement.WebAPI.Mappings.OrderProfile), typeof(OrderManagement.Application.Mappings.OrderProfile));

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Order Management API",
        Version = "v1",
        Description = "A scalable backend service for e-commerce order management"
    });
});

var app = builder.Build();

await app.Services.EnsureDatabaseCreatedAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Order Management API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();