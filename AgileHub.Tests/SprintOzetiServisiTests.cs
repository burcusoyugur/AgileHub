using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class SprintOzetiServisiTests
    {
        private static SprintOzetiServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Fact]
        public async Task Getir_IlerlemeYuzdesiStoryPointeGoreHesaplanir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            // Görev sayısına göre %50, story point'e göre %75 olmalı.
            t.GorevEkle(proje, durum: GorevDurumu.Bitti, storyPoint: 6, sprint: sprint);
            t.GorevEkle(proje, durum: GorevDurumu.Yapilacak, storyPoint: 2, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(75, sonuc.Deger!.IlerlemeYuzdesi);
            Assert.Equal(8, sonuc.Deger.ToplamStoryPoint);
            Assert.Equal(6, sonuc.Deger.TamamlananStoryPoint);
            Assert.Equal(2, sonuc.Deger.ToplamGorev);
            Assert.Equal(1, sonuc.Deger.BitenGorev);
        }

        [Fact]
        public async Task Getir_YuzdeAsagiYuvarlanir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, durum: GorevDurumu.Bitti, storyPoint: 1, sprint: sprint);
            t.GorevEkle(proje, durum: GorevDurumu.Yapilacak, storyPoint: 2, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(33, sonuc.Deger!.IlerlemeYuzdesi);
        }

        [Fact]
        public async Task Getir_ToplamStoryPointSifirkenYuzdeSifirOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, durum: GorevDurumu.Bitti, storyPoint: null, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(0, sonuc.Deger!.ToplamStoryPoint);
            Assert.Equal(0, sonuc.Deger.IlerlemeYuzdesi);
        }

        [Fact]
        public async Task Getir_GorevsizSprintteYuzdeSifirOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(0, sonuc.Deger!.IlerlemeYuzdesi);
            Assert.Equal(0, sonuc.Deger.ToplamGorev);
        }

        [Fact]
        public async Task Getir_DurumDagilimiDortDurumuDaIcerir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, durum: GorevDurumu.Yapiliyor, storyPoint: 3, sprint: sprint);
            t.GorevEkle(proje, durum: GorevDurumu.Yapiliyor, storyPoint: 2, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            var dagilim = sonuc.Deger!.DurumDagilimi;
            Assert.Equal(4, dagilim.Count);
            Assert.Equal(Enum.GetValues<GorevDurumu>(), dagilim.Select(d => d.Durum));
            var yapiliyor = dagilim.Single(d => d.Durum == GorevDurumu.Yapiliyor);
            Assert.Equal(2, yapiliyor.GorevSayisi);
            Assert.Equal(5, yapiliyor.StoryPoint);
            Assert.Equal(0, dagilim.Single(d => d.Durum == GorevDurumu.Bitti).GorevSayisi);
        }

        [Fact]
        public async Task Getir_BitmeyenGorevlerOncelikSirasiylaGelirVeBitenleriIcermez()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, "Düşük", oncelik: GorevOnceligi.Dusuk, sprint: sprint);
            t.GorevEkle(proje, "Kritik", oncelik: GorevOnceligi.Kritik, sprint: sprint);
            t.GorevEkle(proje, "Biten", GorevDurumu.Bitti, GorevOnceligi.Kritik, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(new[] { "Kritik", "Düşük" }, sonuc.Deger!.BitmeyenGorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_AtanmamisGorevlerTekSatirdaToplanir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, storyPoint: 2, sprint: sprint);
            t.GorevEkle(proje, storyPoint: 3, sprint: sprint);
            t.GorevEkle(proje, storyPoint: 10, sprint: sprint, atanan: sahip);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            var kisiler = sonuc.Deger!.KisiDagilimi;
            Assert.Equal(2, kisiler.Count);
            Assert.Equal(sahip.Id, kisiler[0].KullaniciId);
            Assert.Null(kisiler[1].KullaniciId);
            Assert.Equal("Atanmamış", kisiler[1].AdSoyad);
            Assert.Equal(2, kisiler[1].GorevSayisi);
            Assert.Equal(5, kisiler[1].StoryPoint);
        }

        [Theory]
        [InlineData(SprintDurumu.Tamamlandı)]
        [InlineData(SprintDurumu.İptalEdildi)]
        public async Task Getir_BitmisSprintteKalanGunSifirOlur(SprintDurumu durum)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, durum, DateTime.Today, DateTime.Today.AddDays(10));

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(0, sonuc.Deger!.KalanGun);
        }

        [Fact]
        public async Task Getir_AktifSprintteKalanGunBitiseKadarOlan_GundurDonerir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today.AddDays(-4), DateTime.Today.AddDays(6));

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(6, sonuc.Deger!.KalanGun);
            Assert.Equal(10, sonuc.Deger.ToplamGun);
        }

        [Fact]
        public async Task Getir_OlmayanSprint_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            t.ProjeEkle(sahip);

            var sonuc = await Servis(t).GetirAsync(9999, sahip.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task Getir_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).GetirAsync(sprint.Id, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }
    }
}
