
namespace DatabaserLabb1.Models
{
    internal class Return
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public DateTime ReturnDate { get; set; }


    }
}
