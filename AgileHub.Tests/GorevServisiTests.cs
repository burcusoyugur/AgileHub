using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class GorevServisiTests
    {
        private static GorevServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Fact]
        public async Task Getir_UyeOlmayanKullanici_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var gorev = t.GorevEkle(proje);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).GetirAsync(gorev.Id, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Fact]
        public async Task Getir_OlmayanGorev_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            t.ProjeEkle(sahip);

            var sonuc = await Servis(t).GetirAsync(9999, sahip.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task Getir_ProjeUyesi_GoreviDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var gorev = t.GorevEkle(proje, "Giriş sayfası");

            var sonuc = await Servis(t).GetirAsync(gorev.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal("Giriş sayfası", sonuc.Deger!.Baslik);
        }

        [Fact]
        public async Task ProjeGorevleriniGetir_OlmayanProje_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");

            var sonuc = await Servis(t).ProjeGorevleriniGetirAsync(9999, sahip.Id, new GorevFiltresi());

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task ProjeGorevleriniGetir_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).ProjeGorevleriniGetirAsync(proje.Id, yabanci.Id, new GorevFiltresi());

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(101)]
        public async Task Olustur_StoryPointSinirDisinda_GecersizDoner(int storyPoint)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Görev", null, GorevOnceligi.Orta, storyPoint, null, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Equal("Story point 0 ile 100 arasında olmalıdır.", sonuc.Hata);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(100)]
        public async Task Olustur_StoryPointSinirDegerleri_Basarili(int storyPoint)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Görev", null, GorevOnceligi.Orta, storyPoint, null, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(storyPoint, sonuc.Deger!.StoryPoint);
        }

        [Fact]
        public async Task Olustur_BosBaslik_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "   ", null, GorevOnceligi.Orta, null, null, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task Olustur_ProjeUyesiOlmayaniAtama_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Görev", null, GorevOnceligi.Orta, null, yabanci.Id, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task Olustur_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Görev", null, GorevOnceligi.Orta, null, null, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Fact]
        public async Task Olustur_Gecerli_YapilacakDurumundaVeBacklogdaBaslar()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "  Görev  ", null, GorevOnceligi.Yuksek, 5, null, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal("Görev", sonuc.Deger!.Baslik);
            Assert.Equal(GorevDurumu.Yapilacak, sonuc.Deger.Durum);
            Assert.Null(sonuc.Deger.SprintId);
            Assert.Null(sonuc.Deger.TamamlanmaTarihi);
        }

        [Fact]
        public async Task DurumGuncelle_BittiyeGecince_TamamlanmaTarihiDolar()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var gorev = t.GorevEkle(proje, durum: GorevDurumu.Test);

            var onceki = DateTime.Now.AddSeconds(-1);
            var sonuc = await Servis(t).DurumGuncelleAsync(gorev.Id, GorevDurumu.Bitti, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.NotNull(sonuc.Deger!.TamamlanmaTarihi);
            Assert.True(sonuc.Deger.TamamlanmaTarihi >= onceki);
        }

        [Fact]
        public async Task DurumGuncelle_BittidenCikinca_TamamlanmaTarihiNullOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var gorev = t.GorevEkle(proje, durum: GorevDurumu.Bitti, tamamlanmaTarihi: DateTime.Now);

            var sonuc = await Servis(t).DurumGuncelleAsync(gorev.Id, GorevDurumu.Yapiliyor, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Null(sonuc.Deger!.TamamlanmaTarihi);
        }

        [Fact]
        public async Task DurumGuncelle_BittidenBitiye_TamamlanmaTarihiDegismez()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var eskiTarih = DateTime.Now.AddDays(-3);
            var gorev = t.GorevEkle(proje, durum: GorevDurumu.Bitti, tamamlanmaTarihi: eskiTarih);

            var sonuc = await Servis(t).DurumGuncelleAsync(gorev.Id, GorevDurumu.Bitti, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(eskiTarih, sonuc.Deger!.TamamlanmaTarihi);
        }

        [Fact]
        public async Task DurumGuncelle_TanimsizDurum_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var gorev = t.GorevEkle(proje);

            var sonuc = await Servis(t).DurumGuncelleAsync(gorev.Id, (GorevDurumu)99, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task DurumGuncelle_OlmayanGorev_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            t.ProjeEkle(sahip);

            var sonuc = await Servis(t).DurumGuncelleAsync(9999, GorevDurumu.Bitti, sahip.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task DurumGuncelle_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var gorev = t.GorevEkle(proje);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).DurumGuncelleAsync(gorev.Id, GorevDurumu.Bitti, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Fact]
        public async Task Guncelle_BittiyeAlinca_TamamlanmaTarihiDolar()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var gorev = t.GorevEkle(proje);

            var sonuc = await Servis(t).GuncelleAsync(
                gorev.Id, "Görev", null, GorevOnceligi.Orta, GorevDurumu.Bitti, 3, null, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.NotNull(t.Db.Gorevler.Single(g => g.Id == gorev.Id).TamamlanmaTarihi);
        }

        [Fact]
        public async Task Sil_UyeOlmayan_YetkisizDonerVeGorevSilinmez()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var gorev = t.GorevEkle(proje);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).SilAsync(gorev.Id, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
            Assert.Single(t.Db.Gorevler);
        }
    }
}
