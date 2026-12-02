using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // İnce controller: yetki ve iş kuralları ProjeServisi'nde, burada yalnızca HTTP karşılığı var.
    [Authorize]
    public class ProjeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ProjeServisi _projeServisi;

        public ProjeController(UserManager<ApplicationUser> userManager, ProjeServisi projeServisi)
        {
            _userManager = userManager;
            _projeServisi = projeServisi;
        }

        private string KullaniciId => _userManager.GetUserId(User)!;

        private IActionResult HataSonucu(IslemDurumu durum)
        {
            return durum switch
            {
                IslemDurumu.Bulunamadi => NotFound(),
                IslemDurumu.Yetkisiz => Forbid(),
                _ => BadRequest()
            };
        }

        // GET: /Proje
        public async Task<IActionResult> Index()
        {
            var projeler = await _projeServisi.ListeleAsync(KullaniciId);
            return View(projeler);
        }

        // GET: /Proje/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var sonuc = await _projeServisi.DetayGetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc.Durum);
            }

            var proje = sonuc.Deger!;
            var benimUyeligim = proje.ProjeUyeleri.First(u => u.KullaniciId == KullaniciId);

            ViewBag.KullaniciId = KullaniciId;
            ViewBag.OlusturanBenMiyim = proje.OlusturanKullaniciId == KullaniciId;
            ViewBag.YoneticiMiyim = benimUyeligim.Rol == ProjeRolu.Yonetici;
            return View(proje);
        }

        // GET: /Proje/Create
        public IActionResult Create()
        {
            return View(new ProjeFormViewModel());
        }

        // POST: /Proje/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _projeServisi.OlusturAsync(model.Ad, model.Aciklama, KullaniciId);

            TempData["Mesaj"] = "Proje oluşturuldu.";
            return RedirectToAction(nameof(Details), new { id = sonuc.Deger!.Id });
        }

        // GET: /Proje/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var sonuc = await _projeServisi.DuzenlemeIcinGetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc.Durum);
            }

            return View(new ProjeFormViewModel
            {
                Id = sonuc.Deger!.Id,
                Ad = sonuc.Deger.Ad,
                Aciklama = sonuc.Deger.Aciklama
            });
        }

        // POST: /Proje/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjeFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            // Form geçersizken de önce yetki bakılır: yetkisiz kullanıcı 403 alır.
            var yetki = await _projeServisi.DuzenlemeIcinGetirAsync(id, KullaniciId);

            if (!yetki.BasariliMi)
            {
                return HataSonucu(yetki.Durum);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _projeServisi.GuncelleAsync(id, model.Ad, model.Aciklama, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc.Durum);
            }

            TempData["Mesaj"] = "Proje güncellendi.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /Proje/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var sonuc = await _projeServisi.SilmeIcinGetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc.Durum);
            }

            return View(sonuc.Deger);
        }

        // POST: /Proje/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sonuc = await _projeServisi.SilAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc.Durum);
            }

            TempData["Mesaj"] = "Proje silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
