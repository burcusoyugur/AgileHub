using AgileHub.Data;
using AgileHub.Models;
using AgileHub.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AgileHub.Tests
{
    // Her test kendi bellek içi SQLite veritabanını kurar; LocalDB gerekmez.
    // Bağlantı açık tutulur, kapanınca veritabanı da yok olur.
    public sealed class TestVeritabani : IDisposable
    {
        private readonly SqliteConnection _baglanti;

        public ApplicationDbContext Db { get; }

        public TestVeritabani()
        {
            _baglanti = new SqliteConnection("DataSource=:memory:");
            _baglanti.Open();

            var secenekler = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_baglanti)
                .Options;

            Db = new ApplicationDbContext(secenekler);
            Db.Database.EnsureCreated();
        }

        public ProjeYetkiServisi Yetki => new(Db);

        public ApplicationUser KullaniciEkle(string ad)
        {
            var kullanici = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = $"{ad.ToLowerInvariant()}@test.local",
                Email = $"{ad.ToLowerInvariant()}@test.local",
                Ad = ad,
                Soyad = "Test"
            };

            Db.Users.Add(kullanici);
            Db.SaveChanges();
            return kullanici;
        }

        // Sahip projeye otomatik olarak Yönetici üye olur.
        public Proje ProjeEkle(ApplicationUser sahip, string ad = "Proje")
        {
            var proje = new Proje { Ad = ad, OlusturanKullaniciId = sahip.Id };
            Db.Projeler.Add(proje);
            Db.SaveChanges();

            UyeEkle(proje, sahip, ProjeRolu.Yonetici);
            return proje;
        }

        public ProjeUyesi UyeEkle(Proje proje, ApplicationUser kullanici, ProjeRolu rol = ProjeRolu.Uye)
        {
            var uye = new ProjeUyesi { ProjeId = proje.Id, KullaniciId = kullanici.Id, Rol = rol };
            Db.ProjeUyeleri.Add(uye);
            Db.SaveChanges();
            return uye;
        }

        public Sprint SprintEkle(
            Proje proje,
            SprintDurumu durum = SprintDurumu.Planlanıyor,
            DateTime? baslangic = null,
            DateTime? bitis = null,
            string ad = "Sprint")
        {
            var baslangicGunu = (baslangic ?? DateTime.Today).Date;

            var sprint = new Sprint
            {
                ProjeId = proje.Id,
                Ad = ad,
                BaslangicTarihi = baslangicGunu,
                BitisTarihi = (bitis ?? baslangicGunu.AddDays(13)).Date,
                Durum = durum
            };

            Db.Sprintler.Add(sprint);
            Db.SaveChanges();
            return sprint;
        }

        public Gorev GorevEkle(
            Proje proje,
            string baslik = "Görev",
            GorevDurumu durum = GorevDurumu.Yapilacak,
            GorevOnceligi oncelik = GorevOnceligi.Orta,
            int? storyPoint = null,
            Sprint? sprint = null,
            ApplicationUser? atanan = null,
            DateTime? tamamlanmaTarihi = null,
            DateTime? olusturmaTarihi = null)
        {
            var gorev = new Gorev
            {
                ProjeId = proje.Id,
                Baslik = baslik,
                Durum = durum,
                Oncelik = oncelik,
                StoryPoint = storyPoint,
                SprintId = sprint?.Id,
                AtananKullaniciId = atanan?.Id,
                TamamlanmaTarihi = tamamlanmaTarihi,
                OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now
            };

            Db.Gorevler.Add(gorev);
            Db.SaveChanges();
            return gorev;
        }

        public void Dispose()
        {
            Db.Dispose();
            _baglanti.Dispose();
        }
    }
}
