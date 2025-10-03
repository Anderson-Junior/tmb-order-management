using TMB_OrderManagement.Domain.Entities;

namespace TMB_OrderManagement.Application.Interfaces
{
    public interface IMessageBusService
    {
        Task SendMessage(Order order, CancellationToken cancellationToken);
    }
}
