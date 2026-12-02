using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // İnce controller: yetki ve iş kuralları ProjeServisi'nde.
    // Yetkisiz 403, olmayan kayıt 404, kural ihlali TempData["Hata"] ile proje detayına döner.
    [Authorize]
    public class ProjeUyeleriController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ProjeServisi _projeServisi;

        public ProjeUyeleriController(UserManager<ApplicationUser> userManager, ProjeServisi projeServisi)
        {
            _userManager = userManager;
            _projeServisi = projeServisi;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        private IActionResult ProjeDetayinaDon(int projeId)
        {
            return RedirectToAction("Details", "Proje", new { id = projeId }, "uyeler");
        }

        // Başarısız sonucu çevirir: Gecersiz → hata mesajıyla proje detayı.
        private IActionResult HataSonucu(int projeId, IslemDurumu durum, string? hata)
        {
            switch (durum)
            {
                case IslemDurumu.Bulunamadi:
                    return NotFound();
                case IslemDurumu.Yetkisiz:
                    return Forbid();
                default:
                    TempData["Hata"] = hata;
                    return ProjeDetayinaDon(projeId);
            }
        }

        // POST: /ProjeUyeleri/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int projeId, string? email)
        {
            var sonuc = await _projeServisi.UyeEkleAsync(projeId, email, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(projeId, sonuc.Durum, sonuc.Hata);
            }

            TempData["Mesaj"] = $"{sonuc.Deger!.Ad} {sonuc.Deger.Soyad} projeye eklendi.";
            return ProjeDetayinaDon(projeId);
        }

        // POST: /ProjeUyeleri/Cikar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikar(int projeId, int uyeId)
        {
            var sonuc = await _projeServisi.UyeCikarAsync(projeId, uyeId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(projeId, sonuc.Durum, sonuc.Hata);
            }

            TempData["Mesaj"] = $"{sonuc.Deger!.Kullanici?.Ad} {sonuc.Deger.Kullanici?.Soyad} projeden çıkarıldı.";
            return ProjeDetayinaDon(projeId);
        }

        // POST: /ProjeUyeleri/RolDegistir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(int projeId, int uyeId, ProjeRolu rol)
        {
            var sonuc = await _projeServisi.UyeRoluDegistirAsync(projeId, uyeId, rol, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(projeId, sonuc.Durum, sonuc.Hata);
            }

            var ad = $"{sonuc.Deger!.Kullanici?.Ad} {sonuc.Deger.Kullanici?.Soyad}";
            TempData["Mesaj"] = rol == ProjeRolu.Yonetici
                ? $"{ad} proje yöneticisi yapıldı."
                : $"{ad} üye yapıldı.";
            return ProjeDetayinaDon(projeId);
        }

        // POST: /ProjeUyeleri/Ayril
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ayril(int projeId)
        {
            var sonuc = await _projeServisi.ProjedenAyrilAsync(projeId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(projeId, sonuc.Durum, sonuc.Hata);
            }

            TempData["Mesaj"] = "Projeden ayrıldın.";
            return RedirectToAction("Index", "Proje");
        }
    }
}
