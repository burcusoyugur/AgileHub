using AgileHub.Models;

namespace AgileHub.Tests
{
    public class ProjeYetkiServisiTests
    {
        [Fact]
        public async Task UyeMi_ProjeUyesi_TrueDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            Assert.True(await t.Yetki.UyeMiAsync(proje.Id, sahip.Id));
        }

        [Fact]
        public async Task UyeMi_UyeOlmayan_FalseDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var yabanci = t.KullaniciEkle("Mehmet");

            Assert.False(await t.Yetki.UyeMiAsync(proje.Id, yabanci.Id));
        }

        [Fact]
        public async Task UyeMi_BaskaProjeninUyesi_FalseDoner()
        {
            using var t = new TestVeritabani();
            var ayse = t.KullaniciEkle("Ayse");
            var mehmet = t.KullaniciEkle("Mehmet");
            var proje1 = t.ProjeEkle(ayse, "Bir");
            t.ProjeEkle(mehmet, "Iki");

            Assert.False(await t.Yetki.UyeMiAsync(proje1.Id, mehmet.Id));
        }

        [Fact]
        public async Task YonetebilirMi_ProjeYoneticisi_TrueDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);

            Assert.True(await t.Yetki.YonetebilirMiAsync(proje.Id, sahip.Id));
        }

        [Fact]
        public async Task YonetebilirMi_SadeceUye_FalseDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var uye = t.KullaniciEkle("Mehmet");
            t.UyeEkle(proje, uye, ProjeRolu.Uye);

            Assert.False(await t.Yetki.YonetebilirMiAsync(proje.Id, uye.Id));
        }

        [Fact]
        public async Task RolGetir_UyeOlmayan_NullDoner()
        {
            using var t = new TestVeritabani();
            var proje = t.ProjeEkle(t.KullaniciEkle("Ayse"));
            var yabanci = t.KullaniciEkle("Mehmet");

            Assert.Null(await t.Yetki.RolGetirAsync(proje.Id, yabanci.Id));
        }

        [Fact]
        public async Task RolGetir_Uye_RolunuDoner()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var uye = t.KullaniciEkle("Mehmet");
            t.UyeEkle(proje, uye, ProjeRolu.Uye);

            Assert.Equal(ProjeRolu.Yonetici, await t.Yetki.RolGetirAsync(proje.Id, sahip.Id));
            Assert.Equal(ProjeRolu.Uye, await t.Yetki.RolGetirAsync(proje.Id, uye.Id));
        }

        [Fact]
        public async Task OlusturanMi_SahipTrue_DigerUyeFalse()
        {
            using var t = new TestVeritabani();
            var sahip = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(sahip);
            var uye = t.KullaniciEkle("Mehmet");
            t.UyeEkle(proje, uye);

            Assert.True(await t.Yetki.OlusturanMiAsync(proje.Id, sahip.Id));
            Assert.False(await t.Yetki.OlusturanMiAsync(proje.Id, uye.Id));
        }
    }
}
