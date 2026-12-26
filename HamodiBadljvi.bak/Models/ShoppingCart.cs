
namespace DatabaserLabb1.Models
{
    internal class ShoppingCart
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? CheckedOutAt { get; set; }

        public Customer? Customer { get; set; }
    }
}
