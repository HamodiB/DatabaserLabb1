
namespace DatabaserLabb1.Models
{
    internal class Author
    {
        public int Id { get; set; }

        public required string FörNamn { get; set; }

        public required string EfterNamn { get; set; }

        public required DateOnly FödelseDatum { get; set; }

        public DateOnly? DödsDatum { get; set; }

        public List<Book> Books { get; set; } = new();
    }
}
