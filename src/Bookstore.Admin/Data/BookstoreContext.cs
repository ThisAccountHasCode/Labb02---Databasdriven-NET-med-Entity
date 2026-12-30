using Bookstore.Admin.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Admin.Data;

public sealed class BookstoreContext(DbContextOptions<BookstoreContext> options) : DbContext(options)
{
    public DbSet<Store> Stores => Set<Store>();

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
    }
}
