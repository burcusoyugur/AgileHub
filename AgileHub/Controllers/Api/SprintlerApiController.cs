using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers.Api
{
    // Sprint uçları. Bir projenin sprintleri /api/projeler/{projeId}/sprintler altında,
    // tek sprint işlemleri /api/sprintler/{id} altındadır.
    [Route("api")]
    public class SprintlerApiController : ApiTemelController
    {
        private readonly SprintServisi _sprintServisi;
        private readonly BurndownServisi _burndownServisi;

        public SprintlerApiController(SprintServisi sprintServisi, BurndownServisi burndownServisi)
        {
            _sprintServisi = sprintServisi;
            _burndownServisi = burndownServisi;
        }

        /// <summary>Projenin sprintlerini listeler (başlangıç tarihi en yeni önce).</summary>
        [HttpGet("projeler/{projeId:int}/sprintler")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SprintDto>>> ProjeSprintleri(int projeId)
        {
            var sonuc = await _sprintServisi.ProjeSprintleriniGetirAsync(projeId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.Select(s => s.ToDto()).ToList();
        }

        /// <summary>Sprinti story point toplamlarıyla birlikte getirir.</summary>
        [HttpGet("sprintler/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SprintDto>> Getir(int id)
        {
            var sonuc = await _sprintServisi.GetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.ToDto();
        }

        /// <summary>Sprintteki görevleri listeler (önce en yüksek öncelik, aynı öncelikte en yeni).</summary>
        [HttpGet("sprintler/{id:int}/gorevler")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GorevDto>>> SprintGorevleri(int id)
        {
            // Servis sprinti görevleri ve atanan kişileriyle birlikte getirir.
            var sonuc = await _sprintServisi.GetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.Gorevler
                .OrderByDescending(g => g.Oncelik)
                .ThenByDescending(g => g.OlusturmaTarihi)
                .ThenByDescending(g => g.Id)
                .Select(g => g.ToDto())
                .ToList();
        }

        /// <summary>Sprintin burndown verisini getirir: başlangıçtan bitişe her gün için ideal ve kalan story point.</summary>
        /// <remarks>
        /// İdeal çizgi toplamdan 0'a doğrusal iner. `kalan`, o günün sonunda bitmemiş görevlerin story point toplamıdır;
        /// bugünden sonraki günlerde ve planlanan sprintte `null` döner.
        /// </remarks>
        /// <param name="id">Sprint kimliği.</param>
        [HttpGet("sprintler/{id:int}/burndown")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BurndownDto>> Burndown(int id)
        {
            var sonuc = await _burndownServisi.GetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.ToDto();
        }
    }
}
