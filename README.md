# AgileHub

Yazılım ekiplerinin projelerini çevik (Agile / Scrum) yöntemle planlayıp takip edebilmesi için geliştirilen web tabanlı proje yönetim portalı. Ekipler projelerini, sprintlerini ve görevlerini tek yerden yönetir; görevler Kanban panosunda takip edilir.

BLM4581 Ağ Tabanlı Teknolojiler ve Uygulamaları dersi dönem projesidir (2026–2027 Güz). Aynı API'yi kullanan Flutter mobil uygulaması ayrı depodadır: [burcusoyugur/AgileHub-Mobil](https://github.com/burcusoyugur/AgileHub-Mobil).

| Ana sayfa | Kanban panosu | Sprint özeti ve burndown |
| --- | --- | --- |
| ![Ana sayfa](docs/ekran/ana-sayfa.png) | ![Kanban panosu](docs/ekran/kanban.png) | ![Sprint özeti](docs/ekran/sprint-ozeti.png) |
| **Görevlerim** | **Yönetici paneli** | **Telefon görünümü (360 px)** |
| ![Görevlerim](docs/ekran/gorevlerim.png) | ![Yönetici paneli](docs/ekran/yonetim-projeler.png) | ![Telefonda Kanban](docs/ekran/telefon-kanban.png) |

## Özellikler

1. **Kayıt ve giriş:** e-posta ve şifreyle hesap açma, giriş, çıkış. Hata mesajları Türkçe.
2. **Projeler ve üyeler:** proje oluşturma, düzenleme, silme; e-postayla üye ekleme, üyeyi çıkarma, proje rolü verme.
3. **Backlog:** öncelik, story point (0–100), sorumlu kişi ve etiketle görev ekleme, düzenleme, silme.
4. **Sprintler:** başlangıç–bitiş tarihli sprint oluşturma, başlatma, tamamlama. Sprint planlamada görevleri backlog'dan sprinte alma, sprintten çıkarma. Tamamlanan sprintin bitmeyen görevleri backlog'a döner.
5. **Kanban panosu:** Yapılacak – Yapılıyor – Test – Bitti sütunları; görevler ◀ ▶ düğmeleriyle taşınır.
6. **Görev detayı, yorumlar ve etiketler:** görevin bütün bilgileri, yorum yazma ve silme, etiket atama.
7. **Arama ve filtre:** backlog'da başlıkta arama, öncelik ve etikete göre filtre.
8. **Sprint özeti ve burndown grafiği:** story point'e göre ilerleme, duruma ve kişiye göre dağılım, bitmeyen işler, günlük kalan iş grafiği (Chart.js).
9. **Görevlerim:** bana atanan görevler, bütün projelerden tek listede.
10. **Yönetici paneli:** kullanıcılar (arama, rol değiştirme, kilitleme), projeler (arama, sahipliği devretme, silme), etiketler.
11. **Web API:** görevler için CRUD ve mobilin kullandığı bütün uçlar; JWT ile giriş, Swagger ile test.
12. **Mobil uyum:** 360 px telefondan masaüstüne kadar bütün sayfalar; dar ekranda tablolar kart görünümüne geçer.

## Roller

Sistemde iki seviye rol vardır. **Site rolü** (`Yonetici` / `Kullanici`) bütün siteyi, **proje rolü** (`Yonetici` / `Uye`) yalnızca o projeyi kapsar. Projeyi oluşturan kişi o projenin yöneticisi olur.

| İşlem | Site yöneticisi | Proje yöneticisi | Proje üyesi |
| --- | --- | --- | --- |
| Proje oluşturma | ✅ | ✅ | ✅ |
| Projeyi görme, görev / sprint / yorum işleri | Üyesi olduğu projelerde | ✅ | ✅ |
| Proje ayarlarını düzenleme, üye ekleme / çıkarma, proje rolü verme | Üyesi olduğu projelerde | ✅ | ❌ |
| Projeyi silme | Yönetici panelinden, bütün projeler | Yalnızca projeyi oluşturan | ❌ |
| Yorumu silme | Yalnızca kendi yorumu | Yalnızca kendi yorumu | Yalnızca kendi yorumu |
| Yönetici paneli: kullanıcılar, roller, kilitleme | ✅ | ❌ | ❌ |
| Yönetici paneli: bütün projeler, sahiplik devri | ✅ | ❌ | ❌ |
| Etiketleri yönetme (ekle / düzenle / sil) | ✅ | ❌ | ❌ |
| Göreve etiket atama | Üyesi olduğu projelerde | ✅ | ✅ |

Yönetici kendi rolünü kaldıramaz ve kendini kilitleyemez; sitede en az bir yönetici kalır. Üye olunmayan projeye erişmeye çalışınca web'de "Erişim yok" sayfası, API'de `403` döner.

## Ekip ve haftalar

