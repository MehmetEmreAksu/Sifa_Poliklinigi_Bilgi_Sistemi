using Microsoft.EntityFrameworkCore;
using SifaPoliklinigi.Web.Models;
using SifaPoliklinigi.Web.Services;

namespace SifaPoliklinigi.Web.Data;

public static class MockSeeder
{
    public static string TrNormalize(string s) => s.ToLowerInvariant()
        .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u")
        .Replace("ş", "s").Replace("ö", "o").Replace("ç", "c")
        .Replace(" ", "");

    public static async Task SeedAsync(PoliklinikDbContext db)
    {
        if (!db.Kullanicilar.Any())
        {
            db.Kullanicilar.AddRange(
                new Kullanici { KullaniciAdi = "admin",    AdSoyad = "Sistem Yöneticisi", Rol = Rol.Admin,    SifreHash = SifreHasher.Hash("admin123") },
                new Kullanici { KullaniciAdi = "sekreter", AdSoyad = "Ayşe Kayıt",        Rol = Rol.Sekreter, SifreHash = SifreHasher.Hash("sekreter123") },
                new Kullanici { KullaniciAdi = "vezne",    AdSoyad = "Veli Veznedar",     Rol = Rol.Veznedar, SifreHash = SifreHasher.Hash("vezne123") }
            );
            await db.SaveChangesAsync();
        }

        if (!db.Doktorlar.Any())
        {
            var klinikler = await db.Klinikler.OrderBy(k => k.Id).ToListAsync();
            var doktorAdlari = new (string Ad, string Soyad)[]
            {
                ("Mehmet", "Yılmaz"), ("Ayşe", "Demir"),
                ("Ali", "Kaya"),      ("Fatma", "Şahin"),
                ("Hasan", "Çelik"),   ("Zeynep", "Aydın"),
                ("Mustafa", "Arslan"),("Elif", "Doğan")
            };
            int i = 0;
            foreach (var klinik in klinikler)
            {
                db.Doktorlar.Add(new Doktor { Ad = doktorAdlari[i].Ad, Soyad = doktorAdlari[i].Soyad, KlinikId = klinik.Id });
                i++;
                db.Doktorlar.Add(new Doktor { Ad = doktorAdlari[i].Ad, Soyad = doktorAdlari[i].Soyad, KlinikId = klinik.Id });
                i++;
            }
            await db.SaveChangesAsync();
        }

        if (!db.Kullanicilar.Any(k => k.Rol == Rol.Doktor))
        {
            var doktorlar = await db.Doktorlar.OrderBy(d => d.Id).ToListAsync();
            foreach (var d in doktorlar)
            {
                var kAdi = TrNormalize($"{d.Ad}.{d.Soyad}");
                db.Kullanicilar.Add(new Kullanici
                {
                    KullaniciAdi = kAdi,
                    AdSoyad = $"Dr. {d.Ad} {d.Soyad}",
                    Rol = Rol.Doktor,
                    SifreHash = SifreHasher.Hash("123456"),
                    DoktorId = d.Id
                });
            }
            await db.SaveChangesAsync();
        }

        if (!db.Hastalar.Any())
        {
            var hastalar = new[]
            {
                new Hasta { TcKimlikNo = "11111111110", Ad = "Mehmet",  Soyad = "Koç",     DogumTarihi = new DateTime(1985, 3, 12), Telefon = "0532 111 11 10" },
                new Hasta { TcKimlikNo = "22222222222", Ad = "Ayşe",    Soyad = "Yıldız",  DogumTarihi = new DateTime(1992, 7, 25), Telefon = "0532 222 22 22" },
                new Hasta { TcKimlikNo = "33333333334", Ad = "Hüseyin", Soyad = "Aksoy",   DogumTarihi = new DateTime(1978, 11, 5), Telefon = "0532 333 33 34" },
                new Hasta { TcKimlikNo = "44444444446", Ad = "Emine",   Soyad = "Polat",   DogumTarihi = new DateTime(2001, 1, 30), Telefon = "0532 444 44 46" },
                new Hasta { TcKimlikNo = "55555555558", Ad = "Osman",   Soyad = "Erdoğan", DogumTarihi = new DateTime(1965, 9, 17), Telefon = "0532 555 55 58" },
                new Hasta { TcKimlikNo = "66666666660", Ad = "Hatice",  Soyad = "Aslan",   DogumTarihi = new DateTime(1989, 4, 8),  Telefon = "0532 666 66 60" },
                new Hasta { TcKimlikNo = "77777777772", Ad = "İbrahim", Soyad = "Karaca",  DogumTarihi = new DateTime(1995, 12, 22),Telefon = "0532 777 77 72" },
                new Hasta { TcKimlikNo = "88888888884", Ad = "Selin",   Soyad = "Acar",    DogumTarihi = new DateTime(1988, 6, 14), Telefon = "0532 888 88 84" },
                new Hasta { TcKimlikNo = "99999999996", Ad = "Burak",   Soyad = "Korkmaz", DogumTarihi = new DateTime(1972, 8, 3),  Telefon = "0532 999 99 96" },
                new Hasta { TcKimlikNo = "10101010108", Ad = "Deniz",   Soyad = "Şen",     DogumTarihi = new DateTime(1998, 2, 19), Telefon = "0532 101 01 08" }
            };
            db.Hastalar.AddRange(hastalar);
            await db.SaveChangesAsync();
        }

        if (!db.Randevular.Any())
        {
            var rng = new Random(42);
            var doktorlar = await db.Doktorlar.ToListAsync();
            var hastalar = await db.Hastalar.ToListAsync();

            var bugun = DateTime.Today;
            var slotlar = new[] { 9, 10, 11, 13, 14, 15 }.SelectMany(saat => new[] { 0, 30 }).Select((dk, i) => (i, dk)).ToArray();

            int eklenenSayisi = 0;
            for (int gunOffset = 0; gunOffset < 5 && eklenenSayisi < 20; gunOffset++)
            {
                var gun = bugun.AddDays(gunOffset);
                foreach (var doktor in doktorlar)
                {
                    if (rng.Next(2) == 0) continue;
                    var saat = new[] { 9, 10, 11, 13, 14, 15 }[rng.Next(6)];
                    var dakika = rng.Next(2) == 0 ? 0 : 30;
                    var slot = gun.AddHours(saat).AddMinutes(dakika);
                    if (await db.Randevular.AnyAsync(r => r.DoktorId == doktor.Id && r.BaslangicZamani == slot))
                        continue;
                    var hasta = hastalar[rng.Next(hastalar.Count)];
                    db.Randevular.Add(new Randevu
                    {
                        DoktorId = doktor.Id,
                        HastaId = hasta.Id,
                        BaslangicZamani = slot,
                        SureDakika = 30,
                        Durum = RandevuDurumu.Planlandi
                    });
                    eklenenSayisi++;
                    if (eklenenSayisi >= 20) break;
                }
            }
            await db.SaveChangesAsync();
        }
    }
}
