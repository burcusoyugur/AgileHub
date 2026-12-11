using AgileHub.Data;
using AgileHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Sprint burndown verisi: her gün kalan story point ve ideal çizgi.
    // Web'deki grafik (_BurndownGrafigi) ve mobilin kullandığı GET /api/sprintler/{id}/burndown bu servisi kullanır.
    public class BurndownServisi
    {
        private readonly ApplicationDbContext _db;
        private readonly ProjeYetkiServisi _yetki;

        public BurndownServisi(ApplicationDbContext db, ProjeYetkiServisi yetki)
        {
            _db = db;
            _yetki = yetki;
        }

        // Sprint yoksa 404, kullanıcı projenin üyesi değilse 403.
        public async Task<IslemSonucu<BurndownVerisi>> GetirAsync(int sprintId, string kullaniciId)
        {
            var sprint = await _db.Sprintler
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

            var gorevler = await _db.Gorevler
                .Where(g => g.SprintId == sprintId)
                .AsNoTracking()
                .ToListAsync();

            return IslemSonucu<BurndownVerisi>.Basarili(Hesapla(sprint, gorevler, DateTime.Today));
        }

        // Kurallar:
        // - Başlangıçtan bitişe her gün bir nokta (iki uç dahil).
        // - Toplam: sprintteki görevlerin story point toplamı (SP'siz görev 0 sayılır).
        // - İdeal: toplamdan 0'a doğrusal iner.
        // - Kalan: toplam − o günün sonuna kadar biten (TamamlanmaTarihi.Date <= gün) görevlerin SP'si.
        // - Bugünden sonraki günlerde ve Planlanıyor durumundaki sprintte Kalan null.
        // Bilinen sınır: sprint tamamlanınca bitmeyen görevler backlog'a döndüğü için tamamlanmış sprintin
        // toplamı yalnızca sprintte kalan (biten) görevleri gösterir.
        private static BurndownVerisi Hesapla(Sprint sprint, List<Gorev> gorevler, DateTime bugun)
        {
            var baslangic = sprint.BaslangicTarihi.Date;
            var bitis = sprint.BitisTarihi.Date;
            var gunSayisi = Math.Max(1, (bitis - baslangic).Days + 1);

            var toplam = gorevler.Sum(g => g.StoryPoint ?? 0);
            var bitenTarihleri = gorevler
                .Where(g => g.Durum == GorevDurumu.Bitti && g.TamamlanmaTarihi is not null)
                .Select(g => (Gun: g.TamamlanmaTarihi!.Value.Date, StoryPoint: g.StoryPoint ?? 0))
                .ToList();

            var noktalar = new List<BurndownNoktasi>(gunSayisi);

            for (var i = 0; i < gunSayisi; i++)
            {
                var gun = baslangic.AddDays(i);
                var ideal = gunSayisi == 1 ? 0 : toplam - (double)toplam * i / (gunSayisi - 1);

                int? kalan = null;
                if (sprint.Durum != SprintDurumu.Planlanıyor && gun <= bugun)
                {
                    kalan = toplam - bitenTarihleri.Where(b => b.Gun <= gun).Sum(b => b.StoryPoint);
                }

                noktalar.Add(new BurndownNoktasi(gun, Math.Round(ideal, 2), kalan));
            }

            return new BurndownVerisi(
                sprint.Id,
                sprint.Ad,
                sprint.Durum,
                sprint.BaslangicTarihi,
                sprint.BitisTarihi,
                toplam,
                noktalar);
        }
    }
}
