
namespace DatabaserLabb1.Models
{
    internal class Customer
    {
        public int Id { get; set; }

        public required string FörNamn { get; set; }

        public required string EfterNamn { get; set; }

        public required string Mail { get; set; }

        public required int PhoneNumber { get; set; }
    }
}
