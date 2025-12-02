using Microsoft.EntityFrameworkCore;
using ArabaGalerisi.Models; // Araba modelini tanıması için

namespace ArabaGalerisi.Data
{
    // DbContext sınıfından miras alıyoruz
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Bu satır, "Arabalar" adında bir SQL tablosu oluşturur
        public DbSet<Araba> Arabalar { get; set; }
    }
}