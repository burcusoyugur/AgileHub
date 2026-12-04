using AgileHub.Data;
using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // Yönetici paneli yalnızca site yöneticisinindir; kullanıcı kuralları KullaniciYonetimServisi'nde.
    // 7. haftada proje yönetimi de buraya eklenecek.
    [Authorize(Roles = Roller.Yonetici)]
    public class YonetimController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly KullaniciYonetimServisi _yonetimServisi;

        public YonetimController(UserManager<ApplicationUser> userManager, KullaniciYonetimServisi yonetimServisi)
        {
            _userManager = userManager;
            _yonetimServisi = yonetimServisi;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        // Rol ve kilit işlemlerinden sonra kullanıcının sayfasına dönülür; kayıt yoksa 404.
        private IActionResult SonucuGoster(IslemSonucu sonuc, string id, string basariMesaji)
        {
            if (sonuc.Durum == IslemDurumu.Bulunamadi)
            {
                return NotFound();
            }

            if (sonuc.BasariliMi)
            {
                TempData["Mesaj"] = basariMesaji;
            }
            else
            {
                TempData["Hata"] = sonuc.Hata;
            }

            return RedirectToAction(nameof(Kullanici), new { id });
        }

        // GET: /Yonetim
        public async Task<IActionResult> Index()
        {
            return View(await _yonetimServisi.PanelOzetiAsync());
        }

        // GET: /Yonetim/Kullanicilar?arama=ali&rol=Yonetici
        public async Task<IActionResult> Kullanicilar(string? arama, string? rol)
        {
            return View(new KullaniciListesiViewModel
            {
                Arama = arama,
                Rol = rol,
                Kullanicilar = await _yonetimServisi.ListeleAsync(arama, rol)
            });
        }

        // GET: /Yonetim/Kullanici/{id}
        public async Task<IActionResult> Kullanici(string id)
        {
            var sonuc = await _yonetimServisi.DetayAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            ViewBag.KendisiMi = id == KullaniciId;
            return View(sonuc.Deger);
        }

        // POST: /Yonetim/RolDegistir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(string id, string rol)
        {
            var sonuc = await _yonetimServisi.RolDegistirAsync(id, rol, KullaniciId);
            var rolAdi = rol == Roller.Yonetici ? "Yönetici" : "Kullanıcı";
            return SonucuGoster(sonuc, id, $"Rol \"{rolAdi}\" olarak değiştirildi.");
        }

        // POST: /Yonetim/Kilitle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kilitle(string id)
        {
            var sonuc = await _yonetimServisi.KilitleAsync(id, KullaniciId);
            return SonucuGoster(sonuc, id, "Hesap kilitlendi. Kullanıcı giriş yapamaz.");
        }

        // POST: /Yonetim/KilidiAc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KilidiAc(string id)
        {
            var sonuc = await _yonetimServisi.KilidiAcAsync(id, KullaniciId);
            return SonucuGoster(sonuc, id, "Hesabın kilidi açıldı.");
        }
    }
}
