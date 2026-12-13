using AgileHub.Data;
using AgileHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Sprint özeti: ilerleme, duruma ve kişiye göre dağılım, bitmeyen işler.
    // Web'deki /Sprint/Ozet sayfası ve mobilin kullandığı GET /api/sprintler/{id}/ozet bu servisi kullanır.
    // Burndown verisi BurndownServisi'nden ayrıca alınır (SprintOzeti.Burndown'a controller koyar).
    public class SprintOzetiServisi
    {
        private readonly ApplicationDbContext _db;
        private readonly ProjeYetkiServisi _yetki;

        public SprintOzetiServisi(ApplicationDbContext db, ProjeYetkiServisi yetki)
        {
            _db = db;
            _yetki = yetki;
        }

        // Sprint yoksa 404, kullanıcı projenin üyesi değilse 403.
        public async Task<IslemSonucu<SprintOzeti>> GetirAsync(int sprintId, string kullaniciId)
        {
            var sprint = await _db.Sprintler
                .Include(s => s.Proje)
                .Include(s => s.Gorevler).ThenInclude(g => g.AtananKullanici)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sprintId);

            if (sprint is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.UyeMiAsync(sprint.ProjeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            return IslemSonucu<SprintOzeti>.Basarili(Hesapla(sprint, DateTime.Today));
        }

        private static string AdSoyad(ApplicationUser? kullanici)
        {
            return kullanici is null ? "Atanmamış" : $"{kullanici.Ad} {kullanici.Soyad}".Trim();
        }

        // Kurallar:
        // - İlerleme: story point'e göre (biten SP / toplam SP, aşağı yuvarlanır); toplam 0 ise 0.
        // - Kalan gün: bitişe kalan gün; tamamlanmış ve iptal edilmiş sprintte 0.
        // - Durum dağılımı dört durumu da içerir (boş olsa da).
        // - Kişi dağılımı: en çok story point önce; atanmamış görevler tek "Atanmamış" satırında.
        // - Bitmeyen görevler: Bitti olmayanlar, öncelik sırasıyla (yüksek önce).
        private static SprintOzeti Hesapla(Sprint sprint, DateTime bugun)
        {
            var gorevler = sprint.Gorevler.ToList();

            var toplamSp = gorevler.Sum(g => g.StoryPoint ?? 0);
            var bitenler = gorevler.Where(g => g.Durum == GorevDurumu.Bitti).ToList();
            var tamamlananSp = bitenler.Sum(g => g.StoryPoint ?? 0);
            var yuzde = toplamSp > 0 ? tamamlananSp * 100 / toplamSp : 0;

            var toplamGun = Math.Max(0, (sprint.BitisTarihi.Date - sprint.BaslangicTarihi.Date).Days);
            var bitmisMi = sprint.Durum is SprintDurumu.Tamamlandı or SprintDurumu.İptalEdildi;
            var kalanGun = bitmisMi ? 0 : Math.Max(0, (sprint.BitisTarihi.Date - bugun).Days);

            var durumDagilimi = Enum.GetValues<GorevDurumu>()
                .Select(durum =>
                {
                    var grup = gorevler.Where(g => g.Durum == durum).ToList();
                    return new DurumDagilimiSatiri(durum, grup.Count, grup.Sum(g => g.StoryPoint ?? 0));
                })
                .ToList();

            var kisiDagilimi = gorevler
                .GroupBy(g => g.AtananKullaniciId)
                .Select(grup => new KisiDagilimiSatiri(
                    grup.Key,
                    AdSoyad(grup.First().AtananKullanici),
                    grup.Count(),
                    grup.Sum(g => g.StoryPoint ?? 0),
                    grup.Where(g => g.Durum == GorevDurumu.Bitti).Sum(g => g.StoryPoint ?? 0)))
                .OrderByDescending(k => k.StoryPoint)
                .ThenBy(k => k.AdSoyad)
                .ToList();

            var bitmeyenGorevler = gorevler
                .Where(g => g.Durum != GorevDurumu.Bitti)
                .OrderByDescending(g => g.Oncelik)
                .ThenBy(g => g.Id)
                .Select(g => new BitmeyenGorev(
                    g.Id,
                    g.Baslik,
                    g.Durum,
                    g.Oncelik,
                    g.StoryPoint,
                    g.AtananKullanici is null ? null : AdSoyad(g.AtananKullanici)))
                .ToList();

            return new SprintOzeti(
                sprint.Id,
                sprint.ProjeId,
                sprint.Proje?.Ad ?? string.Empty,
                sprint.Ad,
                sprint.Hedef,
                sprint.Durum,
                sprint.BaslangicTarihi,
                sprint.BitisTarihi,
                toplamGun,
                kalanGun,
                gorevler.Count,
                bitenler.Count,
                toplamSp,
                tamamlananSp,
                yuzde,
                durumDagilimi,
                kisiDagilimi,
                bitmeyenGorevler);
        }
    }
}
