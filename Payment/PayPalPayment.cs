using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Payment
{
    public class PayPalPayment : IPaymentProcessor
    {
        public void ProcessPayment(decimal amount)
        {
            // Implement PayPal payment processing logic here
            Console.WriteLine($"Processing PayPal payment of {amount:C}");
        }
    }
}
