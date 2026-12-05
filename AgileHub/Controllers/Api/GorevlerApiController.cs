using AgileHub.Models;
using AgileHub.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgileHub.Controllers.Api
{
    // Görev uçları. Bir projenin görevleri /api/projeler/{projeId}/gorevler altında,
    // tek görev işlemleri /api/gorevler/{id} altındadır.
    [Route("api")]
    public class GorevlerApiController : ApiTemelController
    {
        private readonly GorevServisi _gorevServisi;
        private readonly SprintAtamaServisi _sprintAtamaServisi;

        public GorevlerApiController(GorevServisi gorevServisi, SprintAtamaServisi sprintAtamaServisi)
        {
            _gorevServisi = gorevServisi;
            _sprintAtamaServisi = sprintAtamaServisi;
        }

        /// <summary>Projenin görevlerini listeler (önce en yüksek öncelik, aynı öncelikte en yeni).
        /// Filtrelerin hepsi isteğe bağlıdır ve birlikte (VE) uygulanır; parametresiz çağrı projenin bütün görevlerini döndürür.</summary>
        /// <param name="projeId">Proje kimliği.</param>
        /// <param name="arama">Başlıkta veya açıklamada geçen metin (baştaki/sondaki boşluklar yok sayılır).</param>
        /// <param name="durum">Durum filtresi: Yapilacak, Yapiliyor, Test, Bitti.</param>
        /// <param name="oncelik">Öncelik filtresi: Dusuk, Orta, Yuksek, Kritik.</param>
        /// <param name="etiketId">Yalnızca bu etiketi taşıyan görevler.</param>
        /// <param name="atananKullaniciId">Atanan kişi filtresi.</param>
        /// <param name="sadeceBacklog">true ise yalnızca sprinte atanmamış görevler gelir.</param>
        [HttpGet("projeler/{projeId:int}/gorevler")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GorevDto>>> ProjeGorevleri(
            int projeId,
            [FromQuery] string? arama = null,
            [FromQuery] string? durum = null,
            [FromQuery] string? oncelik = null,
            [FromQuery] int? etiketId = null,
            [FromQuery] string? atananKullaniciId = null,
            [FromQuery] bool sadeceBacklog = false)
        {
            // Enum'lar metin olarak alınır ki geçersiz değerde Türkçe mesaj dönebilelim
            // (otomatik model doğrulaması İngilizce mesaj veriyordu).
            if (!EnumCozumle<GorevDurumu>(durum, out var durumDegeri))
            {
                return HataSonucu(IslemDurumu.Gecersiz, "Geçersiz durum. Geçerli değerler: Yapilacak, Yapiliyor, Test, Bitti.");
            }

            if (!EnumCozumle<GorevOnceligi>(oncelik, out var oncelikDegeri))
            {
                return HataSonucu(IslemDurumu.Gecersiz, "Geçersiz öncelik. Geçerli değerler: Dusuk, Orta, Yuksek, Kritik.");
            }

            var filtre = new GorevFiltresi(arama, durumDegeri, oncelikDegeri, etiketId, atananKullaniciId, sadeceBacklog);
            var sonuc = await _gorevServisi.ProjeGorevleriniGetirAsync(projeId, KullaniciId, filtre);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.Select(g => g.ToDto()).ToList();

            // Boş değer filtre yok demektir; ad (büyük/küçük harf farketmez) veya tanımlı sayı kabul edilir.
            static bool EnumCozumle<T>(string? metin, out T? deger) where T : struct, Enum
            {
                deger = null;

                if (string.IsNullOrWhiteSpace(metin))
                {
                    return true;
                }

                if (Enum.TryParse<T>(metin.Trim(), ignoreCase: true, out var sonucDeger) && Enum.IsDefined(sonucDeger))
                {
                    deger = sonucDeger;
                    return true;
                }

                return false;
            }
        }

        /// <summary>Görevi getirir. Yalnızca projenin üyeleri görebilir.</summary>
        // Route adı, yeni görev oluşturulunca Location başlığı için kullanılır.
        [HttpGet("gorevler/{id:int}", Name = "GorevGetir")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GorevDto>> Getir(int id)
        {
            var sonuc = await _gorevServisi.GetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.ToDto();
        }
    

        /// <summary>Projeye yeni görev ekler; görev her zaman backlog'da başlar.</summary>
        /// <param name="projeId">Görevin ekleneceği proje kimliği.</param>
        /// <param name="istek">Yeni görevin bilgileri.</param>
        [HttpPost("projeler/{projeId:int}/gorevler")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GorevDto>> Olustur(int projeId, [FromBody] GorevOlusturIstegi istek)
        {
            var sonuc = await _gorevServisi.OlusturAsync(
                projeId, istek.Baslik, istek.Aciklama, istek.Oncelik,
                istek.StoryPoint, istek.AtananKullaniciId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            // Oluşan entity'de atanan kişi yüklü değil; DTO'da adı dolu olsun diye yeniden okunur.
            var olusan = await _gorevServisi.GetirAsync(sonuc.Deger!.Id, KullaniciId);

            if (!olusan.BasariliMi)
            {
                return HataSonucu(olusan);
            }

            var dto = olusan.Deger!.ToDto();
            return CreatedAtRoute("GorevGetir", new { id = dto.Id }, dto);
        }
    

        /// <summary>Görevin bilgilerini günceller; sprinti değiştirmez.</summary>
        /// <param name="id">Görev kimliği.</param>
        /// <param name="istek">Görevin yeni bilgileri.</param>
        [HttpPut("gorevler/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GorevDto>> Guncelle(int id, [FromBody] GorevGuncelleIstegi istek)
        {
            var sonuc = await _gorevServisi.GuncelleAsync(
                id, istek.Baslik, istek.Aciklama, istek.Oncelik, istek.Durum,
                istek.StoryPoint, istek.AtananKullaniciId, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return await GuncelGorevAsync(id);
        }
    

        /// <summary>Görevi siler.</summary>
        /// <param name="id">Görev kimliği.</param>
        [HttpDelete("gorevler/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Sil(int id)
        {
            var sonuc = await _gorevServisi.SilAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return NoContent();
        }
    

        // Yazma işleminden sonra güncel görevi (atanan kişi dahil) okuyup DTO olarak döndürür.
        private async Task<ActionResult<GorevDto>> GuncelGorevAsync(int id)
        {
            var sonuc = await _gorevServisi.GetirAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.ToDto();
        }
    

        /// <summary>Görevi sprinte atar; SprintId null ise görevi backlog'a alır.</summary>
        /// <param name="id">Görev kimliği.</param>
        /// <param name="istek">Hedef sprint; null ise backlog.</param>
        [HttpPatch("gorevler/{id:int}/sprint")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GorevDto>> SprinteAta(int id, [FromBody] GorevSprintIstegi istek)
        {
            var sonuc = istek.SprintId is int sprintId
                ? await _sprintAtamaServisi.SpriteAtaAsync(id, sprintId, KullaniciId)
                : await _sprintAtamaServisi.SprinttenCikarAsync(id, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return await GuncelGorevAsync(id);
        }

        /// <summary>Görevin durumunu değiştirir (Yapilacak, Yapiliyor, Test, Bitti).</summary>
        /// <param name="id">Görev kimliği.</param>
        /// <param name="istek">Yeni durum, enum adıyla (ör. "Yapiliyor").</param>
        [HttpPatch("gorevler/{id:int}/durum")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GorevDto>> DurumGuncelle(int id, [FromBody] GorevDurumIstegi istek)
        {
            var sonuc = await _gorevServisi.DurumGuncelleAsync(id, istek.Durum!.Value, KullaniciId);

            if (!sonuc.BasariliMi)
            {
                return HataSonucu(sonuc);
            }

            return sonuc.Deger!.ToDto();
        }
    }
}
