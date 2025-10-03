namespace TMB_OrderManagement.Api.Models.Order
{
    public class AddOrderInput
    {
        public string Client { get; set; }
        public string Product { get; set; }
        public Decimal Price { get; set; }
    }
}
