using System.ComponentModel.DataAnnotations;

namespace SifaPoliklinigi.Web.Models;

public class Klinik
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    public ICollection<Doktor> Doktorlar { get; set; } = new List<Doktor>();
}
