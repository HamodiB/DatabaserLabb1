
namespace DatabaserLabb1.Models
{
    internal class Order
    {
        public required int Id { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? ShopId { get; set; }
        public Shop? Shop { get; set; }

        public string? ISBN13 { get; set; }

        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public Book? Book { get; set; }

    }
}
