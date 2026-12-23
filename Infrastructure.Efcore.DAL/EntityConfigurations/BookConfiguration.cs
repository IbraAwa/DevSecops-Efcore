using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Efcore.DAL.EntityConfigurations;

internal class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("FA-Books", table =>

            table.HasCheckConstraint("CK_Books_Price", "Price >= 0")
        );

        builder.HasKey(book => book.Id);

        builder.Property(book => book.Title)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(book => book.Price)
               .HasPrecision(15, 3);

        builder.HasIndex(book => new { book.AuthorId, book.Title })
               .IsUnique();

        builder.HasOne(book => book.Author)
               .WithMany(author => author.Books)
               .HasForeignKey(book => book.AuthorId)
               .OnDelete(DeleteBehavior.Restrict);

        // many-to-many "unidirectionnel" : Category n'a plus de collection Books,
        // donc WithMany() SANS lambda. Sans cette ligne, EF voit juste
        // Book.Categories et en déduit un one-to-many (BookId dans Categories)
        builder.HasMany(book => book.Categories)
               .WithMany();
               //.UsingEntity(builder => builder.ToTable("bookAvecCategory"));
    }
}
