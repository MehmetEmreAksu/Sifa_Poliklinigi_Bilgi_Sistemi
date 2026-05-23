using SifaPoliklinigi.Web.Models;

namespace SifaPoliklinigi.Web.Services;

public interface IRandevuService
{
    IEnumerable<DateTime> GunlukSlotlariUret(DateTime gun);
    Task<IReadOnlyList<DateTime>> UygunSlotlariBulAsync(int doktorId, DateTime gun);
    Task<IReadOnlyList<(int DoktorId, DateTime Slot)>> KlinikUygunSlotlariBulAsync(int klinikId, DateTime gun);
    Task<DateTime?> AlternatifTarihOnerAsync(int klinikId, DateTime baslangicGun, int maxGun = 7);
    Task<Randevu> RandevuOlusturAsync(int hastaId, int doktorId, DateTime slot);
}
