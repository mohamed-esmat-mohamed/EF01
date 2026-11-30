using Microsoft.EntityFrameworkCore;

namespace BOOKSTORE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (AppDbContext context = new AppDbContext())
            {
                context.Database.Migrate();

            }
        }
    }
}
