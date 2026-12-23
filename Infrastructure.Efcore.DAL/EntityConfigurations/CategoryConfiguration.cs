using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Efcore.DAL.EntityConfigurations;

internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(category => category.Name)
               .IsUnique();

        // la relation many-to-many Category <-> Books est déjà configurée dans BookConfiguration
    }
}
