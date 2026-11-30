using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.;Database=ReadMoreBooksDB;Trusted_Connection=True;TrustServerCertificate=True");
    }

    public DbSet<Book> Books { get; set; }
     
    public DbSet<Author> Authors { get; set; }

    public DbSet<Category> Categories { get; set; }
}