using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Tests;

public class RandevuServiceTests
{
    private static (RandevuService svc, PoliklinikDbContext db) CreateService()
    {
        var opts = new DbContextOptionsBuilder<PoliklinikDbContext>()
            .UseInMemoryDatabase("test_" + Guid.NewGuid())
            .Options;
        var db = new PoliklinikDbContext(opts);
        var ayar = Options.Create(new PoliklinikAyarlari());
        return (new RandevuService(db, ayar), db);
    }

    [Fact]
    public void GunlukSlotlariUret_OgleAralariniHaricTutar()
    {
        var (svc, _) = CreateService();
        var gun = new DateTime(2026, 5, 25);

        var slotlar = svc.GunlukSlotlariUret(gun).ToList();

        Assert.Equal(14, slotlar.Count);
        Assert.Contains(gun.AddHours(9), slotlar);
        Assert.Contains(gun.AddHours(11).AddMinutes(30), slotlar);
        Assert.DoesNotContain(gun.AddHours(12), slotlar);
        Assert.DoesNotContain(gun.AddHours(12).AddMinutes(30), slotlar);
        Assert.Contains(gun.AddHours(13), slotlar);
        Assert.Contains(gun.AddHours(16).AddMinutes(30), slotlar);
        Assert.DoesNotContain(gun.AddHours(17), slotlar);
    }

    [Fact]
    public async Task RandevuOlustur_AyniSlotaIkiKezKabulEtmez()
    {
        var (svc, db) = CreateService();
        db.Klinikler.Add(new Klinik { Id = 1, Ad = "Göz" });
        db.Doktorlar.Add(new Doktor { Id = 10, Ad = "Ali", Soyad = "Veli", KlinikId = 1 });
        db.Hastalar.Add(new Hasta { Id = 100, TcKimlikNo = "12345678901", Ad = "Ayşe", Soyad = "Yılmaz" });
        db.Hastalar.Add(new Hasta { Id = 101, TcKimlikNo = "12345678902", Ad = "Mehmet", Soyad = "Can" });
        await db.SaveChangesAsync();

        var slot = new DateTime(2026, 5, 25, 10, 0, 0);
        await svc.RandevuOlusturAsync(100, 10, slot);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => svc.RandevuOlusturAsync(101, 10, slot));
        Assert.Contains("randevu", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
