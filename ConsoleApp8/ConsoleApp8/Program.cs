using System;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library lib = new Library("");

            lib.AddBook(new Book("", ""));
            lib.AddBook(new Book("",""));

            Console.WriteLine(lib[0]);
            Console.WriteLine(lib[""]);
            Console.WriteLine(lib.BookCount);




        }
    }
}