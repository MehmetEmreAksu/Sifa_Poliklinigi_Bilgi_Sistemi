namespace SifaPoliklinigi.Web.Services;

public record SigortaDurumu(bool Sigortali, decimal IndirimYuzdesi);

public interface ISigortaService
{
    Task<SigortaDurumu> SorgulaAsync(string tcKimlikNo);
}

public class MockSigortaService : ISigortaService
{
    public Task<SigortaDurumu> SorgulaAsync(string tcKimlikNo)
    {
        if (string.IsNullOrWhiteSpace(tcKimlikNo) || tcKimlikNo.Length != 11)
            return Task.FromResult(new SigortaDurumu(false, 0m));

        var sigortali = (tcKimlikNo[^1] - '0') % 2 == 0;
        var indirim = sigortali ? 0.40m : 0m;
        return Task.FromResult(new SigortaDurumu(sigortali, indirim));
    }
}
