using LIINQ.Models;

namespace LIINQ
{
    public class Class1
    {












     var result = products
    .Where(p => p.Category == "Cheese" && p.UnitsInStock > 0)
    .OrderByDescending(p => p.UnitPrice)
    .Skip(2)
    .Take(2)
    .Select(p => new
    {
        p.Id,
        p.Name,
        p.UnitPrice
    });

    foreach (var item in result)
    {
        Console.WriteLine($"{item.Id} - {item.Name} - {item.UnitPrice}");
    }



















}
}
