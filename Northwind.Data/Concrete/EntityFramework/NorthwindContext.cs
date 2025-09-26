using Microsoft.EntityFrameworkCore;
using Northwind.Entities.Concrete;

namespace Northwind.Data.Concrete.EntityFramework;

public class NorthwindContext : DbContext
{

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Northwind;Trusted_Connection=True; Encrypt=False");
        }
    }

    public DbSet<Urunler> Urunler { get; set; }
    public DbSet<Kategoriler> Kategoriler { get; set; }
    public DbSet<Tedarikciler> Tedarikciler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Urunler>().ToTable("Urunler", t => t.HasTrigger("UrunFiyatGuncelleLog"));
        modelBuilder.Entity<Urunler>(e =>
        {
            e.HasOne(x => x.Kategoriler).WithMany(k => k.Urunler).HasForeignKey(x => x.KategoriID);

        });

        modelBuilder.Entity<Urunler>(e =>
        {
            e.HasOne(x => x.Tedarikciler)
                .WithMany(t => t.Urunler)
                .HasForeignKey(x => x.TedarikciID);
        });
    }


}
