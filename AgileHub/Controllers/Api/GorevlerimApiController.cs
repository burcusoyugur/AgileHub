using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers.Api
{
    // Giriş yapan kullanıcıya atanmış görevler, bütün projelerde tek liste (mobil "Görevlerim" ekranı).
    [Route("api/gorevlerim")]
    public class GorevlerimApiController : ApiTemelController
    {
        private readonly GorevlerimServisi _gorevlerimServisi;

        public GorevlerimApiController(GorevlerimServisi gorevlerimServisi)
        {
            _gorevlerimServisi = gorevlerimServisi;
        }

        /// <summary>Bana atanmış görevleri listeler; yalnızca üyesi olunan projelerdekiler gelir.
        /// Sıra: Yapiliyor → Test → Yapilacak → Bitti, sonra yüksek öncelik önce, sonra en eski önce.</summary>
        /// <param name="durum">Durum filtresi: Yapilacak, Yapiliyor, Test, Bitti. Verilirse sadeceAcik yok sayılır.</param>
        /// <param name="projeId">Yalnızca bu projedeki görevler.</param>
        /// <param name="sadeceAcik">true (varsayılan) ise biten görevler gelmez.</param>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<GorevDto>>> Listele(
            [FromQuery] string? durum = null,
            [FromQuery] int? projeId = null,
            [FromQuery] bool sadeceAcik = true)
        {
            if (!EnumCozumle<GorevDurumu>(durum, out var durumDegeri))
            {
                return HataSonucu(IslemDurumu.Gecersiz, "Geçersiz durum. Geçerli değerler: Yapilacak, Yapiliyor, Test, Bitti.");
            }

            var filtre = new GorevlerimFiltresi(durumDegeri, projeId, sadeceAcik);
            var gorevler = await _gorevlerimServisi.GetirAsync(KullaniciId, filtre);

            return gorevler.Select(g => g.ToDto()).ToList();
        }
    }
}
