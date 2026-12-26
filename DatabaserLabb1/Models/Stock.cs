
namespace DatabaserLabb1.Models
{
    internal class Stock
    {
        public int? ShopId { get; set; }

        public string? BookId { get; set; }

        public int Amount { get; set; }
        public Shop? Shop { get; set; }
        public Book? Book { get; set; }
    }
}
