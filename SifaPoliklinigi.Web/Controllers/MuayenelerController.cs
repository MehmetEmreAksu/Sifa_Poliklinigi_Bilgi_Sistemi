using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin,Doktor")]
public class MuayenelerController : Controller
{
    private readonly PoliklinikDbContext _db;
    private readonly PoliklinikAyarlari _ayar;

    public MuayenelerController(PoliklinikDbContext db, IOptions<PoliklinikAyarlari> ayar)
    {
        _db = db;
        _ayar = ayar.Value;
    }

    private int? AktifDoktorId() =>
        int.TryParse(User.FindFirst("DoktorId")?.Value, out var id) ? id : null;

    private async Task<Muayene?> YuklemeAsync(int id, bool izleme = true)
    {
        IQueryable<Muayene> q = _db.Muayeneler
            .Include(m => m.Hasta)
            .Include(m => m.Randevu).ThenInclude(r => r!.Doktor).ThenInclude(d => d!.Klinik)
            .Include(m => m.Receteler).ThenInclude(r => r.Ilaclar)
            .Include(m => m.Raporlar);
        if (!izleme) q = q.AsNoTracking();
        return await q.FirstOrDefaultAsync(m => m.Id == id);
    }

    private bool YetkimYok(Muayene m) =>
        User.IsInRole("Doktor") && AktifDoktorId() != m.Randevu?.DoktorId;

    public async Task<IActionResult> Index()
    {
        var sorgu = _db.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor).ThenInclude(d => d!.Klinik)
            .Where(r => r.Durum == RandevuDurumu.Planlandi || r.Durum == RandevuDurumu.TamamlandiBekleniyor);

        if (User.IsInRole("Doktor"))
        {
            var doktorId = AktifDoktorId();
            if (doktorId is null)
            {
                TempData["Hata"] = "Kullanıcınız bir doktora bağlı değil.";
                return View(new List<Randevu>());
            }
            sorgu = sorgu.Where(r => r.DoktorId == doktorId);
        }

