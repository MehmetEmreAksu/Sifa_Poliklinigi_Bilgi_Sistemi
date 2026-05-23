using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Data;

public class PoliklinikDbContext : DbContext
{
    public PoliklinikDbContext(DbContextOptions<PoliklinikDbContext> options) : base(options) { }

    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<Doktor> Doktorlar => Set<Doktor>();
    public DbSet<Hasta> Hastalar => Set<Hasta>();
    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<Muayene> Muayeneler => Set<Muayene>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Recete> Receteler => Set<Recete>();
    public DbSet<ReceteIlaci> ReceteIlaclari => Set<ReceteIlaci>();
    public DbSet<Rapor> Raporlar => Set<Rapor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PostgreSQL: tüm DateTime sütunlarını timestamp (without timezone) olarak işaretle
        // Aksi halde Npgsql sadece UTC Kind kabul ediyor, yerel saatlerle çakışıyor.
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var prop in entity.GetProperties())
            {
                if (prop.ClrType == typeof(DateTime) || prop.ClrType == typeof(DateTime?))
                {
                    prop.SetColumnType("timestamp without time zone");
                }
            }
        }

        modelBuilder.Entity<Hasta>()
            .HasIndex(h => h.TcKimlikNo)
            .IsUnique();

        modelBuilder.Entity<Randevu>()
            .HasIndex(r => new { r.DoktorId, r.BaslangicZamani })
            .IsUnique();

        modelBuilder.Entity<Muayene>()
            .HasOne(m => m.Randevu)
            .WithOne(r => r.Muayene!)
            .HasForeignKey<Muayene>(m => m.RandevuId);

        modelBuilder.Entity<Odeme>()
            .HasOne(o => o.Muayene)
            .WithOne(m => m.Odeme!)
            .HasForeignKey<Odeme>(o => o.MuayeneId);

        modelBuilder.Entity<Odeme>().Property(o => o.BrutTutar).HasPrecision(10, 2);
        modelBuilder.Entity<Odeme>().Property(o => o.IndirimTutari).HasPrecision(10, 2);
        modelBuilder.Entity<Odeme>().Property(o => o.OdenenTutar).HasPrecision(10, 2);
        modelBuilder.Entity<Muayene>().Property(m => m.Ucret).HasPrecision(10, 2);

        modelBuilder.Entity<Kullanici>().HasIndex(k => k.KullaniciAdi).IsUnique();

        modelBuilder.Entity<Klinik>().HasData(
            new Klinik { Id = 1, Ad = "Göz" },
            new Klinik { Id = 2, Ad = "Üroloji" },
            new Klinik { Id = 3, Ad = "Ortopedi" },
            new Klinik { Id = 4, Ad = "Psikiyatri" }
        );
    }
}
