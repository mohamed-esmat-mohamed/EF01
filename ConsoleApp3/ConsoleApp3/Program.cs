using System;

class Book
{
    public string Title;
    public int Pages;

    public override string ToString()
    {
        return $"Title: {Title}, Pages: {Pages}";
    }
}

class Program
{
    static void Main()
    {
        // 1. Create Book object and store it in object variable
        #region
        Book book = new Book();
        book.Title = "C# Basics";
        book.Pages = 464;

        object obj = book;

        Console.WriteLine(obj);
        #endregion


        // 2. ToString(), Equals(), GetHashCode(), GetType()
        #region
        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());
        #endregion


        // 3. Correct the compile-time error
        #region
        int pages1 = 464;
        Console.WriteLine(pages1);
        #endregion


        // 4. Divide by zero
        #region
        try
        {
            int x = 10;
            int y = 0;

            int result = x / y;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }
        #endregion


        // 5. int - double - casting
        #region
        int pages2 = 300;
        double pagesDouble = pages2;

        Console.WriteLine(pagesDouble);
        #endregion


        // 6. double - int usig casting
        #region
        double price = 49.99;
        int priceInt = (int)price;

        Console.WriteLine(priceInt);
        #endregion


        // 7. Convert string - int
        #region
        string pagesText = "464";
        int pages3 = Convert.ToInt32(pagesText);

        Console.WriteLine(pages3);
        #endregion


        // 8. Parse - TryParse
        #region 
        string yearText = "2023";
            int year = int.Parse(yearText);

            Console.WriteLine(year);

            string badText = "abc";

            if (int.TryParse(badText, out int number))
            {
                Console.WriteLine(number);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }
        #endregion


        // 9. int - string used ToString()
        #region
        int pages4 = 464;
        string pagesString = pages4.ToString();

        Console.WriteLine(pagesString);
        Console.WriteLine(pagesString.GetType());
        #endregion


        // 10. Boxing -- Unboxing
        #region
        int copies = 100;

        object boxedCopies = copies;       // Boxing
        int unboxedCopies = (int)boxedCopies; // Unboxing

        Console.WriteLine(copies);
        Console.WriteLine(unboxedCopies);
        #endregion
    }
}