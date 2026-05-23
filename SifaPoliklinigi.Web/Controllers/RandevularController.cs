using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin,Sekreter,Doktor")]
public class RandevularController : Controller
{
    private readonly PoliklinikDbContext _db;
    private readonly IRandevuService _randevu;

    public RandevularController(PoliklinikDbContext db, IRandevuService randevu)
    {
        _db = db;
        _randevu = randevu;
    }

    public async Task<IActionResult> Index(DateTime? gun)
    {
        var hedef = gun?.Date ?? DateTime.Today;
        var sonraki = hedef.AddDays(1);
        var sorgu = _db.Randevular
            .Include(r => r.Hasta)
            .Include(r => r.Doktor).ThenInclude(d => d!.Klinik)
            .Where(r => r.BaslangicZamani >= hedef && r.BaslangicZamani < sonraki);

        if (User.IsInRole("Doktor")
            && int.TryParse(User.FindFirst("DoktorId")?.Value, out var doktorId))
        {
            sorgu = sorgu.Where(r => r.DoktorId == doktorId);
        }

        var liste = await sorgu.OrderBy(r => r.BaslangicZamani).ToListAsync();
        ViewBag.Gun = hedef;
        return View(liste);
    }

    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Ara(int? klinikId, DateTime? tarih)
    {
        ViewBag.Klinikler = new SelectList(await _db.Klinikler.OrderBy(k => k.Ad).ToListAsync(), "Id", "Ad", klinikId);
        ViewBag.SeciliKlinikId = klinikId;
        ViewBag.SeciliTarih = (tarih ?? DateTime.Today).ToString("yyyy-MM-dd");

        if (klinikId is not null && tarih is not null)
        {
            var slotlar = await _randevu.KlinikUygunSlotlariBulAsync(klinikId.Value, tarih.Value);
            ViewBag.Slotlar = slotlar;

            if (slotlar.Count == 0)
            {
                var alt = await _randevu.AlternatifTarihOnerAsync(klinikId.Value, tarih.Value.AddDays(1));
                ViewBag.AlternatifTarih = alt;
            }

            var doktorlar = await _db.Doktorlar.Where(d => d.KlinikId == klinikId).ToDictionaryAsync(d => d.Id, d => d.TamAd);
            ViewBag.DoktorAdlari = doktorlar;
        }
        return View();
    }

    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Olustur(int doktorId, DateTime slot)
    {
        var doktor = await _db.Doktorlar.Include(d => d.Klinik).FirstOrDefaultAsync(d => d.Id == doktorId);
        if (doktor is null) return NotFound();
        ViewBag.Doktor = doktor;
        ViewBag.Slot = slot;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Olustur(int doktorId, DateTime slot, string tcKimlikNo, int? hastaId)
    {
        Hasta? hasta = null;
        if (hastaId is not null)
        {
            hasta = await _db.Hastalar.FindAsync(hastaId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(tcKimlikNo))
        {
            hasta = await _db.Hastalar.FirstOrDefaultAsync(h => h.TcKimlikNo == tcKimlikNo);
        }

        if (hasta is null)
        {
            TempData["Hata"] = "Hasta kaydı bulunamadı. Önce hasta kaydını oluşturun.";
            return RedirectToAction("Create", "Hastalar", new { tc = tcKimlikNo });
        }

        try
        {
            var r = await _randevu.RandevuOlusturAsync(hasta.Id, doktorId, slot);
            TempData["Mesaj"] = $"{hasta.TamAd} için {slot:dd.MM.yyyy HH:mm} randevusu oluşturuldu.";
            return RedirectToAction(nameof(Index), new { gun = slot.Date });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Hata"] = ex.Message;
            return RedirectToAction(nameof(Ara));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Iptal(int id)
    {
        var r = await _db.Randevular.FindAsync(id);
        if (r is null) return NotFound();
        r.Durum = RandevuDurumu.IptalEdildi;
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Randevu iptal edildi.";
        return RedirectToAction(nameof(Index), new { gun = r.BaslangicZamani.Date });
    }
}
