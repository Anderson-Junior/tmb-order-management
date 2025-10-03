using TMB_OrderManagement.Domain.Entities;
using TMB_OrderManagement.Domain.Enums;

namespace TMB_OrderManagement.Domain.Interfaces.Services
{
    public interface IOrderService
    {
        Task AddOrder(Order order, CancellationToken cancellationToken);
        Task UpdateOrderStatusAsync(Guid orderId, OrderStatus newStatus, CancellationToken cancellationToken);
        Task<Order> GetOrderById(Guid id);
        Task<IEnumerable<Order>> GetOrders();
    }
}
