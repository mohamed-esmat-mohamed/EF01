using ;























namespace TaskOv
{
    class Program
    {
        static bool ProcessPayment(PaymentMethod paymentMethod, int amount)
        {
            return paymentMethod.Charge(amount);
        }

        static void Main()
        {
            CreditCard creditCard = new CreditCard(500, 300);

            bool creditResult = ProcessPayment(creditCard, 700);

            Console.WriteLine("Credit Card:");
            Console.WriteLine($"Success: {creditResult}");
            Console.WriteLine($"Remaining Balance: {creditCard.Balance}");

            Console.WriteLine();

            DebitCard debitCard = new DebitCard(500);

            bool debitResult = ProcessPayment(debitCard, 700);

            Console.WriteLine("Debit Card:");
            Console.WriteLine($"Success: {debitResult}");
            Console.WriteLine($"Remaining Balance: {debitCard.Balance}");
        }
    }
}