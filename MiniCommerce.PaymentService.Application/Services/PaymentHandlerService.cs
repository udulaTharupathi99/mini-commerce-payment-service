using MiniCommerce.PaymentService.Application.Interfaces;
using MiniCommerce.PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.PaymentService.Application.Services
{
    public class PaymentHandlerService
    {
        private readonly IPaymentProcessor _processor;
        private readonly IEventPublisher _publisher;

        public PaymentHandlerService(IPaymentProcessor processor, IEventPublisher publisher)
        {
            _processor = processor;
            _publisher = publisher;
        }

        public async Task<Payment> HandleOrderAsync(Guid orderId, Guid customerId, decimal total)
        {
            var payment = new Payment
            {
                OrderId = orderId,
                CustomerId = customerId,
                Amount = total
            };

            bool success = await _processor.ProcessPaymentAsync(orderId, customerId, total);

            payment.Status = success ? "Success" : "Failed";

            var evt = new Application.Events.PaymentResultEvent
            {
                OrderId = orderId,
                PaymentId = payment.Id,
                Success = success,
                Message = success ? "Payment successful" : "Payment failed"
            };

            _publisher.Publish(success ? "payment.success" : "payment.failed", evt);
            return payment;
        }
    }
}
