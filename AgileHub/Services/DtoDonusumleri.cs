using AgileHub.Models;

namespace AgileHub.Services
{
    // Entity → API DTO dönüşümleri tek yerde. Mobil uygulama DTO alan adlarını birebir okur.
    // Kişi adları ve story point toplamları gezinme özelliklerinden hesaplanır;
    // sorguda ilgili Include yapılmazsa ad null, toplamlar 0 gelir.
    public static class DtoDonusumleri
    {
        private static string? AdSoyad(ApplicationUser? kullanici)
        {
            return kullanici is null ? null : $"{kullanici.Ad} {kullanici.Soyad}".Trim();
        }

        // Include: OlusturanKullanici
        public static ProjeDto ToDto(this Proje proje)
        {
            return new ProjeDto(
                proje.Id,
                proje.Ad,
                proje.Aciklama,
                proje.OlusturmaTarihi,
                proje.OlusturanKullaniciId,
                AdSoyad(proje.OlusturanKullanici));
        }

        // Include: Gorevler
        public static SprintDto ToDto(this Sprint sprint)
        {
            return new SprintDto(
                sprint.Id,
                sprint.ProjeId,
                sprint.Ad,
                sprint.Hedef,
                sprint.BaslangicTarihi,
                sprint.BitisTarihi,
                sprint.Durum,
                sprint.Gorevler.Sum(g => g.StoryPoint ?? 0),
                sprint.Gorevler.Where(g => g.Durum == GorevDurumu.Bitti).Sum(g => g.StoryPoint ?? 0));
        }

        // Include: AtananKullanici
        public static GorevDto ToDto(this Gorev gorev)
        {
            return new GorevDto(
                gorev.Id,
                gorev.ProjeId,
                gorev.SprintId,
                gorev.Baslik,
                gorev.Aciklama,
                gorev.Durum,
                gorev.Oncelik,
                gorev.StoryPoint,
                gorev.AtananKullaniciId,
                AdSoyad(gorev.AtananKullanici),
                gorev.OlusturmaTarihi);
        }

        // Include: YazanKullanici
        public static YorumDto ToDto(this Yorum yorum)
        {
            return new YorumDto(
                yorum.Id,
                yorum.GorevId,
                yorum.YazanKullaniciId,
                AdSoyad(yorum.YazanKullanici) ?? string.Empty,
                yorum.Metin,
                yorum.OlusturmaTarihi);
        }

        // Include: Kullanici
        public static ProjeUyeDto ToDto(this ProjeUyesi uye)
        {
            var kullanici = uye.Kullanici;
            return new ProjeUyeDto(
                uye.KullaniciId,
                kullanici?.Email ?? string.Empty,
                kullanici?.Ad ?? string.Empty,
                kullanici?.Soyad ?? string.Empty,
                uye.Rol);
        }

        // Sprint adı, durumu ve tarihleri DTO'da yok; mobil onları GET /api/sprintler/{id}'den alır.
        public static BurndownDto ToDto(this BurndownVerisi veri)
        {
            return new BurndownDto(
                veri.SprintId,
                veri.ToplamStoryPoint,
                veri.Noktalar.Select(n => new BurndownNoktasiDto(n.Gun, n.Ideal, n.Kalan)).ToList());
        }

        // BitmeyenGorevler ve Burndown API'ye alınmaz; mobil onları ayrı uçlardan okur.
        public static SprintOzetiDto ToDto(this SprintOzeti ozet)
        {
            return new SprintOzetiDto(
                ozet.SprintId,
                ozet.Ad,
                ozet.Durum,
                ozet.BaslangicTarihi,
                ozet.BitisTarihi,
                ozet.ToplamGun,
                ozet.KalanGun,
                ozet.ToplamGorev,
                ozet.BitenGorev,
                ozet.ToplamStoryPoint,
                ozet.TamamlananStoryPoint,
                ozet.IlerlemeYuzdesi,
                ozet.DurumDagilimi.Select(d => new DurumDagilimiDto(d.Durum, d.GorevSayisi, d.StoryPoint)).ToList(),
                ozet.KisiDagilimi.Select(k => new KisiDagilimiDto(
                    k.KullaniciId, k.AdSoyad, k.GorevSayisi, k.StoryPoint, k.TamamlananStoryPoint)).ToList());
        }
    }
}
