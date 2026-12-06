using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers.Api
{
    // Görev yorumu uçları. Bir görevin yorumları /api/gorevler/{gorevId}/yorumlar altında,
    // tek yorum silme /api/yorumlar/{id} altındadır. Kurallar YorumServisi'nde (web'le ortak).
    [Route("api")]
    public class YorumlarApiController : ApiTemelController
    {
        private readonly YorumServisi _yorumServisi;

        public YorumlarApiController(YorumServisi yorumServisi)
        {
            _yorumServisi = yorumServisi;
        }

        /// <summary>Görevin yorumlarını eskiden yeniye listeler. Yalnızca projenin üyeleri görebilir.</summary>
        /// <param name="gorevId">Görev kimliği.</param>
        [HttpGet("gorevler/{gorevId:int}/yorumlar")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<YorumDto>>> Listele(int gorevId)
        {
            var sonuc = await _yorumServisi.GorevYorumlariniGetirAsync(gorevId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.Select(y => y.ToDto()).ToList();
        }

        /// <summary>Göreve giriş yapan kullanıcı adına yorum ekler.</summary>
        /// <param name="gorevId">Görev kimliği.</param>
        /// <param name="istek">Yorum metni; boş olamaz, en fazla 2000 karakter.</param>
        [HttpPost("gorevler/{gorevId:int}/yorumlar")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<YorumDto>> Ekle(int gorevId, [FromBody] YorumIstegi istek)
        {
            var sonuc = await _yorumServisi.EkleAsync(gorevId, istek.Metin, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            // Tek yorumu getiren uç yok; Location başlığı görevin yorum listesini gösterir.
            var dto = sonuc.Deger!.ToDto();
            return Created($"/api/gorevler/{gorevId}/yorumlar", dto);
        }

        /// <summary>Yorumu siler. Yorumu yalnızca yazan silebilir.</summary>
        /// <param name="id">Yorum kimliği.</param>
        [HttpDelete("yorumlar/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _yorumServisi.SilAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return NoContent();
        }
    }
}
