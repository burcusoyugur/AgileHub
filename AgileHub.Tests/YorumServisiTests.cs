using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class YorumServisiTests
    {
        private static YorumServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Ekle_BosYorum_GecersizDoner(string? metin)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(sahip));

            var sonuc = await Servis(t).EkleAsync(gorev.Id, metin, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Empty(t.Db.Yorumlar);
        }

        [Fact]
        public async Task Ekle_SinirdanUzunYorum_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(sahip));
            var metin = new string('a', YorumServisi.MetinUzunlukSiniri + 1);

            var sonuc = await Servis(t).EkleAsync(gorev.Id, metin, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Empty(t.Db.Yorumlar);
        }

        [Fact]
        public async Task Ekle_TamSinirdakiYorum_Basarili()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(sahip));
            var metin = new string('a', YorumServisi.MetinUzunlukSiniri);

            var sonuc = await Servis(t).EkleAsync(gorev.Id, metin, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(2000, YorumServisi.MetinUzunlukSiniri);
            Assert.Single(t.Db.Yorumlar);
        }

        [Fact]
        public async Task Ekle_BasindaVeSonundakiBosluklarKirpilir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(sahip));

            var sonuc = await Servis(t).EkleAsync(gorev.Id, "  merhaba  ", sahip.Id);

            Assert.Equal("merhaba", sonuc.Deger!.Metin);
        }

        [Fact]
        public async Task Ekle_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var gorev = t.GorevEkle(t.ProjeEkle(t.KullaniciEkle("Ayse")));
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).EkleAsync(gorev.Id, "merhaba", yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Fact]
        public async Task Ekle_OlmayanGorev_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            t.ProjeEkle(sahip);

            var sonuc = await Servis(t).EkleAsync(9999, "merhaba", sahip.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task Sil_YorumuYazmayanKisi_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var yazan = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(yazan);
            var digerUye = t.KullaniciEkle("Mehmet");
            t.UyeEkle(proje, digerUye);
            var gorev = t.GorevEkle(proje);
            var yorum = (await Servis(t).EkleAsync(gorev.Id, "merhaba", yazan.Id)).Deger!;

            var sonuc = await Servis(t).SilAsync(yorum.Id, digerUye.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
            Assert.Single(t.Db.Yorumlar);
        }

        [Fact]
        public async Task Sil_YorumuYazan_SilerVeGorevIdDoner()
        {
            using var t = new TestVeritabani();
            var yazan = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(yazan));
            var yorum = (await Servis(t).EkleAsync(gorev.Id, "merhaba", yazan.Id)).Deger!;

            var sonuc = await Servis(t).SilAsync(yorum.Id, yazan.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(gorev.Id, sonuc.Deger);
            Assert.Empty(t.Db.Yorumlar);
        }

        [Fact]
        public async Task GorevYorumlariniGetir_EskidenYeniyeSiralar()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var gorev = t.GorevEkle(t.ProjeEkle(sahip));
            var servis = Servis(t);
            await servis.EkleAsync(gorev.Id, "birinci", sahip.Id);
            await servis.EkleAsync(gorev.Id, "ikinci", sahip.Id);

            var sonuc = await servis.GorevYorumlariniGetirAsync(gorev.Id, sahip.Id);

            Assert.Equal(new[] { "birinci", "ikinci" }, sonuc.Deger!.Select(y => y.Metin));
        }
    }
}
