using System;
using System.Collections.Generic;
using System.Text;

namespace Payment_System
{
    internal class CreditCardPayment : PaymentMethod, IRefundable
    {
        public CreditCardPayment(decimal amount) : base(amount)
        {
        }
        public override void Pay()
        {
            Console.WriteLine($"Paid {Amount} With credit card.");
        }
        public void Refund()
        {
            Console.WriteLine($"Refunded {Amount} to credit card.");
        }
       
    }
}
