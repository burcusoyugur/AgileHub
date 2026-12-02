using System.Globalization;
using System.Text.RegularExpressions;
using AgileHub.Data;
using AgileHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Etiketler projeden bağımsızdır (Hata, Özellik, İyileştirme...). Etiketi yönetmek site
    // yöneticisinin işidir (EtiketController'da rol kontrolü); göreve etiket atamak ise
    // projenin her üyesine açıktır. Kurallar burada; veritabanı şeması değişmez.
    public class EtiketServisi
    {
        public const int AdUzunlukSiniri = 50;

        private static readonly Regex RenkKalibi = new("^#[0-9a-fA-F]{6}$");
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        private readonly ApplicationDbContext _db;
        private readonly ProjeYetkiServisi _yetki;

        public EtiketServisi(ApplicationDbContext db, ProjeYetkiServisi yetki)
        {
            _db = db;
            _yetki = yetki;
        }

        // Görev formu ve filtreler için ada göre sıralı etiketler.
        public Task<List<Etiket>> ListeleAsync()
        {
            return _db.Etiketler
                .AsNoTracking()
                .OrderBy(e => e.Ad)
                .ToListAsync();
        }

        // Yönetim sayfası: her etiketin kaç görevde kullanıldığıyla birlikte.
        public Task<List<EtiketOzeti>> YonetimListesiAsync()
        {
            return _db.Etiketler
                .AsNoTracking()
                .OrderBy(e => e.Ad)
                .Select(e => new EtiketOzeti(e.Id, e.Ad, e.Renk, e.GorevEtiketler.Count))
                .ToListAsync();
        }

        public async Task<IslemSonucu<EtiketOzeti>> GetirAsync(int id)
        {
            var etiket = await _db.Etiketler
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EtiketOzeti(e.Id, e.Ad, e.Renk, e.GorevEtiketler.Count))
                .FirstOrDefaultAsync();

            return etiket is null ? IslemSonucu.Bulunamadi() : IslemSonucu<EtiketOzeti>.Basarili(etiket);
        }

        public async Task<IslemSonucu<Etiket>> EkleAsync(string? ad, string? renk)
        {
            var hata = await DogrulaAsync(ad, renk, haricTutulanId: null);
            if (hata is not null)
            {
                return IslemSonucu.Gecersiz(hata);
            }

            var etiket = new Etiket { Ad = ad!.Trim(), Renk = renk!.ToLowerInvariant() };
            _db.Etiketler.Add(etiket);
            await _db.SaveChangesAsync();

            return IslemSonucu<Etiket>.Basarili(etiket);
        }

        public async Task<IslemSonucu> GuncelleAsync(int id, string? ad, string? renk)
        {
            var etiket = await _db.Etiketler.FindAsync(id);
            if (etiket is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var hata = await DogrulaAsync(ad, renk, haricTutulanId: id);
            if (hata is not null)
            {
                return IslemSonucu.Gecersiz(hata);
            }

            etiket.Ad = ad!.Trim();
            etiket.Renk = renk!.ToLowerInvariant();
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Etiket görevlerden de kalkar (GorevEtiket ilişkisi veritabanında cascade).
        public async Task<IslemSonucu> SilAsync(int id)
        {
            var etiket = await _db.Etiketler.FindAsync(id);
            if (etiket is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            _db.Etiketler.Remove(etiket);
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Görevin etiketlerini verilen listeyle eşitler: listede olmayanlar kaldırılır, yeniler eklenir.
        // Boş liste görevin bütün etiketlerini kaldırır.
        public async Task<IslemSonucu> GorevEtiketleriniAyarlaAsync(int gorevId, IEnumerable<int> etiketIdleri, string kullaniciId)
        {
            var gorev = await _db.Gorevler
                .Include(g => g.GorevEtiketler)
                .FirstOrDefaultAsync(g => g.Id == gorevId);

            if (gorev is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.UyeMiAsync(gorev.ProjeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            var istenen = etiketIdleri.Distinct().ToList();
            var mevcutSayi = await _db.Etiketler.CountAsync(e => istenen.Contains(e.Id));
            if (mevcutSayi != istenen.Count)
            {
                return IslemSonucu.Gecersiz("Seçilen etiketlerden biri bulunamadı.");
            }

            _db.GorevEtiketler.RemoveRange(gorev.GorevEtiketler.Where(ge => !istenen.Contains(ge.EtiketId)).ToList());

            foreach (var etiketId in istenen.Where(id => gorev.GorevEtiketler.All(ge => ge.EtiketId != id)))
            {
                gorev.GorevEtiketler.Add(new GorevEtiket { GorevId = gorevId, EtiketId = etiketId });
            }

            await _db.SaveChangesAsync();
            return IslemSonucu.Basarili();
        }

        // Hata yoksa null döner.
        private async Task<string?> DogrulaAsync(string? ad, string? renk, int? haricTutulanId)
        {
            var temizAd = ad?.Trim() ?? string.Empty;

            if (temizAd.Length == 0)
            {
                return "Etiket adı zorunludur.";
            }

            if (temizAd.Length > AdUzunlukSiniri)
            {
                return $"Etiket adı en fazla {AdUzunlukSiniri} karakter olabilir.";
            }

            if (renk is null || !RenkKalibi.IsMatch(renk))
            {
                return "Geçerli bir renk seç.";
            }

            // Etiket sayısı az olduğu için adlar belleğe alınır; Türkçe büyük/küçük harf
            // kuralıyla ("İyileştirme" = "iyileştirme") karşılaştırılır.
            var digerAdlar = await _db.Etiketler
                .Where(e => haricTutulanId == null || e.Id != haricTutulanId)
                .Select(e => e.Ad)
                .ToListAsync();

            if (digerAdlar.Any(a => string.Compare(a, temizAd, Turkce, CompareOptions.IgnoreCase) == 0))
            {
                return "Bu adda bir etiket zaten var.";
            }

            return null;
        }

        // Görünümler veritabanındaki rengi style özniteliğine yazmadan önce bununla denetler.
        public static bool GecerliRenkMi(string? renk) => renk is not null && RenkKalibi.IsMatch(renk);
    }
}