        var bekleyen = await sorgu.OrderBy(r => r.BaslangicZamani).Take(50).ToListAsync();
        return View(bekleyen);
    }

    public async Task<IActionResult> Baslat(int randevuId)
    {
        var randevu = await _db.Randevular
            .Include(r => r.Muayene)
            .FirstOrDefaultAsync(r => r.Id == randevuId);

        if (randevu is null) return NotFound();
        if (User.IsInRole("Doktor") && AktifDoktorId() != randevu.DoktorId) return Forbid();

        if (randevu.Muayene is not null)
            return RedirectToAction(nameof(Detay), new { id = randevu.Muayene.Id });

        var muayene = new Muayene
        {
            RandevuId = randevuId,
            HastaId = randevu.HastaId,
            Tarih = DateTime.Now,
            Ucret = _ayar.VarsayilanMuayeneUcreti
        };
        _db.Muayeneler.Add(muayene);
        randevu.Durum = RandevuDurumu.TamamlandiBekleniyor;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Detay), new { id = muayene.Id });
    }

    public async Task<IActionResult> Detay(int id)
    {
        var m = await YuklemeAsync(id);
        if (m is null) return NotFound();
        if (YetkimYok(m)) return Forbid();
        return View(m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(int id, string? Tani, string? Tedavi, string? DoktorNotu, decimal Ucret)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return NotFound();
        if (YetkimYok(m)) return Forbid();

        m.Tani = Tani;
        m.Tedavi = Tedavi;
        m.DoktorNotu = DoktorNotu;
        m.Ucret = Ucret;

        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Muayene bilgileri kaydedildi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return NotFound();
        if (YetkimYok(m)) return Forbid();

        if (string.IsNullOrWhiteSpace(m.Tani))
        {
            TempData["Hata"] = "Muayeneyi tamamlamadan önce en az tanı girmeniz gerekir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (m.Randevu is not null) m.Randevu.Durum = RandevuDurumu.Tamamlandi;
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Muayene tamamlandı. Hasta vezneye yönlendirildi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    // ===== REÇETE =====
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReceteEkle(int muayeneId, string? aciklama,
        string[] ilacAdi, string[] doz, string[] kullanimTalimati)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == muayeneId);
        if (m is null) return NotFound();
        if (YetkimYok(m)) return Forbid();

        var recete = new Recete
        {
            MuayeneId = muayeneId,
            Aciklama = aciklama,
            DuzenlenmeTarihi = DateTime.Now
        };
        for (int i = 0; i < ilacAdi.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(ilacAdi[i])) continue;
            recete.Ilaclar.Add(new ReceteIlaci
            {
                IlacAdi = ilacAdi[i].Trim(),
                Doz = i < doz.Length ? doz[i] : null,
                KullanimTalimati = i < kullanimTalimati.Length ? kullanimTalimati[i] : null
            });
        }
        if (recete.Ilaclar.Count == 0)
        {
            TempData["Hata"] = "Reçeteye en az bir ilaç eklemelisiniz.";
            return RedirectToAction(nameof(Detay), new { id = muayeneId });
        }
        _db.Receteler.Add(recete);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Reçete oluşturuldu.";
        return RedirectToAction(nameof(Detay), new { id = muayeneId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReceteSil(int id, int muayeneId)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == muayeneId);
        if (m is null || YetkimYok(m)) return Forbid();
        var r = await _db.Receteler.Include(x => x.Ilaclar).FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return NotFound();
        _db.Receteler.Remove(r);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Reçete silindi.";
        return RedirectToAction(nameof(Detay), new { id = muayeneId });
    }

    public async Task<IActionResult> ReceteYazdir(int id)
    {
        var r = await _db.Receteler
            .Include(x => x.Ilaclar)
            .Include(x => x.Muayene).ThenInclude(m => m!.Hasta)
            .Include(x => x.Muayene).ThenInclude(m => m!.Randevu).ThenInclude(rd => rd!.Doktor).ThenInclude(d => d!.Klinik)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return NotFound();
        if (User.IsInRole("Doktor") && AktifDoktorId() != r.Muayene?.Randevu?.DoktorId) return Forbid();
        return View(r);
    }

    // ===== RAPOR =====
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RaporEkle(int muayeneId, string baslik, int istirahatGunSayisi, string icerik)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == muayeneId);
        if (m is null) return NotFound();
        if (YetkimYok(m)) return Forbid();

        if (string.IsNullOrWhiteSpace(baslik) || string.IsNullOrWhiteSpace(icerik))
        {
            TempData["Hata"] = "Rapor başlığı ve içeriği zorunludur.";
            return RedirectToAction(nameof(Detay), new { id = muayeneId });
        }

        _db.Raporlar.Add(new Rapor
        {
            MuayeneId = muayeneId,
            Baslik = baslik.Trim(),
            IstirahatGunSayisi = istirahatGunSayisi,
            Icerik = icerik.Trim(),
            DuzenlenmeTarihi = DateTime.Now
        });
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Rapor oluşturuldu.";
        return RedirectToAction(nameof(Detay), new { id = muayeneId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RaporSil(int id, int muayeneId)
    {
        var m = await _db.Muayeneler.Include(x => x.Randevu).FirstOrDefaultAsync(x => x.Id == muayeneId);
        if (m is null || YetkimYok(m)) return Forbid();
        var r = await _db.Raporlar.FindAsync(id);
        if (r is null) return NotFound();
        _db.Raporlar.Remove(r);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Rapor silindi.";
        return RedirectToAction(nameof(Detay), new { id = muayeneId });
    }

    public async Task<IActionResult> RaporYazdir(int id)
    {
        var r = await _db.Raporlar
            .Include(x => x.Muayene).ThenInclude(m => m!.Hasta)
            .Include(x => x.Muayene).ThenInclude(m => m!.Randevu).ThenInclude(rd => rd!.Doktor).ThenInclude(d => d!.Klinik)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return NotFound();
        if (User.IsInRole("Doktor") && AktifDoktorId() != r.Muayene?.Randevu?.DoktorId) return Forbid();
        return View(r);
    }
}
