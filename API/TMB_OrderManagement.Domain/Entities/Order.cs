using System.Text.Json.Serialization;
using TMB_OrderManagement.Domain.Enums;

namespace TMB_OrderManagement.Domain.Entities
{
    public class Order
    {
        private readonly List<OrderStatusHistory> _orderStatusHistories = new();

        public Order(string client, string product, decimal price)
        {
            Id = Guid.NewGuid();
            Client = string.IsNullOrWhiteSpace(client) ? throw new ArgumentException("Client required") : client;
            Product = string.IsNullOrWhiteSpace(product) ? throw new ArgumentException("Product required") : product;
            Price = price <= 0 ? throw new ArgumentException("Price must be positive") : price;
            Status = OrderStatus.Pending;
            CreateDate = DateTime.Now.ToUniversalTime();

            _orderStatusHistories.Add(new OrderStatusHistory(Id, Status, null));
        }

        public Guid Id { get; init; }
        public string Client { get; init; }
        public string Product { get; init; }
        public Decimal Price { get; init; }
        public OrderStatus Status { get; set; }
        public DateTime CreateDate { get; set; }

        [JsonIgnore]
        public IReadOnlyCollection<OrderStatusHistory> OrderStatusHistories => _orderStatusHistories.AsReadOnly();

        public void UpdateStatus(OrderStatus newStatus, string changedBy)
        {
            if (!IsValidStatusTransition(Status, newStatus))
                throw new InvalidOperationException($"Invalid status transition from {Status} to {newStatus}");

            Status = newStatus;
            _orderStatusHistories.Add(new OrderStatusHistory(Id, newStatus, changedBy));
        }

        private bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
        {
            return (current == OrderStatus.Pending && next == OrderStatus.Processing) ||
                   (current == OrderStatus.Processing && next == OrderStatus.Finished);
        }
    }
}
