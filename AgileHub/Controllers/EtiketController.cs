using AgileHub.Data;
using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // Etiket yönetimi yalnızca site yöneticisinindir; kurallar EtiketServisi'nde.
    // Göreve etiket atamak görev formundan yapılır (GorevController).
    [Authorize(Roles = Roller.Yonetici)]
    public class EtiketController : Controller
    {
        private readonly EtiketServisi _etiketServisi;

        public EtiketController(EtiketServisi etiketServisi)
        {
            _etiketServisi = etiketServisi;
        }

        // GET: /Etiket
        public async Task<IActionResult> Index()
        {
            return View(await _etiketServisi.YonetimListesiAsync());
        }

        // GET: /Etiket/Create
        public IActionResult Create()
        {
            return View(new EtiketFormViewModel());
        }

        // POST: /Etiket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EtiketFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _etiketServisi.EkleAsync(model.Ad, model.Renk);

            if (!sonuc.BasariliMi)
            {
                ModelState.AddModelError(string.Empty, sonuc.Hata!);
                return View(model);
            }

            TempData["Mesaj"] = $"\"{sonuc.Deger!.Ad}\" etiketi eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Etiket/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var sonuc = await _etiketServisi.GetirAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            var etiket = sonuc.Deger!;
            return View(new EtiketFormViewModel { Id = etiket.Id, Ad = etiket.Ad, Renk = etiket.Renk });
        }

        // POST: /Etiket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EtiketFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var sonuc = await _etiketServisi.GuncelleAsync(id, model.Ad, model.Renk);

            if (sonuc.Durum == IslemDurumu.Bulunamadi)
            {
                return NotFound();
            }

            if (!sonuc.BasariliMi)
            {
                ModelState.AddModelError(string.Empty, sonuc.Hata!);
                return View(model);
            }

            TempData["Mesaj"] = "Etiket güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Etiket/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var sonuc = await _etiketServisi.GetirAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            return View(sonuc.Deger);
        }

        // POST: /Etiket/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sonuc = await _etiketServisi.SilAsync(id);

            if (!sonuc.BasariliMi)
            {
                return NotFound();
            }

            TempData["Mesaj"] = "Etiket silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
