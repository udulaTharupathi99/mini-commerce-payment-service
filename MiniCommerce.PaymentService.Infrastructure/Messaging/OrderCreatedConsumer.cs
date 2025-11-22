using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiniCommerce.PaymentService.Application.Events;
using MiniCommerce.PaymentService.Application.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniCommerce.PaymentService.Infrastructure.Messaging
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly string _host = "localhost";

        public OrderCreatedConsumer(IServiceProvider services)
        {
            _services = services;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Task.Run(() => StartConsuming("order.created", HandleMessage), stoppingToken);
            return Task.CompletedTask;
        }

        private void StartConsuming(string queue, Func<string, Task> handler)
        {
            var factory = new ConnectionFactory() { HostName = _host };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(queue: queue, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += async (_, ea) =>
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                await handler(json);
            };

            channel.BasicConsume(queue, autoAck: true, consumer);
        }

        private async Task HandleMessage(string json)
        {
            var evt = JsonSerializer.Deserialize<OrderCreatedEvent>(json);
            if (evt == null) return;

            using var scope = _services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<PaymentHandlerService>();

            var payment = await service.HandleOrderAsync(evt.OrderId, evt.CustomerId, evt.Total);
            Console.WriteLine($"Payment {payment.Status} for Order {evt.OrderId}");
        }
    }
}
