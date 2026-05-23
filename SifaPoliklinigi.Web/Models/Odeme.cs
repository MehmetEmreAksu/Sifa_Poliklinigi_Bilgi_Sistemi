namespace SifaPoliklinigi.Web.Models;

public enum OdemeTuru
{
    Nakit,
    KrediKarti
}

public class Odeme
{
    public int Id { get; set; }

    public int MuayeneId { get; set; }
    public Muayene? Muayene { get; set; }

    public decimal BrutTutar { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal OdenenTutar { get; set; }

    public OdemeTuru OdemeTuru { get; set; }
    public bool SigortaUygulandi { get; set; }

    public DateTime OdemeTarihi { get; set; } = DateTime.Now;
}
