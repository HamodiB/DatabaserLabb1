
namespace DatabaserLabb1.Models
{
    internal class Book
    {
        public required string ISBN13 { get; set; }

        public required string Titel { get; set; }

        public required string Språk { get; set; }

        public required long Pris { get; set; }

        public required string UtGivningsDatum { get; set; }

        public List<Author> Authors { get; set; } = new();

        public static bool IsValidIsbn(string? isbn)
        {
            if (isbn == null || isbn.Length != 13)
            {
                return false;
            }

            foreach (char character in isbn)
            {
                if (character < '0' || character > '9')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
