using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using TMB_OrderManagement.Api.Configuration;
using TMB_OrderManagement.Application.Interfaces;
using TMB_OrderManagement.Application.Services;
using TMB_OrderManagement.Application.SignaIR;
using TMB_OrderManagement.Domain.Interfaces.Repositories;
using TMB_OrderManagement.Domain.Interfaces.Services;
using TMB_OrderManagement.Infrastructure.Persistence.Contexts;
using TMB_OrderManagement.Infrastructure.Repositories.Orders;
using TMB_OrderManagement.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
    );
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IMessageBusService, MessageBusService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TMB Order Management - API",
        Version = "v1",
        Description = "API for managing orders.",
        Contact = new OpenApiContact
        {
            Name = "Anderson",
            Email = "anderson@gmail.com",
            Url = new Uri("https://github.com/Anderson-Junior")
        },
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

builder.Services.ConfigureHealthChecks(builder.Configuration);

var app = builder.Build();

app.UseCors("AllowFrontend");

app.MapHealthChecks("/api/health", new HealthCheckOptions()
{
    Predicate = _ => true,
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseHealthChecksUI(options =>
{
    options.UIPath = "/healthcheck-ui";
    options.AddCustomStylesheet("./Configuration/Custom.css");
});

// Mapear o Hub
app.MapHub<OrderHub>("/orderHub");

// Automatically apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
