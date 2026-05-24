using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Tests;

public class OdemeStrategyTests
{
    [Fact]
    public void Ode_IndirimYuzdesiSifirIse_NetTutarBrutTutaraEsittir()
    {
        // Arrange
        IOdemeStrategy strategy = new NakitOdemeStrategy();
        var brutTutar = 1000m;
        var indirimYuzdesi = 0m;
        var muayeneId = 5;

        // Act
        var odeme = strategy.Ode(brutTutar, indirimYuzdesi, muayeneId);

        // Assert
        Assert.Equal(brutTutar, odeme.BrutTutar);
        Assert.Equal(0m, odeme.IndirimTutari);
        Assert.Equal(brutTutar, odeme.OdenenTutar);
        Assert.False(odeme.SigortaUygulandi);
        Assert.Equal(OdemeTuru.Nakit, odeme.OdemeTuru);
    }

    [Fact]
    public void Ode_IndirimYuzdesiVarsa_NetTutarIndirimliOlarakHesaplanir()
    {
        // Arrange
        IOdemeStrategy strategy = new KrediKartiOdemeStrategy();
        var brutTutar = 2000m;
        var indirimYuzdesi = 0.40m; // %40 indirim
        var muayeneId = 10;

        // Act
        var odeme = strategy.Ode(brutTutar, indirimYuzdesi, muayeneId);

        // Assert
        Assert.Equal(2000m, odeme.BrutTutar);
        Assert.Equal(800m, odeme.IndirimTutari); // 2000 * 0.40 = 800
        Assert.Equal(1200m, odeme.OdenenTutar);  // 2000 - 800 = 1200
        Assert.True(odeme.SigortaUygulandi);
        Assert.Equal(OdemeTuru.KrediKarti, odeme.OdemeTuru);
    }
}
