using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCommerce.PaymentService.Application.Interfaces
{
    public interface IPaymentProcessor
    {
        Task<bool> ProcessPaymentAsync(Guid orderId, Guid customerId, decimal amount);
    }
}
