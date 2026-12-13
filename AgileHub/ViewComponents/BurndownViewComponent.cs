using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.ViewComponents
{
    // Sprint detayındaki burndown kartı. Veriyi servisten kendisi alır; böylece sayfanın
    // controller'ı değişmeden tek satırla eklenir:
    // @await Component.InvokeAsync("Burndown", new { sprintId = Model.Id })
    // Sayfanın Scripts bölümüne chart.umd.min.js ve burndown.js eklenmelidir (bkz. _BurndownGrafigi).
    public class BurndownViewComponent : ViewComponent
    {
        private readonly BurndownServisi _burndownServisi;
        private readonly UserManager<ApplicationUser> _userManager;

        public BurndownViewComponent(BurndownServisi burndownServisi, UserManager<ApplicationUser> userManager)
        {
            _burndownServisi = burndownServisi;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(int sprintId)
        {
            var kullaniciId = _userManager.GetUserId(UserClaimsPrincipal) ?? string.Empty;
            var sonuc = await _burndownServisi.GetirAsync(sprintId, kullaniciId);

            // Sprint sayfası erişimi zaten denetliyor; buraya düşülürse kart boş kalır.
            if (!sonuc.BasariliMi)
            {
                return Content(string.Empty);
            }

            return View("~/Views/Shared/_BurndownGrafigi.cshtml", sonuc.Deger);
        }
    }
}
