using AgileHub.Data;
using AgileHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Site yöneticisinin bütün projeler üzerindeki işleri. Proje üyeliği aranmaz; yetki
    // controller'daki [Authorize(Roles = Roller.Yonetici)] ile verilir. Projenin kendi kuralları
    // (üye yönetimi, sahibin silmesi) ProjeServisi'nde kalır.
    public class ProjeYonetimServisi
    {
        private readonly ApplicationDbContext _db;

        public ProjeYonetimServisi(ApplicationDbContext db)
        {
            _db = db;
        }

        private static string AdSoyad(string? ad, string? soyad, string? email)
        {
            var adSoyad = $"{ad} {soyad}".Trim();
            return adSoyad.Length > 0 ? adSoyad : email ?? string.Empty;
        }

        // Ozet sorgusu liste ve detayda ortak; satırı ProjeYonetimOzeti'ne bellekte çevirmek için anonim tip döner.
        private IQueryable<OzetSatiri> OzetSorgusu()
        {
            return _db.Projeler.AsNoTracking().Select(p => new OzetSatiri
            {
                Id = p.Id,
                Ad = p.Ad,
                OlusturmaTarihi = p.OlusturmaTarihi,
                SahipAd = p.OlusturanKullanici!.Ad,
                SahipSoyad = p.OlusturanKullanici.Soyad,
                SahipEmail = p.OlusturanKullanici.Email,
                UyeSayisi = p.ProjeUyeleri.Count,
                SprintSayisi = p.Sprintler.Count,
                GorevSayisi = p.Gorevler.Count,
                AktifSprintAdi = p.Sprintler.Where(s => s.Durum == SprintDurumu.Aktif).Select(s => s.Ad).FirstOrDefault()
            });
        }

        // EF'nin Where ile çevirebilmesi için özellikleri ayarlanabilir sınıf (record kurucusu çevrilemiyor).
        private class OzetSatiri
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;
            public DateTime OlusturmaTarihi { get; set; }
            public string? SahipAd { get; set; }
            public string? SahipSoyad { get; set; }
            public string? SahipEmail { get; set; }
            public int UyeSayisi { get; set; }
            public int SprintSayisi { get; set; }
            public int GorevSayisi { get; set; }
            public string? AktifSprintAdi { get; set; }

            public ProjeYonetimOzeti Ozet() => new(
                Id, Ad, AdSoyad(SahipAd, SahipSoyad, SahipEmail), SahipEmail ?? string.Empty,
                OlusturmaTarihi, UyeSayisi, SprintSayisi, GorevSayisi, AktifSprintAdi);
        }

        // Arama proje adında ve sahibin adı/soyadı/e-postasında; en yeni proje önce.
        public async Task<List<ProjeYonetimOzeti>> ListeleAsync(string? arama)
        {
            var sorgu = OzetSorgusu();

            arama = arama?.Trim();
            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(p => p.Ad.Contains(arama)
                    || p.SahipAd!.Contains(arama)
                    || p.SahipSoyad!.Contains(arama)
                    || p.SahipEmail!.Contains(arama));
            }

            var satirlar = await sorgu.OrderByDescending(p => p.OlusturmaTarihi).ThenByDescending(p => p.Id).ToListAsync();
            return satirlar.Select(s => s.Ozet()).ToList();
        }

        public async Task<IslemSonucu<ProjeYonetimDetayi>> DetayAsync(int id)
        {
            var satir = await OzetSorgusu().FirstOrDefaultAsync(p => p.Id == id);

            if (satir is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var proje = await _db.Projeler
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new { p.Aciklama, p.OlusturanKullaniciId })
                .FirstAsync();

            var uyeler = (await _db.ProjeUyeleri
                    .AsNoTracking()
                    .Where(u => u.ProjeId == id)
                    .Select(u => new
                    {
                        u.KullaniciId,
                        u.Kullanici!.Ad,
                        u.Kullanici.Soyad,
                        u.Kullanici.Email,
                        u.Rol,
                        u.KatilmaTarihi
                    })
                    .ToListAsync())
                .Select(u => new ProjeYonetimUyesi(
                    u.KullaniciId,
                    AdSoyad(u.Ad, u.Soyad, u.Email),
                    u.Email ?? string.Empty,
                    u.Rol,
                    u.KullaniciId == proje.OlusturanKullaniciId,
                    u.KatilmaTarihi))
                // Sahip önce, sonra proje yöneticileri, sonra ada göre.
                .OrderByDescending(u => u.SahipMi)
                .ThenByDescending(u => u.Rol)
                .ThenBy(u => u.AdSoyad)
                .ToList();

            var sprintler = (await _db.Sprintler
                    .AsNoTracking()
                    .Where(s => s.ProjeId == id)
                    .OrderByDescending(s => s.BaslangicTarihi)
                    .Select(s => new
                    {
                        s.Id,
                        s.Ad,
                        s.Durum,
                        s.BaslangicTarihi,
                        s.BitisTarihi,
                        Toplam = s.Gorevler.Sum(g => g.StoryPoint ?? 0),
                        Biten = s.Gorevler.Where(g => g.Durum == GorevDurumu.Bitti).Sum(g => g.StoryPoint ?? 0)
                    })
                    .ToListAsync())
                .Select(s => new ProjeYonetimSprinti(s.Id, s.Ad, s.Durum, s.BaslangicTarihi, s.BitisTarihi, s.Toplam, s.Biten))
                .ToList();

            var sayilar = await _db.Gorevler
                .AsNoTracking()
                .Where(g => g.ProjeId == id)
                .GroupBy(g => g.Durum)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(g => g.Durum, g => g.Sayi);

            var gorevSayilari = Enum.GetValues<GorevDurumu>()
                .Select(d => new DurumSayisi(d, sayilar.GetValueOrDefault(d)))
                .ToList();

            return IslemSonucu<ProjeYonetimDetayi>.Basarili(
                new ProjeYonetimDetayi(satir.Ozet(), proje.Aciklama, uyeler, sprintler, gorevSayilari));
        }

        // Yeni sahip projenin üyesi olmalı; üyelik rolü Yonetici yapılır. Eski sahip projede kalır.
        public async Task<IslemSonucu> SahipligiDevretAsync(int projeId, string? yeniSahipKullaniciId)
        {
            var proje = await _db.Projeler.FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var uyelik = string.IsNullOrEmpty(yeniSahipKullaniciId)
                ? null
                : await _db.ProjeUyeleri.FirstOrDefaultAsync(u => u.ProjeId == projeId && u.KullaniciId == yeniSahipKullaniciId);

            if (uyelik is null)
            {
                return IslemSonucu.Gecersiz("Yeni sahip projenin üyesi olmalı.");
            }

            if (proje.OlusturanKullaniciId == yeniSahipKullaniciId)
            {
                return IslemSonucu.Gecersiz("Bu kişi zaten projenin sahibi.");
            }

            proje.OlusturanKullaniciId = uyelik.KullaniciId;
            uyelik.Rol = ProjeRolu.Yonetici;
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Değer olarak silinen projenin adı döner (mesaj için).
        public async Task<IslemSonucu<string>> SilAsync(int projeId)
        {
            var proje = await _db.Projeler
                .Include(p => p.Sprintler)
                .Include(p => p.Gorevler)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            // ProjeServisi.SilAsync ile aynı sıra: Gorev -> Sprint ilişkisi NoAction olduğu için önce görevler,
            // sonra sprintler, en son proje. Yorumlar, görev etiketleri ve üyelikler cascade ile silinir.
            _db.Gorevler.RemoveRange(proje.Gorevler);
            _db.Sprintler.RemoveRange(proje.Sprintler);
            _db.Projeler.Remove(proje);
            await _db.SaveChangesAsync();

            return IslemSonucu<string>.Basarili(proje.Ad);
        }
    }
}
