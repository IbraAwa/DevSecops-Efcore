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
}
