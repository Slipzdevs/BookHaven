using BookHaven.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookHaven.Api.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books", table =>
        {
            table.HasCheckConstraint("CK_Books_Price_NonNegative", "`Price` >= 0");
            table.HasCheckConstraint("CK_Books_QuantityOnHand_NonNegative", "`QuantityOnHand` >= 0");
            table.HasCheckConstraint("CK_Books_ReorderLevel_NonNegative", "`ReorderLevel` >= 0");
        });

        builder.HasKey(book => book.Id);

        builder.Property(book => book.Isbn).IsRequired().HasMaxLength(17);
        builder.Property(book => book.Title).IsRequired().HasMaxLength(200);
        builder.Property(book => book.Author).IsRequired().HasMaxLength(200);
        builder.Property(book => book.Price).HasPrecision(10, 2);

        builder.Property(book => book.Version).IsConcurrencyToken();

        builder.HasIndex(book => book.Isbn).IsUnique();
    }
}
