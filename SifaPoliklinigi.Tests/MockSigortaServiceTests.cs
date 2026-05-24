using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Tests;

public class MockSigortaServiceTests
{
    [Fact]
    public async Task SorgulaAsync_EksikVeyaHataliTcIcin_SigortasizDoner()
    {
        // Arrange
        var service = new MockSigortaService();
        var hataliTc = "12345"; // 11 karakterden kısa

        // Act
        var sonuc = await service.SorgulaAsync(hataliTc);

        // Assert
        Assert.False(sonuc.Sigortali);
        Assert.Equal(0m, sonuc.IndirimYuzdesi);
    }

    [Fact]
    public async Task SorgulaAsync_CiftRakamlaBitenTcIcin_YuzdeKirkIndirimDoner()
    {
        // Arrange
        var service = new MockSigortaService();
        var ciftTc = "12345678902"; // Sonu çift
        var tekTc = "12345678901"; // Sonu tek

        // Act
        var sonucCift = await service.SorgulaAsync(ciftTc);
        var sonucTek = await service.SorgulaAsync(tekTc);

        // Assert
        Assert.True(sonucCift.Sigortali);
        Assert.Equal(0.40m, sonucCift.IndirimYuzdesi);

        Assert.False(sonucTek.Sigortali);
        Assert.Equal(0m, sonucTek.IndirimYuzdesi);
    }
}
