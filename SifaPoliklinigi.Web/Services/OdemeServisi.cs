using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Services;

public class OdemeServisi : IOdemeServisi
{
    private readonly PoliklinikDbContext _db;
    private readonly ISigortaService _sigorta;
    private readonly IEnumerable<IOdemeStrategy> _stratejiler;

    public OdemeServisi(PoliklinikDbContext db, ISigortaService sigorta, IEnumerable<IOdemeStrategy> stratejiler)
    {
        _db = db;
        _sigorta = sigorta;
        _stratejiler = stratejiler;
    }

    public async Task<Odeme> OdemeAlAsync(int muayeneId, OdemeTuru turu)
    {
        var muayene = await _db.Muayeneler
            .Include(m => m.Hasta)
            .FirstOrDefaultAsync(m => m.Id == muayeneId)
            ?? throw new InvalidOperationException("Muayene bulunamadı.");

        if (muayene.Odeme is not null)
            throw new InvalidOperationException("Bu muayene için ödeme zaten yapılmış.");

        var strateji = _stratejiler.FirstOrDefault(s => s.Turu == turu)
            ?? throw new InvalidOperationException($"Desteklenmeyen ödeme türü: {turu}");

        var sigortaDurumu = await _sigorta.SorgulaAsync(muayene.Hasta?.TcKimlikNo ?? "");
        var odeme = strateji.Ode(muayene.Ucret, sigortaDurumu.IndirimYuzdesi, muayeneId);

        _db.Odemeler.Add(odeme);
        await _db.SaveChangesAsync();
        return odeme;
    }
}
