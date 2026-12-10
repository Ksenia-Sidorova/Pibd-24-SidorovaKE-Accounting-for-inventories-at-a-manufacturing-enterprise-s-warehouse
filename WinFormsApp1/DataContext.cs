using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Entities;

namespace WinFormsApp1
{
    public class DataContext : DbContext
    {
        public DbSet<Material> Materials { get; set; } = null!; //описываю таблицы
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<NormaRashodov> NormyRashodov { get; set; } = null!;
        public DbSet<SkladOperation> SkladOperations { get; set; } = null!;
        public DbSet<ZaavkaNaZakupky> ZaavkiNaZakupky { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=WarehouseAccountingDb;Username=postgres;Password=kseusha123");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NormaRashodov>()
                .HasKey(nr => new { nr.ProductId, nr.MaterialId });

            modelBuilder.Entity<NormaRashodov>()
                .HasOne(nr => nr.Product)//настройка связей
                .WithMany(p => p.NormyRashodov)
                .HasForeignKey(nr => nr.ProductId);

            modelBuilder.Entity<NormaRashodov>()
                .HasOne(nr => nr.Material)
                .WithMany(m => m.NormyRashodov)
                .HasForeignKey(nr => nr.MaterialId);

            modelBuilder.Entity<SkladOperation>()
                .HasOne(so => so.Material)
                .WithMany()
                .HasForeignKey(so => so.MaterialId);

            modelBuilder.Entity<ZaavkaNaZakupky>()
                .HasOne(z => z.Material)
                .WithMany()
                .HasForeignKey(z => z.MaterialId);
        }
    }
}
