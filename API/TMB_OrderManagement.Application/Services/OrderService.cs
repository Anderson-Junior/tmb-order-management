using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TMB_OrderManagement.Application.Interfaces;
using TMB_OrderManagement.Application.SignaIR;
using TMB_OrderManagement.Domain.Entities;
using TMB_OrderManagement.Domain.Enums;
using TMB_OrderManagement.Domain.Exceptions;
using TMB_OrderManagement.Domain.Interfaces.Repositories;
using TMB_OrderManagement.Domain.Interfaces.Services;

namespace TMB_OrderManagement.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly ILogger<OrderService> _logger;
        private readonly IOrderRepository _orderRepository;
        private readonly IMessageBusService _busService;
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderService(
            ILogger<OrderService> logger, 
            IOrderRepository orderRepository, 
            IMessageBusService busService, 
            IHubContext<OrderHub> hubContext)
        {
            _orderRepository = orderRepository;
            _busService = busService;
            _logger = logger;
            _hubContext = hubContext;
        }

        public async Task AddOrder(Order order, CancellationToken cancellationToken)
        {
            try
            {
                await _orderRepository.AddOrder(order, cancellationToken);

                int retryCount = 3;
                for (int attempt = 1; attempt <= retryCount; attempt++)
                {
                    try
                    {
                        await _busService.SendMessage(order, cancellationToken);
                        break;
                    }
                    catch (TransientMessagingException tex)
                    {
                        _logger.LogWarning($"Attempt {attempt} to send message failed: {tex.Message}");
                        if (attempt == retryCount)
                            throw;
                        await Task.Delay(2000, cancellationToken);
                    }
                }
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, $"[OrderService - AddOrder] Database error for order {order.Id}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[OrderService - AddOrder] An unexpected error occurred for order {order.Id}");
                throw;
            }
        }

        public async Task UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _orderRepository.GetOrderById(orderId);
                if (order == null)
                    throw new ArgumentException("Order not found");

                order.UpdateStatus(newStatus, "WorkerService");

                await _orderRepository.UpdateStatusAsync(order, cancellationToken);

                await _hubContext.Clients.All.SendAsync("OrderStatusUpdated", new { orderId = order.Id, status = order.Status });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[OrderService - UpdateOrderStatusAsync] An unexpected error occurred for order {orderId}");
                throw;
            }
        }

        public async Task<Order> GetOrderById(Guid id)
        {
            return await _orderRepository.GetOrderById(id);
        }

        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _orderRepository.GetOrders();
        }
    }
}
