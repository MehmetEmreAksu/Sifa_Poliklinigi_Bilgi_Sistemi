using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Recete
{
    public int Id { get; set; }

    public int MuayeneId { get; set; }
    public Muayene? Muayene { get; set; }

    public DateTime DuzenlenmeTarihi { get; set; } = DateTime.Now;

    [StringLength(1000)]
    public string? Aciklama { get; set; }

    public ICollection<ReceteIlaci> Ilaclar { get; set; } = new List<ReceteIlaci>();
}

public class ReceteIlaci
{
    public int Id { get; set; }
    public int ReceteId { get; set; }
    public Recete? Recete { get; set; }

    [Required, StringLength(150)]
    public string IlacAdi { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Doz { get; set; }

    [StringLength(300)]
    public string? KullanimTalimati { get; set; }
}
