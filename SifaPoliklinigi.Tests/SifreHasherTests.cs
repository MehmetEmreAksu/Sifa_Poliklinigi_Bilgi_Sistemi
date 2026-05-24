using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Tests;

public class SifreHasherTests
{
    [Fact]
    public void Dogrula_DogruSifreIcinTrue_YanlisIcinFalseDoner()
    {
        // Arrange
        var sifre = "GizliSifre123!";
        var hashliSifre = SifreHasher.Hash(sifre);

        // Act
        var dogruMu = SifreHasher.Dogrula(sifre, hashliSifre);
        var yanlisMi = SifreHasher.Dogrula("YanlisSifre", hashliSifre);

        // Assert
        Assert.True(dogruMu);
        Assert.False(yanlisMi);
    }

    [Fact]
    public void Hash_AyniSifreIcinFarkliHashUretir_CunkuSaltFarklidir()
    {
        // Arrange
        var sifre = "AyniSifre";

        // Act
        var hash1 = SifreHasher.Hash(sifre);
        var hash2 = SifreHasher.Hash(sifre);

        // Assert
        Assert.NotEqual(hash1, hash2);
        Assert.True(SifreHasher.Dogrula(sifre, hash1));
        Assert.True(SifreHasher.Dogrula(sifre, hash2));
    }
}
