using AgileHub.Data;
using AgileHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Kullanıcıya atanmış görevler, bütün projelerde tek liste ("Görevlerim" sayfası ve mobil API).
    // Yalnızca kullanıcının üyesi olduğu projelerdeki görevler gelir; başka yetki kontrolü gerekmez.
    // AnaSayfaServisi'ndeki kısa liste bundan bağımsızdır.
    public class GorevlerimServisi
    {
        private readonly ApplicationDbContext _db;
        private readonly ProjeYetkiServisi _yetki;

        public GorevlerimServisi(ApplicationDbContext db, ProjeYetkiServisi yetki)
        {
            _db = db;
            _yetki = yetki;
        }

        // Kullanıcıya atanmış ve üyesi olduğu projelerdeki görevler (filtresiz).
        private IQueryable<Gorev> BanaAtananGorevler(string kullaniciId)
        {
            return _db.Gorevler.Where(g =>
                g.AtananKullaniciId == kullaniciId &&
                g.Proje!.ProjeUyeleri.Any(u => u.KullaniciId == kullaniciId));
        }

        // Sıra: Yapılıyor → Test → Yapılacak → Bitti, sonra yüksek öncelik önce, sonra en eski önce.
        // Proje, sprint, atanan kişi (DTO'daki ad için) ve etiketler (rozetler için) yüklenir.
        public async Task<List<Gorev>> GetirAsync(string kullaniciId, GorevlerimFiltresi filtre)
        {
            var sorgu = BanaAtananGorevler(kullaniciId);

            if (filtre.ProjeId is int projeId)
            {
                sorgu = sorgu.Where(g => g.ProjeId == projeId);
            }

            if (filtre.Durum is GorevDurumu durum)
            {
                sorgu = sorgu.Where(g => g.Durum == durum);
            }
            else if (filtre.SadeceAcik)
            {
                sorgu = sorgu.Where(g => g.Durum != GorevDurumu.Bitti);
            }

            return await sorgu
                .Include(g => g.Proje)
                .Include(g => g.Sprint)
                .Include(g => g.AtananKullanici)
                .Include(g => g.GorevEtiketler).ThenInclude(ge => ge.Etiket)
                .AsSplitQuery()
                .OrderBy(g => g.Durum == GorevDurumu.Yapiliyor ? 0
                    : g.Durum == GorevDurumu.Test ? 1
                    : g.Durum == GorevDurumu.Yapilacak ? 2
                    : 3)
                .ThenByDescending(g => g.Oncelik)
                .ThenBy(g => g.OlusturmaTarihi)
                .ThenBy(g => g.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        // Durum başına görev sayısı (filtre çipleri için). Görevi olmayan durumlar da 0 ile gelir.
        public async Task<Dictionary<GorevDurumu, int>> SayilariGetirAsync(string kullaniciId, int? projeId = null)
        {
            var sorgu = BanaAtananGorevler(kullaniciId);

            if (projeId is int id)
            {
                sorgu = sorgu.Where(g => g.ProjeId == id);
            }

            var sayilar = await sorgu
                .GroupBy(g => g.Durum)
                .Select(grup => new { Durum = grup.Key, Sayi = grup.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Sayi);

            return Enum.GetValues<GorevDurumu>()
                .ToDictionary(d => d, d => sayilar.GetValueOrDefault(d));
        }

        // Proje filtresinin açılır listesi için üyesi olunan projeler (ada göre).
        public Task<List<Proje>> ProjeleriGetirAsync(string kullaniciId)
        {
            return _yetki.UyesiOldugumProjeler(kullaniciId)
                .OrderBy(p => p.Ad)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
