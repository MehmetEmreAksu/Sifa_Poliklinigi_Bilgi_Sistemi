using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public enum Rol
{
    Admin,
    Sekreter,
    Doktor,
    Veznedar
}

public class Kullanici
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string SifreHash { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    public Rol Rol { get; set; }

    public int? DoktorId { get; set; }
    public Doktor? Doktor { get; set; }
}
