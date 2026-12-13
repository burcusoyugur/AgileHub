using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers
{
    // Bütün projelerde bana atanmış görevler. Sorgular GorevlerimServisi'nde.
    [Authorize]
    public class GorevlerimController : Controller
    {
        private readonly GorevlerimServisi _gorevlerimServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public GorevlerimController(GorevlerimServisi gorevlerimServisi, UserManager<ApplicationUser> userManager)
        {
            _gorevlerimServisi = gorevlerimServisi;
            _userManager = userManager;
        }

        // GET: /Gorevlerim?durum=&projeId=&tumu=true
        // Filtreler adres çubuğunda kalır; durum seçilmezse açık görevler (tumu=true ile hepsi) gelir.
        // Bağlanamayan durum (ör. "Uydurma") null gelir ve varsayılan "Açık" görünüme düşer.
        public async Task<IActionResult> Index(GorevDurumu? durum, int? projeId, bool tumu = false)
        {
            var kullaniciId = _userManager.GetUserId(User)!;

            var projeler = await _gorevlerimServisi.ProjeleriGetirAsync(kullaniciId);

            // Üyesi olunmayan ya da olmayan proje seçilemez; filtre kaldırılır.
            if (projeId is int id && projeler.All(p => p.Id != id))
            {
                projeId = null;
            }

            var filtre = new GorevlerimFiltresi(durum, projeId, SadeceAcik: !tumu);

            var model = new GorevlerimViewModel
            {
                Durum = durum,
                ProjeId = projeId,
                Tumu = tumu && durum is null,
                Gorevler = await _gorevlerimServisi.GetirAsync(kullaniciId, filtre),
                Sayilar = await _gorevlerimServisi.SayilariGetirAsync(kullaniciId, projeId),
                Projeler = projeler
            };

            return View(model);
        }
    }
}
