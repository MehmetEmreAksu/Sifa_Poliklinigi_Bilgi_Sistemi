using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Hasta
{
    public int Id { get; set; }

    [Required, StringLength(11, MinimumLength = 11)]
    public string TcKimlikNo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Soyad { get; set; } = string.Empty;

    public DateTime DogumTarihi { get; set; }

    [Phone]
    public string? Telefon { get; set; }

    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    public ICollection<Muayene> Muayeneler { get; set; } = new List<Muayene>();

    public string TamAd => $"{Ad} {Soyad}";
}
