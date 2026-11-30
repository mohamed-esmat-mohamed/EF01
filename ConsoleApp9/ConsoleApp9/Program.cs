using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] numbers = new int[n];

        Console.WriteLine("Enter the elements:");
        for (int i = 0; i < n; i++)
        {
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        bool isSorted = true;

        for (int i = 0; i < n - 1; i++)
        {
            if (numbers[i] > numbers[i + 1])
            {
                isSorted = false;
                break;
            }
        }

        if (isSorted)
        {
            Console.WriteLine("Sorted");
        }
        else
        {
            Console.WriteLine("Not Sorted");
        }
    }
}