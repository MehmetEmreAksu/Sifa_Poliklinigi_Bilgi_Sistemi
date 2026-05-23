using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SifaPoliklinigi.Web.Data;
using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Services;

public class RandevuService : IRandevuService
{
    private readonly PoliklinikDbContext _db;
    private readonly PoliklinikAyarlari _ayar;

    public RandevuService(PoliklinikDbContext db, IOptions<PoliklinikAyarlari> ayar)
    {
        _db = db;
        _ayar = ayar.Value;
    }

    public IEnumerable<DateTime> GunlukSlotlariUret(DateTime gun)
    {
        var bas = gun.Date + _ayar.MesaiBaslangic;
        var bit = gun.Date + _ayar.MesaiBitis;
        var araB = gun.Date + _ayar.OgleAraBaslangic;
        var araS = gun.Date + _ayar.OgleAraBitis;
        var sure = TimeSpan.FromMinutes(_ayar.MuayeneSureDakika);

        for (var t = bas; t + sure <= bit; t += sure)
        {
            if (t >= araB && t < araS) continue;
            yield return t;
        }
    }

    public async Task<IReadOnlyList<DateTime>> UygunSlotlariBulAsync(int doktorId, DateTime gun)
    {
        var gunBas = gun.Date;
        var gunBit = gun.Date.AddDays(1);

        var dolu = await _db.Randevular
            .Where(r => r.DoktorId == doktorId
                && r.BaslangicZamani >= gunBas
                && r.BaslangicZamani < gunBit
                && r.Durum != RandevuDurumu.IptalEdildi)
            .Select(r => r.BaslangicZamani)
            .ToListAsync();

        var doluSet = new HashSet<DateTime>(dolu);
        return GunlukSlotlariUret(gun).Where(s => !doluSet.Contains(s)).ToList();
    }

    public async Task<IReadOnlyList<(int DoktorId, DateTime Slot)>> KlinikUygunSlotlariBulAsync(int klinikId, DateTime gun)
    {
        var doktorlar = await _db.Doktorlar
            .Where(d => d.KlinikId == klinikId)
            .Select(d => d.Id)
            .ToListAsync();

        var sonuc = new List<(int, DateTime)>();
        foreach (var dId in doktorlar)
        {
            var slotlar = await UygunSlotlariBulAsync(dId, gun);
            sonuc.AddRange(slotlar.Select(s => (dId, s)));
        }
        return sonuc;
    }

    public async Task<DateTime?> AlternatifTarihOnerAsync(int klinikId, DateTime baslangicGun, int maxGun = 7)
    {
        for (int i = 0; i < maxGun; i++)
        {
            var gun = baslangicGun.Date.AddDays(i);
            var slotlar = await KlinikUygunSlotlariBulAsync(klinikId, gun);
            if (slotlar.Count > 0) return slotlar[0].Slot;
        }
        return null;
    }

    public async Task<Randevu> RandevuOlusturAsync(int hastaId, int doktorId, DateTime slot)
    {
        var hastaVar = await _db.Hastalar.AnyAsync(h => h.Id == hastaId);
        if (!hastaVar) throw new InvalidOperationException("Hasta kaydı bulunamadı.");

        var doktorVar = await _db.Doktorlar.AnyAsync(d => d.Id == doktorId);
        if (!doktorVar) throw new InvalidOperationException("Doktor bulunamadı.");

        if (!GunlukSlotlariUret(slot.Date).Contains(slot))
            throw new InvalidOperationException("Slot mesai saatleri dışında veya öğle arasına denk geliyor.");

        var cakisma = await _db.Randevular.AnyAsync(r =>
            r.DoktorId == doktorId
            && r.BaslangicZamani == slot
            && r.Durum != RandevuDurumu.IptalEdildi);

        if (cakisma) throw new InvalidOperationException("Bu slot için doktorda zaten randevu var.");

        var randevu = new Randevu
        {
            HastaId = hastaId,
            DoktorId = doktorId,
            BaslangicZamani = slot,
            SureDakika = _ayar.MuayeneSureDakika,
            Durum = RandevuDurumu.Planlandi
        };

        _db.Randevular.Add(randevu);
        await _db.SaveChangesAsync();
        return randevu;
    }
}
