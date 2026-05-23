using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin")]
public class KliniklerController : Controller
{
    private readonly PoliklinikDbContext _db;
    public KliniklerController(PoliklinikDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var klinikler = await _db.Klinikler
            .Include(k => k.Doktorlar)
            .OrderBy(k => k.Ad)
            .ToListAsync();
        return View(klinikler);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Klinik klinik)
    {
        if (!ModelState.IsValid) return View(klinik);
        _db.Klinikler.Add(klinik);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = $"'{klinik.Ad}' kliniği eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var k = await _db.Klinikler.FindAsync(id);
        if (k is null) return NotFound();
        return View(k);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Klinik klinik)
    {
        if (id != klinik.Id) return BadRequest();
        if (!ModelState.IsValid) return View(klinik);
        _db.Update(klinik);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Klinik güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var k = await _db.Klinikler.Include(x => x.Doktorlar).FirstOrDefaultAsync(x => x.Id == id);
        if (k is null) return NotFound();
        if (k.Doktorlar.Any())
        {
            TempData["Hata"] = "Bu kliniğe bağlı doktor var, önce onları silin/taşıyın.";
            return RedirectToAction(nameof(Index));
        }
        _db.Klinikler.Remove(k);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Klinik silindi.";
        return RedirectToAction(nameof(Index));
    }
}
