using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Muayene
{
    public int Id { get; set; }

    public int RandevuId { get; set; }
    public Randevu? Randevu { get; set; }

    public int HastaId { get; set; }
    public Hasta? Hasta { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    [StringLength(2000)]
    public string? Tani { get; set; }

    [StringLength(2000)]
    public string? Tedavi { get; set; }

    [StringLength(2000)]
    public string? DoktorNotu { get; set; }

    public decimal Ucret { get; set; }

    public ICollection<Recete> Receteler { get; set; } = new List<Recete>();
    public ICollection<Rapor> Raporlar { get; set; } = new List<Rapor>();

    public Odeme? Odeme { get; set; }
}
