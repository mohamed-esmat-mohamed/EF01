using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp8
{
    internal class Library
    {

        public string Name { get; set; }
        private List<Book> Books { get; set; }

        public Library(string name)
        {
            Name = name;
            Books = new List<Book>();
        }


        public void AddBook(Book book)
        {
            Books.Add(book);
        }


        public int BookCount
        {
            get { return Books.Count; }
        }


        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= Books.Count)
                    return null;

                return Books[index];
            }
        }

        public Book this[string isbn]
        {
            get
            {
                return Books.FirstOrDefault(b => b.ISBN == isbn);
            }
        }
    }
}