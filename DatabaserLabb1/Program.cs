using DatabaserLabb1.Data;

namespace DatabaserLabb1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreContext();
            bool skapad = context.Database.EnsureCreated();
            Console.WriteLine("Databas eller tabeller skapades: " + skapad);


            var butiker = context.Shops.OrderBy(shop => shop.Id).ToList();

            foreach (var butik in butiker)
            {
                Console.WriteLine($"\n{butik.ShopName}");

                var lagersaldo = context.Stocks
                    .Where(stock => stock.ShopId == butik.Id)
                    .OrderBy(stock => stock.Book.Titel)
                    .Select(stock => new { stock.Book.Titel, stock.Amount })
                    .ToList();

                if (lagersaldo.Count == 0)
                {
                    Console.WriteLine("  Inga böcker i lagret.");
                }

                foreach (var rad in lagersaldo)
                {
                    Console.WriteLine($"  {rad.Titel}: {rad.Amount} st");
                }
            }
        }
    }
}
