using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Doktor
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Soyad { get; set; } = string.Empty;

    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    public string TamAd => $"Dr. {Ad} {Soyad}";
}
