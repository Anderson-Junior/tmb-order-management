namespace TMB_OrderManagement.Domain.Exceptions
{
    public class TransientMessagingException : Exception
    {
        public TransientMessagingException() { }
        public TransientMessagingException(string message) : base(message) { }
        public TransientMessagingException(string message, Exception inner) : base(message, inner) { }
    }

}
