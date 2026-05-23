using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Controllers;

[Authorize(Roles = "Admin")]
public class KullanicilarController : Controller
{
    private readonly PoliklinikDbContext _db;
    public KullanicilarController(PoliklinikDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var liste = await _db.Kullanicilar
            .Include(k => k.Doktor).ThenInclude(d => d!.Klinik)
            .OrderBy(k => k.Rol).ThenBy(k => k.KullaniciAdi)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> Create()
    {
        await DoldurDropdownAsync();
        return View(new KullaniciOlusturVM());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KullaniciOlusturVM vm)
    {
        if (await _db.Kullanicilar.AnyAsync(k => k.KullaniciAdi == vm.KullaniciAdi))
            ModelState.AddModelError(nameof(vm.KullaniciAdi), "Bu kullanıcı adı zaten alınmış.");

        if (vm.Rol == Rol.Doktor && vm.DoktorId is null)
            ModelState.AddModelError(nameof(vm.DoktorId), "Doktor rolü için bir doktor seçmelisiniz.");

        if (string.IsNullOrWhiteSpace(vm.Sifre) || vm.Sifre.Length < 6)
            ModelState.AddModelError(nameof(vm.Sifre), "Şifre en az 6 karakter olmalı.");

        if (!ModelState.IsValid)
        {
            await DoldurDropdownAsync();
            return View(vm);
        }

        _db.Kullanicilar.Add(new Kullanici
        {
            KullaniciAdi = vm.KullaniciAdi.Trim(),
            AdSoyad = vm.AdSoyad.Trim(),
            Rol = vm.Rol,
            DoktorId = vm.Rol == Rol.Doktor ? vm.DoktorId : null,
            SifreHash = SifreHasher.Hash(vm.Sifre)
        });
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = $"Kullanıcı '{vm.KullaniciAdi}' eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var k = await _db.Kullanicilar.FindAsync(id);
        if (k is null) return NotFound();
        await DoldurDropdownAsync();
        var vm = new KullaniciDuzenleVM
        {
            Id = k.Id,
            KullaniciAdi = k.KullaniciAdi,
            AdSoyad = k.AdSoyad,
            Rol = k.Rol,
            DoktorId = k.DoktorId
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KullaniciDuzenleVM vm)
    {
        if (id != vm.Id) return BadRequest();
        var k = await _db.Kullanicilar.FindAsync(id);
        if (k is null) return NotFound();

        if (vm.Rol == Rol.Doktor && vm.DoktorId is null)
            ModelState.AddModelError(nameof(vm.DoktorId), "Doktor rolü için doktor seçmelisiniz.");

        if (!string.IsNullOrWhiteSpace(vm.YeniSifre) && vm.YeniSifre.Length < 6)
            ModelState.AddModelError(nameof(vm.YeniSifre), "Şifre en az 6 karakter olmalı.");

        if (!ModelState.IsValid)
        {
            await DoldurDropdownAsync();
            return View(vm);
        }

        k.AdSoyad = vm.AdSoyad.Trim();
        k.Rol = vm.Rol;
        k.DoktorId = vm.Rol == Rol.Doktor ? vm.DoktorId : null;
        if (!string.IsNullOrWhiteSpace(vm.YeniSifre))
            k.SifreHash = SifreHasher.Hash(vm.YeniSifre);

        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Kullanıcı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var k = await _db.Kullanicilar.FindAsync(id);
        if (k is null) return NotFound();
        if (k.KullaniciAdi == User.Identity?.Name)
        {
            TempData["Hata"] = "Kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }
        _db.Kullanicilar.Remove(k);
        await _db.SaveChangesAsync();
        TempData["Mesaj"] = "Kullanıcı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task DoldurDropdownAsync()
    {
        var doktorlar = await _db.Doktorlar.Include(d => d.Klinik)
            .OrderBy(d => d.Klinik!.Ad).ThenBy(d => d.Soyad).ToListAsync();
        ViewBag.Doktorlar = new SelectList(
            doktorlar.Select(d => new { d.Id, AdEtiket = $"{d.TamAd} — {d.Klinik?.Ad}" }),
            "Id", "AdEtiket");
    }
}

public class KullaniciOlusturVM
{
    public string KullaniciAdi { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Sifre { get; set; } = "";
    public Rol Rol { get; set; } = Rol.Sekreter;
    public int? DoktorId { get; set; }
}

public class KullaniciDuzenleVM
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string? YeniSifre { get; set; }
    public Rol Rol { get; set; }
    public int? DoktorId { get; set; }
}
