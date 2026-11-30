namespace Payment_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaymentMethod cashPayment = new CashPayment(100);
            cashPayment.Pay();
            cashPayment.PrintReceipt();
            PaymentMethod creditCardPayment = new CreditCardPayment(200);
            creditCardPayment.Pay();
            creditCardPayment.PrintReceipt();
            if (creditCardPayment is IRefundable refundable)
            {
                refundable.Refund();
            }
        }
    }
}
