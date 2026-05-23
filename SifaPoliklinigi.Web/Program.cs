using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PoliklinikDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("PoliklinikDb")));

builder.Services.Configure<PoliklinikAyarlari>(
    builder.Configuration.GetSection("PoliklinikAyarlari"));

builder.Services.AddScoped<IRandevuService, RandevuService>();
builder.Services.AddScoped<ISigortaService, MockSigortaService>();
builder.Services.AddScoped<IOdemeServisi, OdemeServisi>();
builder.Services.AddScoped<IOdemeStrategy, NakitOdemeStrategy>();
builder.Services.AddScoped<IOdemeStrategy, KrediKartiOdemeStrategy>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.LoginPath = "/Auth/Giris";
        opt.AccessDeniedPath = "/Auth/Yetkisiz";
        opt.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PoliklinikDbContext>();
    db.Database.Migrate();
    await MockSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }
