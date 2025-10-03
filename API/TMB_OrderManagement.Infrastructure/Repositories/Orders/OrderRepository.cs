using Microsoft.EntityFrameworkCore;
using TMB_OrderManagement.Domain.Entities;
using TMB_OrderManagement.Domain.Interfaces.Repositories;
using TMB_OrderManagement.Infrastructure.Persistence.Contexts;

namespace TMB_OrderManagement.Infrastructure.Repositories.Orders
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddOrder(Order order, CancellationToken cancellationToken)
        {
            await _context.Orders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateStatusAsync(Order order, CancellationToken cancellationToken)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Order> GetOrderById(Guid id)
        {
            return await _context.Orders.FindAsync(id);        
        }

        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }
    }
}
