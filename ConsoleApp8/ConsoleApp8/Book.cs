namespace ConsoleApp8
{
    internal class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string isbn)
        {
            Title = title;
            ISBN = isbn;
        }

        public override string ToString()
        {
            return $"{Title} (ISBN: {ISBN})";
        }
    }
}