| Ad Soyad | GitHub |
| --- | --- |
| Gözde Sarı | [@gozdesari](https://github.com/gozdesari) |
| Şahyan Burcu Soyuğur | [@burcusoyugur](https://github.com/burcusoyugur) |
| Esra Meriç Topaktaş | [@esrameric](https://github.com/esrameric) |
| Erkim Berk Ünsal | [@erkimberk](https://github.com/erkimberk) |

| Hafta | Tarih | Lider | İş ve yapan |
| --- | --- | --- | --- |
| 1 | 21–25 Eki | Gözde | Proje kurulumu, veritabanı modelleri, ilk migration (hep birlikte) |
| 2 | 26 Eki – 1 Kas | Gözde | Giriş/kayıt (Burcu), roller (Gözde), proje işlemleri (Esra), üye ekleme (Erkim) |
| 3 | 2–8 Kas | Esra | Görev işlemleri (Esra), sprint işlemleri (Erkim), sprinte atama (Gözde), ana sayfa (Burcu) |
| 4 | 16–22 Kas | Esra | API listeleme (Erkim), API ekleme/güncelleme/silme (Gözde), Swagger testleri (Burcu), demo verisi (Esra); 1. gösterim |
| 5 | 23–29 Kas | Burcu | Kanban panosu (Gözde), durum güncelleme (Esra), görev detayı (Burcu), yorumlar (Erkim) |
| 6 | 30 Kas – 6 Ara | Burcu | Etiketler (Burcu), arama/filtre (Erkim), kullanıcı ve rol yönetimi (Esra), proje erişim yetkileri (Gözde) |
| 7 | 7–13 Ara | Erkim | Proje yönetimi (Esra), burndown grafiği (Burcu), sprint özeti (Gözde), Görevlerim (Erkim) |
| 8 | 14–20 Ara | Erkim | Mobil uyum (Burcu), doğrulamalar (Esra), testler (Gözde), README (Erkim) |
| 9 | 21–23 Ara | Erkim | 2. gösterim (23 Aralık), son düzeltmeler (hep birlikte) |

9–15 Kasım vize haftası plana dahil değildir.

## Kullanılan teknolojiler

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core (Code First, migration)
- Microsoft SQL Server (geliştirmede LocalDB)
- ASP.NET Core Identity (giriş ve roller)
- Swagger (Web API testi)
- Bootstrap 5
- Chart.js (burndown grafiği)
- xUnit ve bellek içi SQLite (otomatik testler)

## Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB: Visual Studio kurulumunda **"ASP.NET ve web geliştirme"** iş yüküyle birlikte gelir. Kurulu olduğunu `sqllocaldb info` komutuyla kontrol edebilirsiniz (`MSSQLLocalDB` yazmalı).
- EF Core komut satırı aracı:
  ```
  dotnet tool install --global dotnet-ef
  ```
- (İsteğe bağlı) Veritabanını incelemek için SQL Server Management Studio (SSMS). Bağlanırken sunucu adı: `(localdb)\MSSQLLocalDB`

## Kurulum ve çalıştırma

Aşağıdaki komutlar, projeyi ilk kez kuran biri için sırasıyla yapılacak adımlardır.

**1. Depoyu klonlayın ve proje klasörüne girin**

```
git clone https://github.com/burcusoyugur/AgileHub.git
cd AgileHub/AgileHub
```

> Depoda iç içe iki `AgileHub` klasörü vardır. `dotnet` komutları, `AgileHub.csproj` dosyasının bulunduğu **içteki** klasörde çalıştırılmalıdır.

**2. Veritabanını oluşturun (migration'ları uygulayın)**

```
dotnet ef database update
```

Bu komut `appsettings.json` içindeki bağlantı cümlesini kullanarak LocalDB'de `AgileHubDb` veritabanını ve tüm tabloları oluşturur.

**3. Yönetici hesabının şifresini ayarlayın (User Secrets)**

Şifreler depoya konmaz. Her geliştirici varsayılan yönetici hesabının şifresini kendi bilgisayarında ayarlar:

```
dotnet user-secrets set "SeedAdmin:Password" "BirSifre123"
```

Şifre en az 6 karakter olmalı ve en az bir rakam içermelidir. Bu ayar proje klasörünün dışında, kullanıcının kendi bilgisayarında saklanır.

JWT imza anahtarı da aynı şekilde ayarlanır. En az 32 karakter olmalıdır; ayarlanmazsa uygulama açılmaz:

```
dotnet user-secrets set "Jwt:Key" "en-az-32-karakterlik-rastgele-bir-anahtar"
```

**4. Uygulamayı çalıştırın**

```
dotnet run
```

Terminalde yazan adresi (ör. `http://localhost:5203`) tarayıcıda açın. API uç noktaları geliştirme ortamında `/swagger` adresinden test edilebilir.

**5. Kodu güncelledikten sonra**

`git pull` ile `Migrations/` klasörüne yeni dosya geldiyse (ör. 7. haftanın `GorevTamamlanmaTarihi` migration'ı) veritabanını güncelleyin:

```
dotnet ef database update
```

**Veritabanını sıfırlama:** demo verisi yalnızca boş veritabanında eklenir. Burndown grafiğinin demo verisiyle düzgün görünmesi ya da gösterimden önce temiz veri için veritabanını silip baştan kurun:

```
dotnet ef database drop -f
dotnet ef database update
dotnet run
```

**Telefondan açma:** web sitesini aynı ağdaki bir telefondan ya da mobil uygulamayı gerçek telefonla denemek için sunucuyu bütün ağ arayüzlerinde başlatın ve telefondan `http://<bilgisayarın IP adresi>:5203` adresini açın:

```
dotnet run --urls http://0.0.0.0:5203
```

## Başlangıç verileri (seed)

Uygulama her açılışta `Data/SeedData.cs` içindeki kodu çalıştırır ve eksik olan başlangıç verilerini ekler (var olanları tekrar eklemez):

| Veri | Açıklama |
| --- | --- |
| Roller | `Yonetici`, `Kullanici` |
| Yönetici hesabı | E-posta: `admin@agilehub.local`, şifre: 3. adımda ayarladığınız şifre. Yonetici rolüne atanır. |
| Test kullanıcısı | Yalnızca geliştirme ortamında. E-posta: `test@agilehub.local`, şifre: yönetici şifresiyle aynı. Kullanici rolüne atanır. |
| Etiketler | Hata, Özellik, İyileştirme |

Şifre ayarlanmamışsa yönetici hesabı oluşturulmaz ve terminalde bir uyarı görünür.

## Demo verisi

Geliştirme ortamında, veritabanında **hiç proje yoksa** uygulama açılırken `Data/DemoVerisi.cs` gösterim ve testler için örnek bir proje ortamı oluşturur. Veritabanında proje varsa hiçbir şey eklemez; ikinci açılışta kayıtlar çoğalmaz, elle girilen veri bozulmaz. Projeler ve sprintler mobildeki `SampleData` ile aynıdır.

| Proje | Üyeler | Sprintler | Görev |
| --- | --- | --- | --- |
| AgileHub Mobil | admin (oluşturan) + 4 ekip üyesi | Sprint 1 ve 2 `Tamamlandı`, Sprint 3 **`Aktif`**, Sprint 4 `Planlanıyor` | 16 (3'ü backlog'da) |
| AgileHub Web | admin (oluşturan) + 4 ekip üyesi | Sprint 1 `Tamamlandı`, Sprint 2 **`Aktif`**, Raporlama denemesi `İptalEdildi` | 11 (2'si backlog'da) |
| Kütüphane Otomasyonu | admin (oluşturan) + test | Sprint yok (boş durumlar için) | 3 (hepsi backlog'da) |

- Tarihler uygulamanın açıldığı güne göre hesaplanır: aktif sprintler bugünden 5 gün önce başlar, 9 gün sonra biter.
- Görevlerde her durum ve öncelikten örnek var; birkaçı atanmamış, birkaçının story point'i yok. `admin@agilehub.local`'e 6 açık görev atanmıştır (ana sayfadaki "Bana atanan görevler" için).
- Aktif sprint görevlerinde farklı kişilerden yorumlar, bazı görevlerde `Hata`, `Özellik`, `İyileştirme` etiketleri var.
- `test@agilehub.local` ilk iki projenin üyesi değildir; 403 senaryoları için kullanılabilir.

Demo hesapları (şifre: `SeedAdmin:Password` ile ayarladığınız şifre; ayarlı değilse demo verisi eklenmez ve terminalde uyarı görünür):

| E-posta | Ad Soyad |
| --- | --- |
| `admin@agilehub.local` | Sistem Yöneticisi |
| `test@agilehub.local` | Test Kullanıcı |
| `esra@agilehub.local` | Esra Meriç Topaktaş |
| `erkim@agilehub.local` | Erkim Berk Ünsal |
| `gozde@agilehub.local` | Gözde Sarı |
| `burcu@agilehub.local` | Burcu Soyuğur |

Veritabanını sıfırlayıp demo verisini baştan oluşturmak için (`AgileHub` klasöründe):

```
dotnet ef database drop -f
dotnet ef database update
dotnet run
```

## Mobil kimlik doğrulama API'si

Mobil uygulama JWT ile giriş yapar; web sayfaları cookie ile çalışmaya devam eder. Korunan uçlara `Authorization: Bearer <token>` başlığıyla istek atılır. Swagger'da **Authorize** düğmesine token'ı yapıştırmak yeterlidir.

| Uç | Başarılı | Hata |
| --- | --- | --- |
| `POST /api/auth/login` | `200`, token yanıtı | `401` hatalı giriş veya kilitli hesap, `400` geçersiz istek |
| `POST /api/auth/register` | `200`, token yanıtı | `409` e-posta kayıtlı, `400` geçersiz istek veya şifre kurala uymuyor |
| `GET /api/auth/me` | `200`, kullanıcı | `401` token yok, geçersiz veya süresi dolmuş |

Giriş isteği:

```json
{ "email": "test@agilehub.local", "password": "BirSifre123" }
```

Kayıt isteği (son kelime soyad olarak kaydedilir):

```json
{ "fullName": "Ayşe Nur Yılmaz", "email": "ayse@ornek.com", "password": "BirSifre123" }
```

Token yanıtı:

```json
{
  "token": "<jwt>",
  "expiresAt": "2026-11-02T10:30:00Z",
  "user": { "id": "<guid>", "email": "ayse@ornek.com", "ad": "Ayşe Nur", "soyad": "Yılmaz" }
}
```

## Web API ve Swagger

Mobil uygulama `/api/...` uçlarını kullanır. Bu uçlar REST kurallarına göre yazılmıştır: adresler kaynağı gösterir (`/api/projeler/5/sprintler`), yapılacak işi HTTP metodu söyler (GET okur, POST ekler, PUT günceller, PATCH kısmen günceller, DELETE siler), sonuç durum koduyla bildirilir. Web sayfaları (`/Proje`, `/Gorev`...) API değildir; onlar HTML döndüren MVC tarafıdır.

### Swagger ile deneme

1. `dotnet run --launch-profile http` ile uygulamayı başlatın ve `http://localhost:5203/swagger` adresini açın (yalnızca geliştirme ortamında açıktır).
2. `POST /api/auth/login` → **Try it out** → e-posta ve şifreyi yazıp **Execute**. Yanıttaki `token` değerini kopyalayın.
3. Sağ üstteki **Authorize** düğmesine token'ı yapıştırın. Sonraki isteklere `Authorization: Bearer <token>` başlığı eklenir.

Uç açıklamaları controller'lardaki `/// <summary>` yorumlarından gelir (`AgileHub.csproj` içindeki `GenerateDocumentationFile` ayarı ve `Program.cs` içindeki `IncludeXmlComments` satırı). Yeni bir uç eklerken üstüne `/// <summary>` ve olası durum kodları için `[ProducesResponseType]` yazın; örnek kalıp `AuthApiController` içindedir.

### Uçlar

| Uç | Başarılı | Hata |
| --- | --- | --- |
| `GET /api/projeler` | `200` üyesi olunan projeler | `401` |
| `GET /api/projeler/{id}` | `200` proje | `401`, `403` üye değil, `404` |
| `GET /api/projeler/{projeId}/uyeler` | `200` üyeler | `401`, `403`, `404` |
| `GET /api/projeler/{projeId}/sprintler` | `200` sprintler | `401`, `403`, `404` |
| `GET /api/sprintler/{id}` | `200` sprint ve story point toplamları | `401`, `403`, `404` |
| `GET /api/sprintler/{id}/gorevler` | `200` sprintin görevleri | `401`, `403`, `404` |
| `GET /api/sprintler/{id}/burndown` | `200` her gün için ideal ve kalan story point (`kalan` bugünden sonra ve planlanan sprintte `null`) | `401`, `403`, `404` |
| `GET /api/sprintler/{id}/ozet` | `200` sprint özeti: ilerleme (story point'e göre), duruma ve kişiye göre dağılım (bitmeyen görevler ve burndown yok) | `401`, `403`, `404` |
| `GET /api/projeler/{projeId}/gorevler?arama=&durum=&oncelik=&etiketId=&atananKullaniciId=&sadeceBacklog=` | `200` projenin görevleri (filtreler isteğe bağlı, birlikte uygulanır) | `400` geçersiz durum/öncelik, `401`, `403`, `404` |
| `GET /api/gorevler/{id}` | `200` görev | `401`, `403`, `404` |
| `POST /api/projeler/{projeId}/gorevler` | `201` + `Location` başlığı | `400`, `401`, `403`, `404` |
| `PUT /api/gorevler/{id}` | `200` güncel görev | `400`, `401`, `403`, `404` |
| `PATCH /api/gorevler/{id}/sprint` | `200` güncel görev (`sprintId: null` → backlog) | `400`, `401`, `403`, `404` |
| `PATCH /api/gorevler/{id}/durum` | `200` güncel görev (gövde: `{ "durum": "Yapiliyor" }`) | `400` geçersiz durum, `401`, `403`, `404` |
| `DELETE /api/gorevler/{id}` | `204` | `401`, `403`, `404` |
| `GET /api/gorevler/{gorevId}/yorumlar` | `200` görevin yorumları (eskiden yeniye) | `401`, `403`, `404` |
| `POST /api/gorevler/{gorevId}/yorumlar` | `201` eklenen yorum (gövde: `{ "metin": "..." }`) | `400` boş veya 2000 karakterden uzun, `401`, `403`, `404` |
| `DELETE /api/yorumlar/{id}` | `204` | `401`, `403` yorumu yazan değil, `404` |
| `GET /api/gorevlerim?durum=&projeId=&sadeceAcik=` | `200` bana atanmış görevler (üyesi olunan projelerden; durum verilirse `sadeceAcik` yok sayılır) | `400` geçersiz durum, `401` |

Hata yanıtları ProblemDetails biçimindedir:

```json
{ "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4", "title": "Bu kayda erişim yetkin yok", "status": 403 }
```

Enum alanları sayı değil ad olarak gönderilir ve döner: `"oncelik": "Yuksek"`, `"durum": "Yapiliyor"`.

### `.http` dosyasıyla test

`AgileHub/AgileHub.http` bütün test isteklerini içerir. VS Code'da **REST Client** eklentisiyle (veya Visual Studio'da) açılır; her isteğin üstündeki **Send Request** ile gönderilir. Giriş isteklerinin döndürdüğü token'lar sonraki isteklere kendiliğinden aktarılır.

Şifre dosyaya yazılmaz. `AgileHub/AgileHub/.env` dosyası oluşturup içine `SEED_PASSWORD=<yönetici şifresi>` yazın; `.env` dosyaları `.gitignore`'dadır. `@projeId` değişkenine yöneticinin üyesi olduğu, test kullanıcısının üyesi olmadığı bir projenin kimliğini yazın.

Dosyadaki bölümler: 1. Kimlik doğrulama · 2. Projeler · 3. Sprintler · 4. Görevler: okuma · 5. Görevler: yazma · 6. Görev durumu · 7. Yorumlar · 8. Burndown · 9. Sprint özeti · 10. Görevlerim · 11. Doğrulama (hatalı istekler).

## Test

### Test sonuçları

19 Aralık 2026, `main` (088f7de, Esra ve Burcu'nun PR'ları dahil) + `hafta8/test`, ayrı bir test veritabanında temiz veritabanı ve demo verisiyle (`dotnet ef database update` → `dotnet run`). Kullanıcılar: `admin@agilehub.local` (üç projenin de üyesi), `test@agilehub.local` (yalnızca "Kütüphane Otomasyonu"nun üyesi), `esra@agilehub.local` (yorum silme senaryosu için). Proje 2 = "AgileHub Web", sprint 6 = onun aktif sprinti. Bütün isteklerin durum kodları beklenen gibi; 400 yanıtlarının hepsi Türkçe.

| # | İstek | Senaryo | Beklenen | Sonuç |
| --- | --- | --- | --- | --- |
| 1.1 | `POST /api/auth/login` | Doğru bilgiler | 200 + token | ✅ 200 |
| 1.3 | `POST /api/auth/login` | Hatalı şifre | 401 + Türkçe başlık | ✅ 401 "E-posta veya şifre hatalı" |
| 1.4 | `POST /api/auth/login` | Geçersiz e-posta biçimi | 400 | ✅ 400 "Geçerli bir e-posta adresi gir." |
| 1.5 | `POST /api/auth/register` | Kayıtlı e-posta | 409 + Türkçe başlık | ✅ 409 "Bu e-posta ile kayıtlı bir hesap var" |
| 1.6 | `POST /api/auth/register` | Şifre 3 karakter | 400 + Türkçe başlık | ✅ 400 "Şifre en az 6 karakter olmalıdır." |
| 1.7 | `GET /api/auth/me` | Token ile | 200 | ✅ 200 |
| 1.8 | `GET /api/auth/me` | Token yok | 401 + ProblemDetails | ✅ 401 "Oturum açman gerekiyor" |
| 1.9 | `GET /api/auth/me` | Bozuk token | 401 | ✅ 401 |
| 2.1 | `GET /api/projeler` | Admin / test kullanıcısı | 200 + 3 / 1 proje | ✅ 200, 3 / 1 proje |
| 2.2 | `GET /api/projeler` | Token yok | 401 | ✅ 401 |
| 2.3 | `GET /api/projeler/2` | Üye | 200 | ✅ 200 |
| 2.4 | `GET /api/projeler/2` | Üye değil | 403 | ✅ 403 "Bu kayda erişim yetkin yok" |
| 2.5 | `GET /api/projeler/999999` | Olmayan proje | 404 | ✅ 404 "Kayıt bulunamadı" |
| 2.6 / 2.7 | `GET /api/projeler/2/uyeler` | Üye / üye değil | 200 / 403 | ✅ 200 / 403 |
| 3.1 / 3.2 | `GET /api/projeler/2/sprintler` | Üye / üye değil | 200 / 403 | ✅ 200 / 403 |
| 3.3 | `GET /api/projeler/999999/sprintler` | Olmayan proje | 404 | ✅ 404 |
| 3.4 | `GET /api/sprintler/6` | Üye / üye değil / olmayan sprint | 200 / 403 / 404 | ✅ 200 / 403 / 404 |
| 3.5 | `GET /api/sprintler/6/gorevler` | Üye / olmayan sprint | 200 / 404 | ✅ 200 / 404 |
| 4.1 / 4.2 | `GET /api/projeler/2/gorevler` | Üye / üye değil | 200 / 403 | ✅ 200 / 403 |
| 4.3 | `GET /api/gorevler/999999` | Olmayan görev | 404 | ✅ 404 |
| 4.4 | `GET /api/projeler/2/gorevler?arama=ekran` | Arama | 200 | ✅ 200 |
| 4.5 | `GET /api/projeler/2/gorevler?etiketId=1&oncelik=Yuksek` | Etiket + öncelik | 200 | ✅ 200 |
| 4.6 / 4.7 | `GET /api/projeler/2/gorevler?oncelik=Uydurma` (`durum=Uydurma`) | Tanımsız öncelik / durum | 400 + Türkçe başlık | ✅ 400 "Geçersiz istek" |
| 5.1 | `POST /api/projeler/2/gorevler` | Boş başlık; yalnızca boşluktan oluşan başlık | 400 | ✅ 400 "Başlık zorunludur." (ikisinde de) |
| 5.2 | `POST /api/projeler/2/gorevler` | Story point 150; 301 karakterlik başlık | 400 | ✅ 400 "Story point 0 ile 100 arasında olmalıdır." / 400 |
| 5.3 | `POST /api/projeler/2/gorevler` | Üye değil / olmayan proje | 403 / 404 | ✅ 403 / 404 |
| 5.4 | `POST /api/projeler/2/gorevler` | Geçerli görev | 201 + `Location` | ✅ 201, `Location` başlığı var |
| 5.5 | `GET /api/gorevler/{id}` | Eklenen görev | 200 | ✅ 200 |
| 5.6 | `PUT /api/gorevler/{id}` | Güncelle / üye değil / olmayan görev / story point −1 | 200 / 403 / 404 / 400 | ✅ 200 / 403 / 404 / 400 |
| 5.7 | `PATCH /api/gorevler/{id}/sprint` | Sprinte ata / backlog'a al / olmayan sprint / üye değil | 200 / 200 / 404 / 403 | ✅ 200 / 200 / 404 / 403 |
| 5.8 | `DELETE /api/gorevler/{id}` | Üye değil / sil / tekrar sil | 403 / 204 / 404 | ✅ 403 / 204 / 404 |
| 6.2 | `PATCH /api/gorevler/{id}/durum` | Bitti'ye al / Bitti'den çıkar | 200 | ✅ 200 / 200 |
| 6.3 | `PATCH /api/gorevler/{id}/durum` | Tanımsız durum (`"Uydurma"`, `99`) | 400 | ✅ 400 / 400 "Geçersiz istek" |
| 6.4 / 6.5 | `PATCH /api/gorevler/{id}/durum` | Üye değil / olmayan görev | 403 / 404 | ✅ 403 / 404 |
| 7.2 | `GET /api/gorevler/{id}/yorumlar` | Üye / üye değil / olmayan görev | 200 / 403 / 404 | ✅ 200 / 403 / 404 |
| 7.3 | `POST /api/gorevler/{id}/yorumlar` | Yorum ekle | 201 | ✅ 201 |
| 7.4 | `POST /api/gorevler/{id}/yorumlar` | Boş yorum / 2001 karakter / üye değil | 400 / 400 / 403 | ✅ 400 / 400 / 403 |
| 7.5 | `DELETE /api/yorumlar/{id}` | Yazan değil | 403 | ✅ 403 |
| 7.6 | `DELETE /api/yorumlar/{id}` | Kendi yorumu / tekrar sil | 204 / 404 | ✅ 204 / 404 |
| 8.1 | `GET /api/sprintler/6/burndown` | Aktif sprint | 200 | ✅ 200 |
| 8.2 | `GET /api/sprintler/{id}/burndown` | Üye değil / olmayan sprint / token yok | 403 / 404 / 401 | ✅ 403 / 404 / 401 |
| 9.1 | `GET /api/sprintler/6/ozet` | Aktif sprint | 200 | ✅ 200 |
| 9.2 | `GET /api/sprintler/{id}/ozet` | Üye değil / olmayan sprint / token yok | 403 / 404 / 401 | ✅ 403 / 404 / 401 |
| 10.1 | `GET /api/gorevlerim` | Açık görevlerim | 200 + liste | ✅ 200 |
| 10.2 | `GET /api/gorevlerim?durum=Bitti` | Bitti filtresi | 200 | ✅ 200 |
| 10.3 | `GET /api/gorevlerim?durum=Uydurma` | Geçersiz durum | 400 | ✅ 400 "Geçersiz istek" |
| 10.4 | `GET /api/gorevlerim` | Token yok | 401 | ✅ 401 |
| 11.1 | `POST /api/projeler/2/gorevler` | Bozuk JSON (`{bozuk`) | 400 + Türkçe mesaj | ✅ 400 "İstek gövdesi okunamadı. Alanların türünü kontrol et." |
| 11.2 | `POST /api/projeler/2/gorevler` | Tanımsız öncelik (`"Uydurma"`) | 400 + Türkçe mesaj | ✅ 400 "Geçerli değerler: Dusuk, Orta, Yuksek, Kritik." |
| 11.3 | `POST /api/projeler/2/gorevler` | `"storyPoint": "abc"` | 400 + Türkçe mesaj | ✅ 400 "İstek gövdesi okunamadı. Alanların türünü kontrol et." |
| 11.4 | `POST /api/projeler/2/gorevler` | 301 karakterlik başlık | 400 | ✅ 400 "Başlık en fazla 300 karakter olabilir." |
| 11.5 | `POST /api/projeler/2/gorevler` | 4001 karakterlik açıklama | 400 | ✅ 400 "Görev açıklaması en fazla 4000 karakter olabilir." |
| 11.6 | `POST /api/projeler/2/gorevler` | Yalnızca boşluktan oluşan başlık | 400 | ✅ 400 "Başlık zorunludur." |
| 11.7 | `POST /api/projeler/2/gorevler` | Boş gövde | 400 | ✅ 400 "İstek gövdesi boş olamaz." |
| 11.8 | `PATCH /api/gorevler/{id}/durum` | Tanımsız durum (`"Uydurma"`) | 400 | ✅ 400 "Geçerli değerler: Yapilacak, Yapiliyor, Test, Bitti." |

Swagger kontrolleri (4. hafta): yalnızca `/api` uçları listeleniyor ✅, enum'lar ad olarak görünüyor ✅, uç açıklamaları ve olası durum kodları görünüyor ✅, Authorize düğmesi çalışıyor ✅.

Bütün 400 yanıtlarının `title` alanı "Geçersiz istek"; iç tip adları (`AgileHub.Models...`) yanıtta görünmüyor. Eski sürümde İngilizce dönen yanıtlar `hafta8/dogrulamalar` ile Türkçeleşti.

### Otomatik testler

Servislerin iş kuralları `AgileHub.Tests/` projesindeki xUnit testleriyle güvence altındadır. Testler bellek içi SQLite kullanır; LocalDB, uygulamayı çalıştırmak ya da veritabanı kurmak gerekmez. Her test kendi veritabanını kurar.

```
dotnet test AgileHub.Tests
```

19 Aralık 2026 (`main` 088f7de ile birleştirildikten sonra): **92 test, hepsi geçti.**

| Servis | Test | Neyi güvence altına alıyor |
| --- | --- | --- |
| `ProjeYetkiServisi` | 8 | Üye / üye değil, proje yöneticisi, rol, proje sahibi |
| `GorevServisi` | 21 | Yetkisiz / bulunamadı, story point sınırı (0–100), boş başlık, atanan üye kuralı, `Bitti`'ye geçince `TamamlanmaTarihi` dolması, `Bitti`'den çıkınca `null` olması |
| `SprintServisi` | 15 | Projede ikinci aktif sprint başlatılamaz, yalnızca planlanan sprint başlar, yalnızca aktif sprint tamamlanır (bitmeyen görevler backlog'a döner), bitiş ≥ başlangıç |
| `BurndownServisi` | 8 | Her gün bir nokta, ideal çizgi toplamdan 0'a iner, bugünden sonrası ve planlanan sprint `Kalan = null`, biten görev tamamlandığı günden itibaren düşer |
| `SprintOzetiServisi` | 12 | İlerleme yüzdesi story point'e göre (aşağı yuvarlanır), toplam 0 iken %0, dört durumun hepsi dağılımda, atanmamışlar tek satırda, kalan gün |
| `GorevlerimServisi` | 9 | Yalnızca bana atanmış ve üyesi olduğum projelerdeki görevler, sıra Yapılıyor → Test → Yapılacak → Bitti, `Durum` verilince `SadeceAcik` yok sayılır, durum sayıları |
| `ProjeYonetimServisi` | 8 | Üye olmayana sahiplik devri geçersiz, devredince yeni sahip `Yonetici`, silince görev / sprint / üyelik kalmaz |
| `YorumServisi` | 11 | Boş ve 2000 karakteri aşan yorum geçersiz, yorumu yalnızca yazan siler, sıralama |

## Yeni bir migration eklendiğinde

Modelde değişiklik yapan kişi migration oluşturur:

```
dotnet ef migrations add <MigrationAdi>
```

Diğer üyeler `git pull` sonrasında `Migrations` klasörüne yeni dosya geldiyse veritabanlarını günceller:

```
dotnet ef database update
```

## Commit kuralları

Commit mesajları [Conventional Commits](https://www.conventionalcommits.org/tr/v1.0.0/) yapısını izler, açıklamalar Türkçe yazılır:

```
<tür>(haftaN/<kapsam>): <kısa açıklama>
```

| Tür | Ne zaman |
| --- | --- |
| `feat` | Yeni özellik |
| `fix` | Hata düzeltme |
| `refactor` | Davranışı değiştirmeden kod düzenleme |
| `docs` | README ve belgeler |
| `test` | Test ekleme veya düzeltme |
| `chore` | Paket, ayar, seed gibi yan işler |

- Kapsamlar: `hesap`, `proje`, `uye`, `sprint`, `gorev`, `kanban`, `api`, `yonetici`, `db`
- Hafta numarası plan belgesindeki haftadır. Kapsamı olmayan genel işlerde yalnızca hafta yazılır.
- Açıklama küçük harfle başlar, emir kipiyle yazılır ("eklendi" değil "ekle") ve sonunda nokta olmaz.
- İlk satır 72 karakteri geçmez.
- Her commit tek bir iş yapar ve proje o haliyle derlenir.

```
feat(hafta2/hesap): e-posta ve şifre ile girişi ekle
fix(hafta2/uye): aynı kullanıcının iki kez eklenmesini engelle
docs(hafta2): commit kurallarını README'ye ekle
```

## Proje yapısı

| Klasör / dosya | İçerik |
| --- | --- |
| `AgileHub/Models/` | Varlık sınıfları (Proje, Sprint, Gorev, Yorum, Etiket...), form modelleri, API DTO'ları |
| `AgileHub/Data/` | `ApplicationDbContext`, başlangıç verileri (`SeedData`), demo verisi (`DemoVerisi`) |
| `AgileHub/Migrations/` | EF Core migration dosyaları |
| `AgileHub/Controllers/` | MVC controller'ları (HTML sayfalar) |
| `AgileHub/Controllers/Api/` | Web API controller'ları (`/api/...`, JWT ile) |
| `AgileHub/Services/` | İş kuralları; web ve API aynı servisleri kullanır (aşağıda) |
| `AgileHub/Views/` | Razor sayfaları |
| `AgileHub/wwwroot/css/` | Stil dosyaları; `mobil.css` dar ekran düzeni |
| `AgileHub/wwwroot/js/` | `pano.js` (Kanban), `burndown.js` (grafik) |
| `AgileHub/wwwroot/lib/` | Bootstrap, jQuery doğrulama, Chart.js |
| `AgileHub/appsettings.json` | Uygulama ayarları ve veritabanı bağlantı cümlesi |
| `AgileHub/Program.cs` | Uygulamanın başlangıç noktası ve servis ayarları |
| `AgileHub/AgileHub.http` | API test istekleri (VS Code REST Client) |
| `AgileHub.Tests/` | xUnit servis testleri (bellek içi SQLite) |

| Servis | Ne yapar |
| --- | --- |
| `AnaSayfaServisi` | Ana sayfa panosunun verileri (aktif sprintler, bana atananlar, yaklaşan bitişler) |
| `BurndownServisi` | Sprintin günlük kalan story point'i ve ideal çizgi |
| `DtoDonusumleri` | Varlıklardan API DTO'larına dönüşüm |
| `EtiketServisi` | Etiket yönetimi ve göreve etiket atama |
| `GorevServisi` | Görev ekleme, düzenleme, silme, durum, arama/filtre |
| `GorevlerimServisi` | Kullanıcıya atanmış görevler, bütün projelerden |
| `IslemSonucu` | Servislerin ortak sonuç tipi (başarılı / bulunamadı / yetkisiz / geçersiz) |
| `JwtServisi` | Mobil giriş için JWT üretimi |
| `KullaniciYonetimServisi` | Yönetici panelinde kullanıcı, rol, kilitleme |
| `ProjeServisi` | Proje işlemleri ve üye yönetimi |
| `ProjeYetkiServisi` | Üyelik ve proje rolü kontrolleri (web ve API ortak) |
| `ProjeYonetimServisi` | Yönetici panelinde bütün projeler, sahiplik devri, silme |
| `SprintAtamaServisi` | Görevi sprinte alma / sprintten çıkarma |
| `SprintOzetiServisi` | Sprint ilerlemesi ve dağılımları |
| `SprintServisi` | Sprint ekleme, düzenleme, başlatma, tamamlama |
| `TurkceDogrulama` | Model bağlama ve API doğrulama mesajlarının Türkçesi |
| `TurkceIdentityHataAciklayici` | Identity hata mesajlarının Türkçesi |
| `YorumServisi` | Yorum listeleme, ekleme, silme |
