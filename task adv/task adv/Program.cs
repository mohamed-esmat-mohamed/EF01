namespace task_adv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = { 1, 2, 3, 4 };
            //int target = 3;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    for (int j = i + 1; j < numbers.Length; j++)
            //    {
            //        if (numbers[i] + numbers[j] == target)
            //        {
            //            Console.WriteLine($"[{numbers[i]}, {numbers[j]}]");
            //        }
            //    }
            //}



            int[] numbers = { 1, 2, 3, 4 };
            int target = 3;
            HashSet<int> s = new HashSet<int>();
            foreach (int num in numbers)
            {
                int n = target - num;
                if (s.Contains(num))
                {
                    Console.WriteLine($"{n} , {num}");
                }
                s.Add(num);
            }
        }
    }
}
