using Citas.Shared.Entites;
using Microsoft.EntityFrameworkCore;

namespace Orders.Backend.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<TiposDocumentos> TiposDocumentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TiposDocumentos>().HasIndex(c => c.Name).IsUnique();
    }
}