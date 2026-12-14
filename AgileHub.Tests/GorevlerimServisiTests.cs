using AgileHub.Models;
using AgileHub.Services;

namespace AgileHub.Tests
{
    public class GorevlerimServisiTests
    {
        private static GorevlerimServisi Servis(TestVeritabani t) => new(t.Db, t.Yetki);

        [Fact]
        public async Task Getir_YalnizcaBanaAtananGorevleriDoner()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var baskasi = t.KullaniciEkle("Mehmet");
            var proje = t.ProjeEkle(ben);
            t.UyeEkle(proje, baskasi);
            t.GorevEkle(proje, "Benim", atanan: ben);
            t.GorevEkle(proje, "Başkasının", atanan: baskasi);
            t.GorevEkle(proje, "Atanmamış");

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi());

            Assert.Equal(new[] { "Benim" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_UyesiOlmadigimProjedekiGorevGelmez()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var sahip = t.KullaniciEkle("Mehmet");
            var uyeOlunanProje = t.ProjeEkle(ben, "Üyesi olduğum");
            var yabanciProje = t.ProjeEkle(sahip, "Üyesi olmadığım");
            t.GorevEkle(uyeOlunanProje, "Görünür", atanan: ben);
            // Üyelikten çıkarılmış ya da hiç eklenmemiş birine atanmış görev.
            t.GorevEkle(yabanciProje, "Görünmez", atanan: ben);

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi());

            Assert.Equal(new[] { "Görünür" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_SiraYapiliyorTestYapilacakBitti()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(ben);
            t.GorevEkle(proje, "bitti", GorevDurumu.Bitti, atanan: ben);
            t.GorevEkle(proje, "yapilacak", GorevDurumu.Yapilacak, atanan: ben);
            t.GorevEkle(proje, "test", GorevDurumu.Test, atanan: ben);
            t.GorevEkle(proje, "yapiliyor", GorevDurumu.Yapiliyor, atanan: ben);

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi(SadeceAcik: false));

            Assert.Equal(
                new[] { "yapiliyor", "test", "yapilacak", "bitti" },
                gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_AyniDurumdaYuksekOncelikOnceGelir()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(ben);
            t.GorevEkle(proje, "düşük", oncelik: GorevOnceligi.Dusuk, atanan: ben);
            t.GorevEkle(proje, "kritik", oncelik: GorevOnceligi.Kritik, atanan: ben);
            t.GorevEkle(proje, "orta", oncelik: GorevOnceligi.Orta, atanan: ben);

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi());

            Assert.Equal(new[] { "kritik", "orta", "düşük" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_VarsayilanFiltredeBitenGorevlerGelmez()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(ben);
            t.GorevEkle(proje, "açık", GorevDurumu.Yapiliyor, atanan: ben);
            t.GorevEkle(proje, "biten", GorevDurumu.Bitti, atanan: ben);

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi());

            Assert.Equal(new[] { "açık" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_DurumVerilinceSadeceAcikYokSayilir()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(ben);
            t.GorevEkle(proje, "açık", GorevDurumu.Yapiliyor, atanan: ben);
            t.GorevEkle(proje, "biten", GorevDurumu.Bitti, atanan: ben);

            // SadeceAcik varsayılan olarak true; Durum verildiği için biten görevler yine de gelir.
            var gorevler = await Servis(t).GetirAsync(
                ben.Id, new GorevlerimFiltresi(Durum: GorevDurumu.Bitti, SadeceAcik: true));

            Assert.Equal(new[] { "biten" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task Getir_ProjeFiltresiSadeceOProjeninGorevleriniDoner()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje1 = t.ProjeEkle(ben, "Bir");
            var proje2 = t.ProjeEkle(ben, "İki");
            t.GorevEkle(proje1, "bir-görev", atanan: ben);
            t.GorevEkle(proje2, "iki-görev", atanan: ben);

            var gorevler = await Servis(t).GetirAsync(ben.Id, new GorevlerimFiltresi(ProjeId: proje2.Id));

            Assert.Equal(new[] { "iki-görev" }, gorevler.Select(g => g.Baslik));
        }

        [Fact]
        public async Task SayilariGetir_GorevsizDurumlarSifirlaGelir()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var proje = t.ProjeEkle(ben);
            t.GorevEkle(proje, durum: GorevDurumu.Test, atanan: ben);
            t.GorevEkle(proje, durum: GorevDurumu.Test, atanan: ben);

            var sayilar = await Servis(t).SayilariGetirAsync(ben.Id);

            Assert.Equal(4, sayilar.Count);
            Assert.Equal(2, sayilar[GorevDurumu.Test]);
            Assert.Equal(0, sayilar[GorevDurumu.Yapilacak]);
            Assert.Equal(0, sayilar[GorevDurumu.Yapiliyor]);
            Assert.Equal(0, sayilar[GorevDurumu.Bitti]);
        }

        [Fact]
        public async Task Projeleri_Getir_YalnizcaUyesiOlunanProjeleriAdaGoreDoner()
        {
            using var t = new TestVeritabani();
            var ben = t.KullaniciEkle("Ayse");
            var baskasi = t.KullaniciEkle("Mehmet");
            t.ProjeEkle(ben, "Zeta");
            t.ProjeEkle(ben, "Alfa");
            t.ProjeEkle(baskasi, "Yabancı");

            var projeler = await Servis(t).ProjeleriGetirAsync(ben.Id);

            Assert.Equal(new[] { "Alfa", "Zeta" }, projeler.Select(p => p.Ad));
        }
    }
}
