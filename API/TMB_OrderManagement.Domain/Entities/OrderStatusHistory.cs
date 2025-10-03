using TMB_OrderManagement.Domain.Enums;

namespace TMB_OrderManagement.Domain.Entities
{
    public class OrderStatusHistory
    {
        public OrderStatusHistory(Guid orderId, OrderStatus status, string? changedBy)
        {
            Id = Guid.NewGuid();
            OrderId = orderId;
            Status = status;
            ChangedAt = DateTime.Now.ToUniversalTime();
            ChangedBy = changedBy;
        }

        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? ChangedBy { get; set; }
        public Order Order { get; set; }
    }
}
