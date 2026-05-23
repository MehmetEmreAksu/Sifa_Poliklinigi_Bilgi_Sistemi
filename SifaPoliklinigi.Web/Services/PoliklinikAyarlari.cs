namespace SifaPoliklinigi.Web.Services;

public class PoliklinikAyarlari
{
    public TimeSpan MesaiBaslangic { get; set; } = new(9, 0, 0);
    public TimeSpan MesaiBitis { get; set; } = new(17, 0, 0);
    public TimeSpan OgleAraBaslangic { get; set; } = new(12, 0, 0);
    public TimeSpan OgleAraBitis { get; set; } = new(13, 0, 0);
    public int MuayeneSureDakika { get; set; } = 30;
    public decimal VarsayilanMuayeneUcreti { get; set; } = 500m;
}
