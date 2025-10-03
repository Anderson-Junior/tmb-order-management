using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using TMB_OrderManagement.Application.Interfaces;
using TMB_OrderManagement.Domain.Entities;
using TMB_OrderManagement.Domain.Exceptions;

namespace TMB_OrderManagement.Infrastructure.Services
{
    public class MessageBusService : IMessageBusService
    {
        private readonly ILogger<MessageBusService> _logger;
        private readonly IConfiguration _config;
        private readonly string _connectionString;
        private readonly string _queueName;
        private readonly ServiceBusClient _client;
        private readonly ServiceBusSender _sender;

        public MessageBusService(ILogger<MessageBusService> logger, IConfiguration config)
        {
            _logger = logger;
            _connectionString = config["AzureServiceBus"];
            _queueName = config["AzureQueueName"];
            _client = new ServiceBusClient(_connectionString);
            _sender = _client.CreateSender(_queueName);
        }

        public async Task SendMessage(Order order, CancellationToken cancellationToken)
        {
            try
            {
                var message = JsonSerializer.Serialize(order);
                var busMessage = new ServiceBusMessage(Encoding.UTF8.GetBytes(message))
                {
                    CorrelationId = order.Id.ToString()
                };
                busMessage.ApplicationProperties.Add("EventType", "OrderCreated");

                await _sender.SendMessageAsync(busMessage, cancellationToken);
            }
            catch (ServiceBusException ex) when (ex.IsTransient)
            {
                _logger.LogWarning($"Transient error sending message for order {order.Id}: {ex.Message}");
                throw new TransientMessagingException("Transient error sending message to Service Bus", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[MessageBusService - SendMessage] Unexpected error sending message for order {order.Id}: {ex.Message}");
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _sender.DisposeAsync();
            await _client.DisposeAsync();
        }
    }
}
