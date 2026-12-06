using AgileHub.Data;
using AgileHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Services
{
    // Site yöneticisinin kullanıcı ve rol işlemleri. Yetki (yalnızca Yonetici rolü) controller'daki
    // [Authorize] ile verilir; burada hedef kullanıcıyla ilgili kurallar (kendine, son yöneticiye dokunma) uygulanır.
    // Her kullanıcının tek rolü vardır: Yonetici ya da Kullanici.
    public class KullaniciYonetimServisi
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public KullaniciYonetimServisi(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // Yönetici kilidi DateTimeOffset.MaxValue'dur; hatalı deneme kilidi birkaç dakika sürer.
        // Veritabanından dönen değerde hassasiyet kaybı olabileceği için eşitlik yerine uzak bir tarihle karşılaştırılır.
        private static readonly DateTimeOffset YoneticiKilidiSiniri = new(9000, 1, 1, 0, 0, 0, TimeSpan.Zero);

        // Giriş ekranları (web ve API) kilit mesajını seçmek için de kullanır.
        public static bool YoneticiTarafindanKilitliMi(ApplicationUser kullanici)
        {
            return kullanici.LockoutEnd is DateTimeOffset bitis && bitis >= YoneticiKilidiSiniri;
        }

        private static string AdSoyad(ApplicationUser kullanici)
        {
            var adSoyad = $"{kullanici.Ad} {kullanici.Soyad}".Trim();
            return adSoyad.Length > 0 ? adSoyad : kullanici.Email ?? kullanici.UserName ?? kullanici.Id;
        }

        // Kullanıcı id'si → rol adı (her kullanıcının tek rolü vardır). Rolü olmayan kullanıcı "Kullanici" sayılır.
        private IQueryable<string?> RolAdi(string kullaniciId)
        {
            return from ur in _db.UserRoles
                   join r in _db.Roles on ur.RoleId equals r.Id
                   where ur.UserId == kullaniciId
                   select r.Name;
        }

        public async Task<List<KullaniciOzeti>> ListeleAsync(string? arama, string? rol)
        {
            var simdi = DateTimeOffset.UtcNow;
            var sorgu = _db.Users.AsNoTracking().Select(u => new
            {
                u.Id,
                u.Ad,
                u.Soyad,
                u.Email,
                u.LockoutEnd,
                Rol = (from ur in _db.UserRoles
                       join r in _db.Roles on ur.RoleId equals r.Id
                       where ur.UserId == u.Id
                       select r.Name).FirstOrDefault(),
                ProjeSayisi = u.ProjeUyelikleri.Count
            });

            arama = arama?.Trim();
            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(u => u.Ad.Contains(arama) || u.Soyad.Contains(arama) || u.Email!.Contains(arama));
            }

            if (rol == Roller.Yonetici)
            {
                sorgu = sorgu.Where(u => u.Rol == Roller.Yonetici);
            }
            else if (rol == Roller.Kullanici)
            {
                sorgu = sorgu.Where(u => u.Rol == null || u.Rol != Roller.Yonetici);
            }

            var satirlar = await sorgu.OrderBy(u => u.Ad).ThenBy(u => u.Soyad).ThenBy(u => u.Email).ToListAsync();

            return satirlar
                .Select(u =>
                {
                    var kullanici = new ApplicationUser { Ad = u.Ad, Soyad = u.Soyad, Email = u.Email, LockoutEnd = u.LockoutEnd };
                    return new KullaniciOzeti(
                        u.Id,
                        AdSoyad(kullanici),
                        u.Email ?? string.Empty,
                        u.Rol ?? Roller.Kullanici,
                        u.ProjeSayisi,
                        u.LockoutEnd is DateTimeOffset bitis && bitis > simdi,
                        YoneticiTarafindanKilitliMi(kullanici));
                })
                .ToList();
        }

        public async Task<IslemSonucu<KullaniciDetayi>> DetayAsync(string id)
        {
            var kullanici = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

            if (kullanici is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var rol = await RolAdi(id).FirstOrDefaultAsync();

            var projeler = await _db.ProjeUyeleri
                .AsNoTracking()
                .Where(pu => pu.KullaniciId == id)
                .OrderBy(pu => pu.Proje!.Ad)
                .Select(pu => new KullaniciProjesi(pu.ProjeId, pu.Proje!.Ad, pu.Rol, pu.Proje.OlusturanKullaniciId == id))
                .ToListAsync();

            var ozet = new KullaniciOzeti(
                kullanici.Id,
                AdSoyad(kullanici),
                kullanici.Email ?? string.Empty,
                rol ?? Roller.Kullanici,
                projeler.Count,
                kullanici.LockoutEnd is DateTimeOffset bitis && bitis > DateTimeOffset.UtcNow,
                YoneticiTarafindanKilitliMi(kullanici));

            return IslemSonucu<KullaniciDetayi>.Basarili(new KullaniciDetayi(ozet, projeler));
        }

        public async Task<IslemSonucu> RolDegistirAsync(string hedefId, string yeniRol, string islemYapanId)
        {
            if (yeniRol is not (Roller.Yonetici or Roller.Kullanici))
            {
                return IslemSonucu.Gecersiz("Geçersiz rol.");
            }

            var hedef = await _userManager.FindByIdAsync(hedefId);

            if (hedef is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var mevcutRoller = await _userManager.GetRolesAsync(hedef);

            if (mevcutRoller.Count == 1 && mevcutRoller[0] == yeniRol)
            {
                return IslemSonucu.Basarili();
            }

            if (mevcutRoller.Contains(Roller.Yonetici) && yeniRol != Roller.Yonetici)
            {
                if (hedefId == islemYapanId)
                {
                    return IslemSonucu.Gecersiz("Kendi yönetici rolünü kaldıramazsın.");
                }

                var yoneticiler = await _userManager.GetUsersInRoleAsync(Roller.Yonetici);
                if (yoneticiler.Count <= 1)
                {
                    return IslemSonucu.Gecersiz("Son yöneticinin rolü değiştirilemez; sitede en az bir yönetici kalmalı.");
                }
            }

            var sonuc = await _userManager.RemoveFromRolesAsync(hedef, mevcutRoller);
            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.AddToRoleAsync(hedef, yeniRol);
            }

            // Rol cookie'de saklanır; damga değişince açık oturum yeniden doğrulamada yeni rolü alır.
            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.UpdateSecurityStampAsync(hedef);
            }

            return sonuc.Succeeded ? IslemSonucu.Basarili() : IdentityHatasi(sonuc);
        }

        public async Task<IslemSonucu> KilitleAsync(string hedefId, string islemYapanId)
        {
            if (hedefId == islemYapanId)
            {
                return IslemSonucu.Gecersiz("Kendini kilitleyemezsin.");
            }

            var hedef = await _userManager.FindByIdAsync(hedefId);

            if (hedef is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            if (YoneticiTarafindanKilitliMi(hedef))
            {
                return IslemSonucu.Basarili();
            }

            // Kilit süresi yalnızca kilitlemeye izin verilen hesapta yazılabilir.
            var sonuc = await _userManager.SetLockoutEnabledAsync(hedef, true);
            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.SetLockoutEndDateAsync(hedef, DateTimeOffset.MaxValue);
            }

            // Damga değişince açık web oturumu yeniden doğrulamada düşer.
            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.UpdateSecurityStampAsync(hedef);
            }

            return sonuc.Succeeded ? IslemSonucu.Basarili() : IdentityHatasi(sonuc);
        }

        public async Task<IslemSonucu> KilidiAcAsync(string hedefId, string islemYapanId)
        {
            if (hedefId == islemYapanId)
            {
                return IslemSonucu.Gecersiz("Kendi hesabının kilidini buradan açamazsın.");
            }

            var hedef = await _userManager.FindByIdAsync(hedefId);

            if (hedef is null)
            {
                return IslemSonucu.Bulunamadi();
            }

            var sonuc = await _userManager.SetLockoutEndDateAsync(hedef, null);
            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.ResetAccessFailedCountAsync(hedef);
            }

            if (sonuc.Succeeded)
            {
                sonuc = await _userManager.UpdateSecurityStampAsync(hedef);
            }

            return sonuc.Succeeded ? IslemSonucu.Basarili() : IdentityHatasi(sonuc);
        }

        public async Task<PanelOzeti> PanelOzetiAsync()
        {
            var simdi = DateTimeOffset.UtcNow;

            return new PanelOzeti(
                await _db.Users.CountAsync(),
                await _db.Users.CountAsync(u => u.LockoutEnd != null && u.LockoutEnd > simdi),
                await _db.Projeler.CountAsync(),
                await _db.Gorevler.CountAsync());
        }

        private static IslemSonucu IdentityHatasi(IdentityResult sonuc)
        {
            return IslemSonucu.Gecersiz(string.Join(" ", sonuc.Errors.Select(e => e.Description)));
        }
    }
}
