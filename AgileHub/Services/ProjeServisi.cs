using AgileHub.Data;
using AgileHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Proje okuma, oluşturma, düzenleme, silme ve üye yönetimi.
    // Yetki kuralları burada: ayarlar ve üyeler proje yöneticilerinin, silme yalnızca oluşturanın.
    // Controller'lar sonucu HTTP'ye çevirir (404 / 403 / TempData["Hata"]).
    public class ProjeServisi
    {
        private readonly ApplicationDbContext _db;
        private readonly ProjeYetkiServisi _yetki;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjeServisi(ApplicationDbContext db, ProjeYetkiServisi yetki, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _yetki = yetki;
            _userManager = userManager;
        }

        // Kullanıcının üyesi olduğu projeler, en yeni oluşturulan önce.
        // OlusturanKullanici, DTO'daki ad için yüklenir.
        public Task<List<Proje>> UyesiOldugumProjeleriGetirAsync(string kullaniciId)
        {
            return _yetki.UyesiOldugumProjeler(kullaniciId)
                .Include(p => p.OlusturanKullanici)
                .OrderByDescending(p => p.OlusturmaTarihi)
                .ThenByDescending(p => p.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        // Projelerim sayfası: üye sayısı için üyelikler de yüklenir.
        public Task<List<Proje>> ListeleAsync(string kullaniciId)
        {
            return _yetki.UyesiOldugumProjeler(kullaniciId)
                .Include(p => p.OlusturanKullanici)
                .Include(p => p.ProjeUyeleri)
                .OrderByDescending(p => p.OlusturmaTarihi)
                .ThenByDescending(p => p.Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IslemSonucu<Proje>> GetirAsync(int projeId, string kullaniciId)
        {
            var proje = await _db.Projeler
                .Include(p => p.OlusturanKullanici)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.UyeMiAsync(projeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            return IslemSonucu<Proje>.Basarili(proje);
        }

        // Proje üyeleri rolleriyle, ada göre sıralı (API). Yalnızca üyeler görebilir.
        public async Task<IslemSonucu<List<ProjeUyesi>>> UyeleriGetirAsync(int projeId, string kullaniciId)
        {
            if (!await _db.Projeler.AnyAsync(p => p.Id == projeId))
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.UyeMiAsync(projeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            var uyeler = await _db.ProjeUyeleri
                .Where(u => u.ProjeId == projeId)
                .Include(u => u.Kullanici)
                .OrderBy(u => u.Kullanici!.Ad)
                .ThenBy(u => u.Kullanici!.Soyad)
                .AsNoTracking()
                .ToListAsync();

            return IslemSonucu<List<ProjeUyesi>>.Basarili(uyeler);
        }

        // Proje detay sayfası: üyeler (rolleriyle), sprintler ve görevler. Yalnızca üyeler görebilir.
        public async Task<IslemSonucu<Proje>> DetayGetirAsync(int projeId, string kullaniciId)
        {
            var proje = await _db.Projeler
                .Include(p => p.OlusturanKullanici)
                .Include(p => p.ProjeUyeleri).ThenInclude(u => u.Kullanici)
                .Include(p => p.Sprintler)
                .Include(p => p.Gorevler)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!proje.ProjeUyeleri.Any(u => u.KullaniciId == kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            return IslemSonucu<Proje>.Basarili(proje);
        }

        // Formdaki sınırlarla aynı (ProjeFormViewModel); form dışından gelen istekler için serviste de denetlenir.
        private static string? AlanHatasi(string? ad, string? aciklama)
        {
            if (string.IsNullOrWhiteSpace(ad))
            {
                return "Proje adı zorunludur.";
            }

            if (ad.Trim().Length > 200)
            {
                return "Proje adı en fazla 200 karakter olabilir.";
            }

            if (aciklama?.Length > 1000)
            {
                return "Proje açıklaması en fazla 1000 karakter olabilir.";
            }

            return null;
        }

        // Oluşturan kişi projenin ilk üyesi ve proje yöneticisi olur.
        public async Task<IslemSonucu<Proje>> OlusturAsync(string ad, string? aciklama, string kullaniciId)
        {
            if (AlanHatasi(ad, aciklama) is string hata)
            {
                return IslemSonucu.Gecersiz(hata);
            }

            var proje = new Proje
            {
                Ad = ad.Trim(),
                Aciklama = aciklama,
                OlusturmaTarihi = DateTime.Now,
                OlusturanKullaniciId = kullaniciId
            };

            proje.ProjeUyeleri.Add(new ProjeUyesi
            {
                KullaniciId = kullaniciId,
                KatilmaTarihi = DateTime.Now,
                Rol = ProjeRolu.Yonetici
            });

            _db.Projeler.Add(proje);
            await _db.SaveChangesAsync();

            return IslemSonucu<Proje>.Basarili(proje);
        }

        // Düzenleme formu için projeyi getirir; yalnızca proje yöneticileri.
        public async Task<IslemSonucu<Proje>> DuzenlemeIcinGetirAsync(int projeId, string kullaniciId)
        {
            var proje = await _db.Projeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.YonetebilirMiAsync(projeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            return IslemSonucu<Proje>.Basarili(proje);
        }

        public async Task<IslemSonucu> GuncelleAsync(int projeId, string ad, string? aciklama, string kullaniciId)
        {
            var proje = await _db.Projeler.FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.YonetebilirMiAsync(projeId, kullaniciId))
            {
                return IslemSonucu.Yetkisiz();
            }

            if (AlanHatasi(ad, aciklama) is string hata)
            {
                return IslemSonucu.Gecersiz(hata);
            }

            proje.Ad = ad.Trim();
            proje.Aciklama = aciklama;
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Silme onay sayfası: projeyle silinecek kayıtların sayıları için ilişkiler yüklenir.
        public async Task<IslemSonucu<Proje>> SilmeIcinGetirAsync(int projeId, string kullaniciId)
        {
            var proje = await _db.Projeler
                .Include(p => p.OlusturanKullanici)
                .Include(p => p.Sprintler)
                .Include(p => p.Gorevler)
                .Include(p => p.ProjeUyeleri)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (proje.OlusturanKullaniciId != kullaniciId)
            {
                return IslemSonucu.Yetkisiz();
            }

            return IslemSonucu<Proje>.Basarili(proje);
        }

        // Projeyi yalnızca oluşturan silebilir (proje yöneticisi bile silemez).
        public async Task<IslemSonucu> SilAsync(int projeId, string kullaniciId)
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

            if (proje.OlusturanKullaniciId != kullaniciId)
            {
                return IslemSonucu.Yetkisiz();
            }

            // Gorev -> Sprint ilişkisi NoAction olduğu için görevleri ve sprintleri
            // açıkça siliyoruz; EF önce görevleri, sonra sprintleri siler.
            // Yorumlar, görev etiketleri ve proje üyeleri veritabanında cascade ile silinir.
            _db.Gorevler.RemoveRange(proje.Gorevler);
            _db.Sprintler.RemoveRange(proje.Sprintler);
            _db.Projeler.Remove(proje);
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Projeye e-postayla üye ekler (rolü Üye). Dönen değer, mesajda adını göstermek için eklenen kullanıcıdır.
        public async Task<IslemSonucu<ApplicationUser>> UyeEkleAsync(int projeId, string? email, string islemYapanId)
        {
            if (!await _db.Projeler.AnyAsync(p => p.Id == projeId))
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.YonetebilirMiAsync(projeId, islemYapanId))
            {
                return IslemSonucu.Yetkisiz();
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return IslemSonucu.Gecersiz("E-posta adresi zorunludur.");
            }

            var kullanici = await _userManager.FindByEmailAsync(email.Trim());

            if (kullanici is null)
            {
                return IslemSonucu.Gecersiz("Bu e-posta adresiyle kayıtlı kullanıcı bulunamadı.");
            }

            if (await _yetki.UyeMiAsync(projeId, kullanici.Id))
            {
                return IslemSonucu.Gecersiz("Bu kullanıcı zaten projenin üyesi.");
            }

            _db.ProjeUyeleri.Add(new ProjeUyesi
            {
                ProjeId = projeId,
                KullaniciId = kullanici.Id,
                KatilmaTarihi = DateTime.Now,
                Rol = ProjeRolu.Uye
            });

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Aynı anda iki istek gelirse benzersiz indeks ikincisini reddeder.
                return IslemSonucu.Gecersiz("Bu kullanıcı zaten projenin üyesi.");
            }

            return IslemSonucu<ApplicationUser>.Basarili(kullanici);
        }

        // Üyeyi projeden çıkarır; yalnızca proje yöneticileri. Oluşturan çıkarılamaz.
        public async Task<IslemSonucu<ProjeUyesi>> UyeCikarAsync(int projeId, int uyeId, string islemYapanId)
        {
            var proje = await _db.Projeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.YonetebilirMiAsync(projeId, islemYapanId))
            {
                return IslemSonucu.Yetkisiz();
            }

            var uye = await _db.ProjeUyeleri
                .Include(u => u.Kullanici)
                .FirstOrDefaultAsync(u => u.Id == uyeId && u.ProjeId == projeId);

            if (uye is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (uye.KullaniciId == proje.OlusturanKullaniciId)
            {
                return IslemSonucu.Gecersiz("Projeyi oluşturan kişi projeden çıkarılamaz.");
            }

            if (uye.Rol == ProjeRolu.Yonetici && !await BaskaYoneticiVarMiAsync(projeId, uye.Id))
            {
                return IslemSonucu.Gecersiz("Projede en az bir yönetici kalmalı.");
            }

            _db.ProjeUyeleri.Remove(uye);
            await _db.SaveChangesAsync();

            return IslemSonucu<ProjeUyesi>.Basarili(uye);
        }

        // Üyenin proje rolünü değiştirir; yalnızca proje yöneticileri.
        // Oluşturanın rolü düşürülemez; projede en az bir yönetici kalır.
        public async Task<IslemSonucu<ProjeUyesi>> UyeRoluDegistirAsync(int projeId, int uyeId, ProjeRolu yeniRol, string islemYapanId)
        {
            var proje = await _db.Projeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!await _yetki.YonetebilirMiAsync(projeId, islemYapanId))
            {
                return IslemSonucu.Yetkisiz();
            }

            var uye = await _db.ProjeUyeleri
                .Include(u => u.Kullanici)
                .FirstOrDefaultAsync(u => u.Id == uyeId && u.ProjeId == projeId);

            if (uye is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (!Enum.IsDefined(yeniRol))
            {
                return IslemSonucu.Gecersiz("Geçersiz proje rolü.");
            }

            if (uye.Rol == yeniRol)
            {
                return IslemSonucu<ProjeUyesi>.Basarili(uye);
            }

            if (yeniRol == ProjeRolu.Uye)
            {
                if (uye.KullaniciId == proje.OlusturanKullaniciId)
                {
                    return IslemSonucu.Gecersiz("Projeyi oluşturan kişinin yönetici rolü kaldırılamaz.");
                }

                if (!await BaskaYoneticiVarMiAsync(projeId, uye.Id))
                {
                    return IslemSonucu.Gecersiz("Projede en az bir yönetici kalmalı.");
                }
            }

            uye.Rol = yeniRol;
            await _db.SaveChangesAsync();

            return IslemSonucu<ProjeUyesi>.Basarili(uye);
        }

        // Üye kendi isteğiyle projeden ayrılır. Oluşturan ayrılamaz.
        public async Task<IslemSonucu> ProjedenAyrilAsync(int projeId, string kullaniciId)
        {
            var proje = await _db.Projeler.AsNoTracking().FirstOrDefaultAsync(p => p.Id == projeId);

            if (proje is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var uye = await _db.ProjeUyeleri
                .FirstOrDefaultAsync(u => u.ProjeId == projeId && u.KullaniciId == kullaniciId);

            if (uye is null)
            {
                return IslemSonucu.Yetkisiz();
            }

            if (kullaniciId == proje.OlusturanKullaniciId)
            {
                return IslemSonucu.Gecersiz("Projeyi oluşturan kişi projeden ayrılamaz.");
            }

            if (uye.Rol == ProjeRolu.Yonetici && !await BaskaYoneticiVarMiAsync(projeId, uye.Id))
            {
                return IslemSonucu.Gecersiz("Projede en az bir yönetici kalmalı.");
            }

            _db.ProjeUyeleri.Remove(uye);
            await _db.SaveChangesAsync();

            return IslemSonucu.Basarili();
        }

        // Belirtilen üyelik dışında projede yönetici var mı?
        private Task<bool> BaskaYoneticiVarMiAsync(int projeId, int haricUyeId)
        {
            return _db.ProjeUyeleri.AnyAsync(u =>
                u.ProjeId == projeId && u.Id != haricUyeId && u.Rol == ProjeRolu.Yonetici);
        }
    }
}
