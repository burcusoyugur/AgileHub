using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class SprintServisiTests
    {
        private static SprintServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Fact]
        public async Task Baslat_ProjedeAktifSprintVarken_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            t.SprintEkle(proje, SprintDurumu.Aktif, ad: "Aktif");
            var planlanan = t.SprintEkle(proje, SprintDurumu.Planlanıyor, ad: "Planlanan");

            var sonuc = await Servis(t).BaslatAsync(planlanan.Id, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Equal(SprintDurumu.Planlanıyor, t.Db.Sprintler.Single(s => s.Id == planlanan.Id).Durum);
        }

        [Fact]
        public async Task Baslat_BaskaProjedeAktifSprintVarken_Basarili()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje1 = t.ProjeEkle(sahip, "Bir");
            var proje2 = t.ProjeEkle(sahip, "Iki");
            t.SprintEkle(proje1, SprintDurumu.Aktif);
            var planlanan = t.SprintEkle(proje2, SprintDurumu.Planlanıyor);

            var sonuc = await Servis(t).BaslatAsync(planlanan.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(SprintDurumu.Aktif, t.Db.Sprintler.Single(s => s.Id == planlanan.Id).Durum);
        }

        [Fact]
        public async Task Baslat_PlanlananSprint_AktifOlur()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Planlanıyor);

            var sonuc = await Servis(t).BaslatAsync(sprint.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(SprintDurumu.Aktif, t.Db.Sprintler.Single(s => s.Id == sprint.Id).Durum);
        }

        [Theory]
        [InlineData(SprintDurumu.Aktif)]
        [InlineData(SprintDurumu.Tamamlandı)]
        [InlineData(SprintDurumu.İptalEdildi)]
        public async Task Baslat_PlanlanmayanSprint_GecersizDoner(SprintDurumu durum)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, durum);

            var sonuc = await Servis(t).BaslatAsync(sprint.Id, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Theory]
        [InlineData(SprintDurumu.Planlanıyor)]
        [InlineData(SprintDurumu.Tamamlandı)]
        [InlineData(SprintDurumu.İptalEdildi)]
        public async Task Tamamla_AktifOlmayanSprint_GecersizDoner(SprintDurumu durum)
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, durum);

            var sonuc = await Servis(t).TamamlaAsync(sprint.Id, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Equal(durum, t.Db.Sprintler.Single(s => s.Id == sprint.Id).Durum);
        }

        [Fact]
        public async Task Tamamla_AktifSprint_BitmeyenGorevleriBacklogaDonerir()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            var biten = t.GorevEkle(proje, durum: GorevDurumu.Bitti, sprint: sprint);
            var yapiliyor = t.GorevEkle(proje, durum: GorevDurumu.Yapiliyor, sprint: sprint);
            var yapilacak = t.GorevEkle(proje, durum: GorevDurumu.Yapilacak, sprint: sprint);

            var sonuc = await Servis(t).TamamlaAsync(sprint.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(2, sonuc.Deger);
            Assert.Equal(SprintDurumu.Tamamlandı, t.Db.Sprintler.Single(s => s.Id == sprint.Id).Durum);
            Assert.Equal(sprint.Id, t.Db.Gorevler.Single(g => g.Id == biten.Id).SprintId);
            Assert.Null(t.Db.Gorevler.Single(g => g.Id == yapiliyor.Id).SprintId);
            Assert.Null(t.Db.Gorevler.Single(g => g.Id == yapilacak.Id).SprintId);
        }

        [Fact]
        public async Task Baslat_UyeOlmayan_YetkisizDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var sprint = t.SprintEkle(proje);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).BaslatAsync(sprint.Id, yabanci.Id);

            Assert.Equal(IslemDurumu.Yetkisiz, sonuc.Durum);
        }

        [Fact]
        public async Task Baslat_OlmayanSprint_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            t.ProjeEkle(sahip);

            var sonuc = await Servis(t).BaslatAsync(9999, sahip.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task Olustur_BitisBaslangictanOnce_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Sprint 1", null, DateTime.Today, DateTime.Today.AddDays(-1), sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task Olustur_Gecerli_PlanlaniyorDurumundaBaslar()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).OlusturAsync(
                proje.Id, "Sprint 1", "Hedef", DateTime.Today, DateTime.Today.AddDays(14), sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(SprintDurumu.Planlanıyor, sonuc.Deger!.Durum);
        }

        [Fact]
        public async Task Sil_SprintiSilinceGorevlerBacklogaDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var sprint = t.SprintEkle(proje);
            var gorev = t.GorevEkle(proje, sprint: sprint);

            var sonuc = await Servis(t).SilAsync(sprint.Id, sahip.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Empty(t.Db.Sprintler);
            Assert.Null(t.Db.Gorevler.Single(g => g.Id == gorev.Id).SprintId);
        }
    }
}
