using DatabaserLabb1.Data;
using DatabaserLabb1.Models;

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
            static Book? VäljBok(BookstoreContext context)
            {
                var böcker = context.Books.OrderBy(bok => bok.Titel).ToList();

                Console.WriteLine("\nVälj en bok ur sortimentet");

                for (int i = 0; i < böcker.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {böcker[i].Titel}");
                }

                Console.Write("Bokens nummer: ");
                bool ärHeltal = int.TryParse(Console.ReadLine(), out int nummer);

                if (ärHeltal && nummer >= 1 && nummer <= böcker.Count)
                {
                    return böcker[nummer - 1];
                }

                Console.WriteLine("Boken exsisterar inte.");
                return null;
            }
            var valdBok = VäljBok(context);

            if (valdBok is null)
            {
                return;
            }
            Console.WriteLine($"\nVilken butik ska få {valdBok.Titel}?"); 

            foreach (var butik in butiker)
            {
                Console.WriteLine($"{butik.Id}. {butik.ShopName}");
            }

            Console.Write("Ange butikens ID: ");

            if (!int.TryParse(Console.ReadLine(), out int butikId))
            {
                Console.WriteLine("Ange ett heltal.");
                return;
            }

            var valdButik = butiker.FirstOrDefault(butik => butik.Id == butikId);

            if (valdButik is null)
            {
                Console.WriteLine("Butiken finns inte.");
                return;
            }
            Console.WriteLine($"Du valde {valdBok.Titel} till {valdButik.ShopName}.");
        }
    }
}
