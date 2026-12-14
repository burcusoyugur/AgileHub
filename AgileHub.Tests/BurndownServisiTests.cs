using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class BurndownServisiTests
    {
        private static BurndownServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Fact]
        public async Task Getir_SprintinHerGunuIcinBirNoktaDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            // 10 günlük sprint (iki uç dahil)
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today.AddDays(-4), DateTime.Today.AddDays(5));

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(10, sonuc.Deger!.Noktalar.Count);
            Assert.Equal(sprint.BaslangicTarihi, sonuc.Deger.Noktalar.First().Gun);
            Assert.Equal(sprint.BitisTarihi, sonuc.Deger.Noktalar.Last().Gun);
        }

        [Fact]
        public async Task Getir_IdealCizgiToplamdanSifiraIner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(2));
            t.GorevEkle(proje, storyPoint: 8, sprint: sprint);
            t.GorevEkle(proje, storyPoint: 12, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            var noktalar = sonuc.Deger!.Noktalar;
            Assert.Equal(20, sonuc.Deger.ToplamStoryPoint);
            Assert.Equal(20, noktalar.First().Ideal);
            Assert.Equal(0, noktalar.Last().Ideal);
            Assert.Equal(new double[] { 20, 15, 10, 5, 0 }, noktalar.Select(n => n.Ideal));
        }

        [Fact]
        public async Task Getir_BugundenSonrakiGunlerdeKalanNullOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(2));
            t.GorevEkle(proje, storyPoint: 5, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            foreach (var nokta in sonuc.Deger!.Noktalar)
            {
                if (nokta.Gun <= DateTime.Today)
                {
                    Assert.NotNull(nokta.Kalan);
                }
                else
                {
                    Assert.Null(nokta.Kalan);
                }
            }
        }

        [Fact]
        public async Task Getir_PlanlananSprintteHepsiNullOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            // Başlangıç geçmişte olsa bile planlanan sprintte kalan hesaplanmaz.
            var sprint = t.SprintEkle(proje, SprintDurumu.Planlanıyor, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(2));
            t.GorevEkle(proje, storyPoint: 5, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.All(sonuc.Deger!.Noktalar, n => Assert.Null(n.Kalan));
        }

        [Fact]
        public async Task Getir_BitenGorevinTamamlandigiGundenItibarenKalanAzalir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today.AddDays(-3), DateTime.Today.AddDays(3));
            t.GorevEkle(proje, durum: GorevDurumu.Bitti, storyPoint: 3, sprint: sprint,
                tamamlanmaTarihi: DateTime.Today.AddDays(-1).AddHours(15));
            t.GorevEkle(proje, durum: GorevDurumu.Yapiliyor, storyPoint: 7, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            var kalanlar = sonuc.Deger!.Noktalar
                .Where(n => n.Gun <= DateTime.Today)
                .Select(n => n.Kalan)
                .ToList();
            // -3, -2 : 10 | -1, bugün : 7
            Assert.Equal(new int?[] { 10, 10, 7, 7 }, kalanlar);
        }

        [Fact]
        public async Task Getir_StoryPointsizGorevToplamaSifirOlarakGirer()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif, DateTime.Today, DateTime.Today.AddDays(1));
            t.GorevEkle(proje, storyPoint: null, sprint: sprint);
            t.GorevEkle(proje, storyPoint: 4, sprint: sprint);

            var sonuc = await Servis(t).GetirAsync(sprint.Id, sahip.Id);

            Assert.Equal(4, sonuc.Deger!.ToplamStoryPoint);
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
