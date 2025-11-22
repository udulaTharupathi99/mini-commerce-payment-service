using MiniCommerce.PaymentService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.PaymentService.Infrastructure.Services
{
    public class FakePaymentProcessor : IPaymentProcessor
    {
        private static readonly Random _random = new();

        public Task<bool> ProcessPaymentAsync(Guid orderId, Guid customerId, decimal amount)
        {
            // Simulate real payment API delay
            Thread.Sleep(1000);

            // 80% success rate
            bool success = _random.Next(1, 100) <= 90;
            return Task.FromResult(success);
        }
    }
}
