using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class ProjeYonetimServisiTests
    {
        private static ProjeYonetimServisi Servis(TestVeritabani t) => new(t.Db);

        [Fact]
        public async Task SahipligiDevret_UyeOlmayanaDevir_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var yabanci = t.KullaniciEkle("Mehmet");

            var sonuc = await Servis(t).SahipligiDevretAsync(proje.Id, yabanci.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
            Assert.Equal(sahip.Id, t.Db.Projeler.Single(p => p.Id == proje.Id).OlusturanKullaniciId);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task SahipligiDevret_BosKullanici_GecersizDoner(string? yeniSahipId)
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));

            var sonuc = await Servis(t).SahipligiDevretAsync(proje.Id, yeniSahipId);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task SahipligiDevret_UyeyeDevir_YeniSahipYoneticiOlur()
        {
            using var t = new TestVeritabani();
            var eskiSahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(eskiSahip);
            var uye = t.KullaniciEkle("Mehmet");
            t.UyeEkle(proje, uye, ProjeRolu.Uye);

            var sonuc = await Servis(t).SahipligiDevretAsync(proje.Id, uye.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal(uye.Id, t.Db.Projeler.Single(p => p.Id == proje.Id).OlusturanKullaniciId);
            Assert.Equal(ProjeRolu.Yonetici, await t.Yetki.RolGetirAsync(proje.Id, uye.Id));
            // Eski sahip projede kalır.
            Assert.True(await t.Yetki.UyeMiAsync(proje.Id, eskiSahip.Id));
        }

        [Fact]
        public async Task SahipligiDevret_ZatenSahipOlana_GecersizDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            var sonuc = await Servis(t).SahipligiDevretAsync(proje.Id, sahip.Id);

            Assert.Equal(IslemDurumu.Gecersiz, sonuc.Durum);
        }

        [Fact]
        public async Task SahipligiDevret_OlmayanProje_BulunamadiDoner()
        {
            using var t = new TestVeritabani();
            var kullanici = t.KullaniciEkle("Ayse");

            var sonuc = await Servis(t).SahipligiDevretAsync(9999, kullanici.Id);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }

        [Fact]
        public async Task Sil_ProjeyiSilinceGorevSprintVeUyelikKalmaz()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip, "Silinecek");
            var sprint = t.SprintEkle(proje, SprintDurumu.Aktif);
            t.GorevEkle(proje, sprint: sprint);
            t.GorevEkle(proje);
            // Başka bir proje etkilenmemeli.
            var diger = t.ProjeEkle(sahip, "Kalacak");
            t.GorevEkle(diger);

            var sonuc = await Servis(t).SilAsync(proje.Id);

            Assert.True(sonuc.BasariliMi);
            Assert.Equal("Silinecek", sonuc.Deger);
            Assert.DoesNotContain(t.Db.Projeler, p => p.Id == proje.Id);
            Assert.Empty(t.Db.Sprintler);
            Assert.Equal(diger.Id, Assert.Single(t.Db.Gorevler).ProjeId);
            Assert.DoesNotContain(t.Db.ProjeUyeleri, u => u.ProjeId == proje.Id);
            Assert.Contains(t.Db.Projeler, p => p.Id == diger.Id);
        }

        [Fact]
        public async Task Sil_OlmayanProje_BulunamadiDoner()
        {
            using var t = new TestVeritabani();

            var sonuc = await Servis(t).SilAsync(9999);

            Assert.Equal(IslemDurumu.Bulunamadi, sonuc.Durum);
        }
    }
}
