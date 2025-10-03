using Microsoft.EntityFrameworkCore;
using TMB_OrderManagement.Application.Interfaces;
using TMB_OrderManagement.Application.Services;
using TMB_OrderManagement.Domain.Interfaces.Repositories;
using TMB_OrderManagement.Domain.Interfaces.Services;
using TMB_OrderManagement.Infrastructure.Persistence.Contexts;
using TMB_OrderManagement.Infrastructure.Repositories.Orders;
using TMB_OrderManagement.Infrastructure.Services;
using TMB_OrderManagement.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();

builder.Services.AddSignalRCore();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IMessageBusService, MessageBusService>();

var host = builder.Build();

host.Run();
