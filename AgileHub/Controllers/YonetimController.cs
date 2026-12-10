using AgileHub.Data;
using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // Yönetici paneli yalnızca site yöneticisinindir. Kullanıcı kuralları KullaniciYonetimServisi'nde,
    // bütün projeler üzerindeki işler ProjeYonetimServisi'nde.
    [Authorize(Roles = Roller.Yonetici)]
    public class YonetimController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly KullaniciYonetimServisi _yonetimServisi;
        private readonly ProjeYonetimServisi _projeYonetimServisi;

        public YonetimController(
            UserManager<ApplicationUser> userManager,
            KullaniciYonetimServisi yonetimServisi,
            ProjeYonetimServisi projeYonetimServisi)
        {
            _userManager = userManager;
            _yonetimServisi = yonetimServisi;
            _projeYonetimServisi = projeYonetimServisi;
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

        // GET: /Yonetim/Projeler?arama=kütüp
        public async Task<IActionResult> Projeler(string? arama)
        {
            return View(new ProjeListesiViewModel
            {
                Arama = arama,
                Projeler = await _projeYonetimServisi.ListeleAsync(arama)
            });
        }

        // GET: /Yonetim/Proje/5
        public async Task<IActionResult> Proje(int id)
        {
            var sonuc = await _projeYonetimServisi.DetayAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            return View(sonuc.Deger);
        }

        // POST: /Yonetim/SahipligiDevret
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SahipligiDevret(int id, string? yeniSahipId)
        {
            var sonuc = await _projeYonetimServisi.SahipligiDevretAsync(id, yeniSahipId);

            if (sonuc.Durum == IslemDurumu.Bulunamadi)
            {
                return NotFound();
            }

            if (sonuc.BasariliMi)
            {
                TempData["Mesaj"] = "Projenin sahipliği devredildi.";
            }
            else
            {
                TempData["Hata"] = sonuc.Hata;
            }

            return RedirectToAction(nameof(Proje), new { id });
        }

        // POST: /Yonetim/ProjeSil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProjeSil(int id)
        {
            var sonuc = await _projeYonetimServisi.SilAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            TempData["Mesaj"] = $"\"{sonuc.Deger}\" projesi silindi.";
            return RedirectToAction(nameof(Projeler));
        }
    }
}
