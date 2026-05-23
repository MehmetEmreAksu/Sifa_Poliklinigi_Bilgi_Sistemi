using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin,Sekreter,Doktor,Veznedar")]
public class HastalarController : Controller
{
    private readonly PoliklinikDbContext _db;
    public HastalarController(PoliklinikDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? q)
    {
        var sorgu = _db.Hastalar.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            sorgu = sorgu.Where(h => h.Ad.Contains(q) || h.Soyad.Contains(q) || h.TcKimlikNo.Contains(q));
        }
        ViewBag.Q = q;
        var hastalar = await sorgu.OrderBy(h => h.Soyad).ToListAsync();
        return View(hastalar);
    }

    [Authorize(Roles = "Admin,Sekreter")]
    public IActionResult Create(string? tc) => View(new Hasta { TcKimlikNo = tc ?? "" });

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Create(Hasta hasta)
    {
        if (await _db.Hastalar.AnyAsync(h => h.TcKimlikNo == hasta.TcKimlikNo))
            ModelState.AddModelError(nameof(Hasta.TcKimlikNo), "Bu TC kimlik numarasıyla kayıtlı hasta zaten var.");

        if (!ModelState.IsValid) return View(hasta);

        _db.Hastalar.Add(hasta);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = $"{hasta.TamAd} kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Edit(int id)
    {
        var h = await _db.Hastalar.FindAsync(id);
        if (h is null) return NotFound();
        return View(h);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Sekreter")]
    public async Task<IActionResult> Edit(int id, Hasta hasta)
    {
        if (id != hasta.Id) return BadRequest();
        if (!ModelState.IsValid) return View(hasta);
        _db.Update(hasta);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Hasta bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Detay(int id)
    {
        var hasta = await _db.Hastalar
            .Include(h => h.Randevular).ThenInclude(r => r.Doktor).ThenInclude(d => d!.Klinik)
            .Include(h => h.Muayeneler).ThenInclude(m => m.Receteler).ThenInclude(r => r.Ilaclar)
            .Include(h => h.Muayeneler).ThenInclude(m => m.Raporlar)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hasta is null) return NotFound();
        return View(hasta);
    }
}
