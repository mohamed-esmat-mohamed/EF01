using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int NumberOfPages { get; set; } 

    public int PublishedYear { get; set; }

    public bool IsInStock { get; set; }

    public int AuthorCode { get; set; }
    
    public Author Author { get; set; }

    public int CategoryCode { get; set; }

    public Category Category { get; set; }
}