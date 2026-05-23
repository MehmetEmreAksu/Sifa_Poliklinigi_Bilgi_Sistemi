using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin,Veznedar")]
public class OdemelerController : Controller
{
    private readonly PoliklinikDbContext _db;
    private readonly IOdemeServisi _odeme;
    private readonly ISigortaService _sigorta;

    public OdemelerController(PoliklinikDbContext db, IOdemeServisi odeme, ISigortaService sigorta)
    {
        _db = db;
        _odeme = odeme;
        _sigorta = sigorta;
    }

    public async Task<IActionResult> Index()
    {
        var bekleyen = await _db.Muayeneler
            .Include(m => m.Hasta)
            .Include(m => m.Randevu).ThenInclude(r => r!.Doktor).ThenInclude(d => d!.Klinik)
            .Where(m => m.Odeme == null
                && m.Randevu != null
                && m.Randevu.Durum == RandevuDurumu.Tamamlandi)
            .OrderByDescending(m => m.Tarih)
            .ToListAsync();
        return View(bekleyen);
    }

    public async Task<IActionResult> Ode(int muayeneId)
    {
        var muayene = await _db.Muayeneler
            .Include(m => m.Hasta)
            .Include(m => m.Randevu).ThenInclude(r => r!.Doktor).ThenInclude(d => d!.Klinik)
            .Include(m => m.Odeme)
            .FirstOrDefaultAsync(m => m.Id == muayeneId);

        if (muayene is null) return NotFound();
        if (muayene.Odeme is not null) return RedirectToAction(nameof(Makbuz), new { id = muayene.Odeme.Id });

        var durum = await _sigorta.SorgulaAsync(muayene.Hasta?.TcKimlikNo ?? "");
        ViewBag.SigortaDurumu = durum;
        ViewBag.HesaplananIndirim = Math.Round(muayene.Ucret * durum.IndirimYuzdesi, 2);
        ViewBag.NetTutar = muayene.Ucret - (decimal)ViewBag.HesaplananIndirim;
        return View(muayene);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ode(int muayeneId, OdemeTuru odemeTuru)
    {
        try
        {
            var odeme = await _odeme.OdemeAlAsync(muayeneId, odemeTuru);
            TempData["Mesaj"] = "Ödeme alındı.";
            return RedirectToAction(nameof(Makbuz), new { id = odeme.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["Hata"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Makbuz(int id)
    {
        var o = await _db.Odemeler
            .Include(o => o.Muayene).ThenInclude(m => m!.Hasta)
            .Include(o => o.Muayene).ThenInclude(m => m!.Randevu).ThenInclude(r => r!.Doktor).ThenInclude(d => d!.Klinik)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (o is null) return NotFound();
        return View(o);
    }
}
