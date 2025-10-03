using Azure.Messaging.ServiceBus;
using TMB_OrderManagement.Domain.Enums;
using TMB_OrderManagement.Domain.Interfaces.Services;

namespace TMB_OrderManagement.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IConfiguration _config;
        private ServiceBusClient _client;
        private ServiceBusProcessor _processor;
        private readonly IServiceProvider _serviceProvider;

        public Worker(ILogger<Worker> logger, IConfiguration config, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _config = config;
            _serviceProvider = serviceProvider;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            var connectionString = _config["AzureServiceBus"];
            var queueName = _config["AzureQueueName"];

            _client = new ServiceBusClient(connectionString);
            _processor = _client.CreateProcessor(queueName, new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 1,
                AutoCompleteMessages = false
            });

            _processor.ProcessMessageAsync += MessageHandler;
            _processor.ProcessErrorAsync += ErrorHandler;

            await _processor.StartProcessingAsync(cancellationToken);
            _logger.LogInformation("Worker listening to Service Bus queue using Azure.Messaging.ServiceBus.");
        }

        private async Task MessageHandler(ProcessMessageEventArgs args)
        {
            string orderId = args.Message.CorrelationId;
            if (!Guid.TryParse(orderId, out Guid guidOrderId))
            {
                _logger.LogError("Invalid CorrelationId: " + orderId);
                await args.AbandonMessageAsync(args.Message);
                return;
            }
            using (var scope = _serviceProvider.CreateScope())
            {
                var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                try
                {
                    await orderService.UpdateOrderStatusAsync(guidOrderId, OrderStatus.Processing, args.CancellationToken);

                    await Task.Delay(5000); // Simulate processing

                    await orderService.UpdateOrderStatusAsync(guidOrderId, OrderStatus.Finished, args.CancellationToken);

                    await args.CompleteMessageAsync(args.Message);
                    _logger.LogInformation("Order processed and message removed.");
                }
                catch (ArgumentException ex)
                {
                    _logger.LogWarning(ex, "Order not found. Abandoning.");
                    await args.AbandonMessageAsync(args.Message);
                }
                catch (InvalidOperationException ex)
                {
                    _logger.LogWarning(ex, "Invalid status transition.");
                    await args.AbandonMessageAsync(args.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Internal error. Message will not be removed from the queue.");
                    throw;
                }
            }
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            _logger.LogError(args.Exception, $"Service Bus Error: {args.ErrorSource}");
            return Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await _processor.StopProcessingAsync();
            await _client.DisposeAsync();
            _logger.LogInformation("Worker stopped.");
            await base.StopAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.CompletedTask;
        }
    }
}
