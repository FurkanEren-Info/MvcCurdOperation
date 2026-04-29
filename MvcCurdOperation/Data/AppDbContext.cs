using Microsoft.EntityFrameworkCore;
using MvcCurdOperation.Models;

namespace MvcCurdOperation.Data
{
    public class AppDbContext : DbContext       
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=MvcCurdOperation;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Satis> Satislar { get; set; }
    }
}
