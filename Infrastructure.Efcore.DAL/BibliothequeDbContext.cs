using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Efcore.DAL;

public class BibliothequeDbContext : DbContext
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Category> Categories => Set<Category>();

    public BibliothequeDbContext(DbContextOptions<BibliothequeDbContext> options)
        : base(options)
    {
            
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // regarde dans l'assembly courant (dans l'assembly ou il y'a BibliothequeDbContext)
        // et applique ems fichier de configuration (fichier qui implémente IEntityTypeConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BibliothequeDbContext).Assembly);
    }
}
