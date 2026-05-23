using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin")]
public class DoktorlarController : Controller
{
    private readonly PoliklinikDbContext _db;
    public DoktorlarController(PoliklinikDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var doktorlar = await _db.Doktorlar
            .Include(d => d.Klinik)
            .OrderBy(d => d.Klinik!.Ad).ThenBy(d => d.Soyad)
            .ToListAsync();
        return View(doktorlar);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Klinikler = new SelectList(await _db.Klinikler.OrderBy(k => k.Ad).ToListAsync(), "Id", "Ad");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doktor doktor)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _db.Klinikler.ToListAsync(), "Id", "Ad", doktor.KlinikId);
            return View(doktor);
        }
        _db.Doktorlar.Add(doktor);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = $"{doktor.TamAd} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var d = await _db.Doktorlar.FindAsync(id);
        if (d is null) return NotFound();
        ViewBag.Klinikler = new SelectList(await _db.Klinikler.ToListAsync(), "Id", "Ad", d.KlinikId);
        return View(d);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doktor doktor)
    {
        if (id != doktor.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _db.Klinikler.ToListAsync(), "Id", "Ad", doktor.KlinikId);
            return View(doktor);
        }
        _db.Update(doktor);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Doktor güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var d = await _db.Doktorlar.Include(x => x.Randevular).FirstOrDefaultAsync(x => x.Id == id);
        if (d is null) return NotFound();
        if (d.Randevular.Any())
        {
            TempData["Hata"] = "Bu doktora bağlı randevu var, silinemez.";
            return RedirectToAction(nameof(Index));
        }
        _db.Doktorlar.Remove(d);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Doktor silindi.";
        return RedirectToAction(nameof(Index));
    }
}
