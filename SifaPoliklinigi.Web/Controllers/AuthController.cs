using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Controllers;

public class AuthController : Controller
{
    private readonly PoliklinikDbContext _db;
    public AuthController(PoliklinikDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(string kullaniciAdi, string sifre, string? returnUrl = null)
    {
        var kullanici = await _db.Kullanicilar
            .FirstOrDefaultAsync(k => k.KullaniciAdi == kullaniciAdi);

        if (kullanici is null || !SifreHasher.Dogrula(sifre, kullanici.SifreHash))
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, kullanici.KullaniciAdi),
            new("AdSoyad", kullanici.AdSoyad),
            new(ClaimTypes.Role, kullanici.Rol.ToString()),
            new("KullaniciId", kullanici.Id.ToString())
        };
        if (kullanici.DoktorId is not null)
            claims.Add(new Claim("DoktorId", kullanici.DoktorId.Value.ToString()));
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Giris));
    }

    public IActionResult Yetkisiz() => View();
}
