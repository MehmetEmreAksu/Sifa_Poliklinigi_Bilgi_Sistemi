using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Tests;

public class OdemeServisiTests
{
    private static PoliklinikDbContext CreateDbContext()
    {
        var opts = new DbContextOptionsBuilder<PoliklinikDbContext>()
            .UseInMemoryDatabase("test_odeme_" + Guid.NewGuid())
            .Options;
        return new PoliklinikDbContext(opts);
    }

    [Fact]
    public async Task OdemeAlAsync_MuayeneBulunamazsa_HataFirlatir()
    {
        // Arrange
        var db = CreateDbContext();
        var sigortaMock = new MockSigortaService();
        var stratejiler = new List<IOdemeStrategy> { new NakitOdemeStrategy() };
        var odemeServisi = new OdemeServisi(db, sigortaMock, stratejiler);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => odemeServisi.OdemeAlAsync(999, OdemeTuru.Nakit));
        Assert.Contains("Muayene bulunamadı", ex.Message);
    }

    [Fact]
    public async Task OdemeAlAsync_OdemeZatenYapilmissa_HataFirlatir()
    {
        // Arrange
        var db = CreateDbContext();
        var hasta = new Hasta { Id = 1, TcKimlikNo = "11111111111", Ad = "Test", Soyad = "Test" };
        var muayene = new Muayene { Id = 1, HastaId = 1, Ucret = 500m };
        var odeme = new Odeme { Id = 1, MuayeneId = 1, BrutTutar = 500m };
        muayene.Odeme = odeme; // Ödeme atanmış

        db.Hastalar.Add(hasta);
        db.Muayeneler.Add(muayene);
        db.Odemeler.Add(odeme);
        await db.SaveChangesAsync();

        var sigortaMock = new MockSigortaService();
        var stratejiler = new List<IOdemeStrategy> { new NakitOdemeStrategy() };
        var odemeServisi = new OdemeServisi(db, sigortaMock, stratejiler);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => odemeServisi.OdemeAlAsync(1, OdemeTuru.Nakit));
        Assert.Contains("zaten yapılmış", ex.Message);
    }
}
