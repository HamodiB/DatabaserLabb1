using DatabaserLabb1.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaserLabb1.Data
{
    internal class BookstoreContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Stock> Stocks => Set<Stock>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Return> Returns => Set<Return>();
        public DbSet<Shop> Shops => Set<Shop>();
        public DbSet<ShoppingCart> ShoppingCarts => Set<ShoppingCart>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Bokhandel;Trusted_Connection=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Shop>(entity =>
            {
                entity.ToTable("Butiker");
                entity.Property(shop => shop.Id)
                .HasColumnName("ID")
                .UseIdentityColumn();
            });

            modelBuilder.Entity<Author>(entity =>
            {
                entity.ToTable("Författare");
                entity.Property(Author => Author.Id)
                .HasColumnName("ID");
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("Böcker");
                entity.Property(book => book.ISBN13);
                entity.Property(book => book.ISBN13).HasMaxLength(13);

                entity.HasMany(book => book.Authors)
                .WithMany(author => author.Books)
                .UsingEntity("BookFörfattare");

                entity.HasKey(book => book.ISBN13);
            });

            modelBuilder.Entity<Stock>(entity =>
            {
                entity.ToTable("LagerSaldo");

                entity.HasKey(stock => new { stock.ShopId, stock.BookId });

                entity.Property(stock => stock.ShopId).HasColumnName("ButikID");
                entity.Property(stock => stock.BookId).HasColumnName("ISBN");
                entity.Property(stock => stock.Amount).HasColumnName("Antal");

                entity.HasOne(stock => stock.Shop)
                .WithMany()
                .HasForeignKey(stock => stock.ShopId);

                entity.HasOne(stock => stock.Book)
                .WithMany()
                .HasForeignKey(stock => stock.BookId);
            });
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasOne(order => order.Book)
                .WithMany()
                .HasForeignKey(order => order.ISBN13);
            });
            modelBuilder.Entity<Return>(entity =>
            {
                entity.HasIndex(retur => retur.OrderId)
                .IsUnique();
            });
        }
        public bool AddBook(Book book)
        {
            if (!Book.IsValidIsbn(book.ISBN13))
            {
                return false;
            }

            Books.Add(book);
            SaveChanges();
            return true;
        }
    }
}