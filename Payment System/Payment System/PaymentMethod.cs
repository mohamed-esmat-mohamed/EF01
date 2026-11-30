using System;
using System.Collections.Generic;
using System.Text;

namespace Payment_System
{
    public abstract class PaymentMethod
    {
        protected PaymentMethod(decimal amount)
        {
            Amount = amount;
        }
        public decimal Amount { get; set; }
         
        public void PrintReceipt()
        {
            Console.WriteLine($"CreditCardPayment paid{Amount}");
        }
        public abstract void Pay();
    }
}
