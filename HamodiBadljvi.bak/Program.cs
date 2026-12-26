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
        }
    }
}
