using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Services;

public interface IOdemeStrategy
{
    OdemeTuru Turu { get; }
    Odeme Ode(decimal brutTutar, decimal indirimYuzdesi, int muayeneId);
}

public abstract class OdemeStrategyBase : IOdemeStrategy
{
    public abstract OdemeTuru Turu { get; }

    public virtual Odeme Ode(decimal brutTutar, decimal indirimYuzdesi, int muayeneId)
    {
        var indirim = Math.Round(brutTutar * indirimYuzdesi, 2);
        var net = brutTutar - indirim;
        return new Odeme
        {
            MuayeneId = muayeneId,
            BrutTutar = brutTutar,
            IndirimTutari = indirim,
            OdenenTutar = net,
            OdemeTuru = Turu,
            SigortaUygulandi = indirimYuzdesi > 0,
            OdemeTarihi = DateTime.Now
        };
    }
}

public class NakitOdemeStrategy : OdemeStrategyBase
{
    public override OdemeTuru Turu => OdemeTuru.Nakit;
}

public class KrediKartiOdemeStrategy : OdemeStrategyBase
{
    public override OdemeTuru Turu => OdemeTuru.KrediKarti;
}

public interface IOdemeServisi
{
    Task<Odeme> OdemeAlAsync(int muayeneId, OdemeTuru turu);
}
