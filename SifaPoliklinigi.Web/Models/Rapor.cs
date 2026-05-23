using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Rapor
{
    public int Id { get; set; }

    public int MuayeneId { get; set; }
    public Muayene? Muayene { get; set; }

    public DateTime DuzenlenmeTarihi { get; set; } = DateTime.Now;

    [Required, StringLength(200)]
    public string Baslik { get; set; } = string.Empty;

    public int IstirahatGunSayisi { get; set; }

    [Required, StringLength(2000)]
    public string Icerik { get; set; } = string.Empty;
}
