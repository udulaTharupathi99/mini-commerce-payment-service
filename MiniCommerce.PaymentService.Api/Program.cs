using MiniCommerce.PaymentService.Application.Interfaces;
using MiniCommerce.PaymentService.Application.Services;
using MiniCommerce.PaymentService.Infrastructure.Messaging;
using MiniCommerce.PaymentService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddScoped<IEventPublisher, RabbitMqPublisher>();

//services.AddSingleton<RabbitMqPublisher>();
services.AddScoped<IPaymentProcessor, FakePaymentProcessor>();
services.AddScoped<PaymentHandlerService>();

// Background consumer
services.AddHostedService<OrderCreatedConsumer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();