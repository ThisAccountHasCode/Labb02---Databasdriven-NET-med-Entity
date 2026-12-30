using Bookstore.Admin.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Admin.Data;

public sealed class BookstoreContext(DbContextOptions<BookstoreContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("Butiker");
            entity.HasKey(store => store.Id);
            entity.Property(store => store.Id).HasColumnName("ID");
            entity.Property(store => store.Name).HasColumnName("Butiksnamn").HasMaxLength(100).IsRequired();
            entity.Property(store => store.Address).HasColumnName("Gatuadress").HasMaxLength(200).IsRequired();
            entity.Property(store => store.PostalCode).HasColumnName("Postnummer").HasMaxLength(20).IsRequired();
            entity.Property(store => store.City).HasColumnName("Ort").HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Böcker");
            entity.HasKey(book => book.Isbn13);
            entity.Property(book => book.Isbn13).HasColumnName("ISBN13").HasColumnType("char(13)").IsUnicode(false).HasMaxLength(13);
            entity.Property(book => book.Title).HasColumnName("Titel").HasMaxLength(200).IsRequired();
            entity.Property(book => book.Language).HasColumnName("Språk").HasMaxLength(50).IsRequired();
            entity.Property(book => book.Price).HasColumnName("Pris").HasPrecision(10, 2);
            entity.Property(book => book.PublicationDate).HasColumnName("Utgivningsdatum").HasColumnType("date");
        });
    }
}
