namespace SifaPoliklinigi.Web.Models;

public enum RandevuDurumu
{
    Planlandi,
    TamamlandiBekleniyor,
    Tamamlandi,
    IptalEdildi
}

public class Randevu
{
    public int Id { get; set; }

    public int HastaId { get; set; }
    public Hasta? Hasta { get; set; }

    public int DoktorId { get; set; }
    public Doktor? Doktor { get; set; }

    public DateTime BaslangicZamani { get; set; }
    public int SureDakika { get; set; } = 30;

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Planlandi;

    public DateTime BitisZamani => BaslangicZamani.AddMinutes(SureDakika);

    public Muayene? Muayene { get; set; }
}
