using TMB_OrderManagement.Domain.Entities;

namespace TMB_OrderManagement.Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task AddOrder(Order order, CancellationToken cancellationToken);
        Task UpdateStatusAsync(Order order, CancellationToken cancellationToken);
        Task<Order> GetOrderById(Guid id);
        Task<IEnumerable<Order>> GetOrders();
    }
}
