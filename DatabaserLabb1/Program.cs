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

            static void VisaLagersaldo(BookstoreContext context)
            {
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
            while (true)
            {
                Console.WriteLine("\n1. Visa lagersaldo");
                Console.WriteLine("2. Lägg till eller ta bort exemplar");
                Console.WriteLine("3. Avsluta");
                Console.Write("Ditt val: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        VisaLagersaldo(context);
                        break;

                    case "2":
                        var valdBok = VäljBok(context);
                        if (valdBok is not null)
                        {
                            ÄndraLager(context, valdBok);
                        }
                        break;

                    case "3":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Välj 1, 2 eller 3.");
                        break;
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

                Console.WriteLine("Ogiltigt val.");
                return null;
            }

            static void ÄndraLager(BookstoreContext context, Book bok)
            {
                Console.WriteLine($"\nVälj butik för {bok.Titel}");

                foreach (var butik in context.Shops.OrderBy(butik => butik.Id))
                {
                    Console.WriteLine($"{butik.Id}. {butik.ShopName}");
                }

                Console.Write("Ange butikens ID: ");
                if (!int.TryParse(Console.ReadLine(), out int butikId))
                {
                    Console.WriteLine("Ange ett heltal.");
                    return;
                }

                var valdButik = context.Shops.Find(butikId);
                if (valdButik is null)
                {
                    Console.WriteLine("Butiken finns inte.");
                    return;
                }
                var lagerpost = context.Stocks.Find(butikId, bok.ISBN13);

                int saldo = lagerpost?.Amount ?? 0;

                Console.WriteLine($"{valdButik.ShopName} har {saldo} exemplar av {bok.Titel}.");
                Console.Write("Ange antal exemplar: ");

                if (!int.TryParse(Console.ReadLine(), out int antal) || antal < 1)
                {
                    Console.WriteLine("Ange minst ett exemplar.");
                    return;
                }

                

                Console.WriteLine("1. Lägg till");
                Console.WriteLine("2. Ta bort");
                Console.Write("Ditt val: ");
                string? val = Console.ReadLine();

                

                if (val == "1")
                {
                    saldo += antal;
                }
                else if (val == "2")
                {
                    if (antal > saldo)
                    {
                        Console.WriteLine($"Det finns bara {saldo} exemplar i butiken.");
                        return;
                    }

                    saldo -= antal;
                }
                else
                {
                    Console.WriteLine("Välj 1 eller 2.");
                    return;
                }

                if (lagerpost is null)
                {
                    context.Stocks.Add(new Stock
                    {
                        ShopId = butikId,
                        BookId = bok.ISBN13,
                        Amount = saldo
                    });
                }
                else if (saldo == 0)
                {
                    context.Stocks.Remove(lagerpost);
                }
                else
                {
                    lagerpost.Amount = saldo;
                }

                context.SaveChanges();
                Console.WriteLine($"{valdButik.ShopName}: {bok.Titel} – {saldo} st kvar.");
            }
        }
    }
}
