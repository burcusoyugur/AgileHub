using System.ComponentModel.DataAnnotations;

namespace AgileHub.Models
{
    // API'nin döndürdüğü veriler. Entity'ler doğrudan döndürülmez: ApplicationUser
    // şifre özeti gibi alanlar taşır, gezinme özellikleri de JSON'da döngü oluşturur.
    // Alan adları modellerle aynıdır; hesaplanan alanlar ek olarak yer alır.

    public record KullaniciDto(string Id, string Email, string Ad, string Soyad);

    public record GirisIstegi(
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")] string Email,
        [Required(ErrorMessage = "Şifre zorunludur.")] string Password);

    public record KayitIstegi(
        [Required(ErrorMessage = "Ad soyad zorunludur."), MinLength(3, ErrorMessage = "Ad soyad en az 3 karakter olmalıdır.")] string FullName,
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")] string Email,
        [Required(ErrorMessage = "Şifre zorunludur.")] string Password);

    public record AuthYaniti(string Token, DateTime ExpiresAt, KullaniciDto User);

    public record ProjeDto(
        int Id,
        string Ad,
        string? Aciklama,
        DateTime OlusturmaTarihi,
        string OlusturanKullaniciId,
        string? OlusturanKullaniciAdi);

    public record SprintDto(
        int Id,
        int ProjeId,
        string Ad,
        string? Hedef,
        DateTime BaslangicTarihi,
        DateTime BitisTarihi,
        SprintDurumu Durum,
        int ToplamStoryPoint,
        int TamamlananStoryPoint);

    public record GorevDto(
        int Id,
        int ProjeId,
        int? SprintId,
        string Baslik,
        string? Aciklama,
        GorevDurumu Durum,
        GorevOnceligi Oncelik,
        int? StoryPoint,
        string? AtananKullaniciId,
        string? AtananKullaniciAdi,
        DateTime OlusturmaTarihi);

    public record YorumDto(
        int Id,
        int GorevId,
        string YazanKullaniciId,
        string YazanKullaniciAdi,
        string Metin,
        DateTime OlusturmaTarihi);

    // Görev yazma uçlarının istek gövdeleri. Kurallar GorevServisi'ndekiyle aynıdır;
    // servis yine de son sözü söyler. Proje URL'den gelir, yeni görev hep backlog'da başlar.
    public record GorevOlusturIstegi(
        [Required(ErrorMessage = "Başlık zorunludur."), MaxLength(300, ErrorMessage = "Başlık en fazla 300 karakter olabilir.")] string Baslik,
        [MaxLength(4000, ErrorMessage = "Görev açıklaması en fazla 4000 karakter olabilir.")] string? Aciklama,
        GorevOnceligi Oncelik,
        [Range(0, 100, ErrorMessage = "Story point 0 ile 100 arasında olmalıdır.")] int? StoryPoint,
        string? AtananKullaniciId);

    public record GorevGuncelleIstegi(
        [Required(ErrorMessage = "Başlık zorunludur."), MaxLength(300, ErrorMessage = "Başlık en fazla 300 karakter olabilir.")] string Baslik,
        [MaxLength(4000, ErrorMessage = "Görev açıklaması en fazla 4000 karakter olabilir.")] string? Aciklama,
        GorevOnceligi Oncelik,
        GorevDurumu Durum,
        [Range(0, 100, ErrorMessage = "Story point 0 ile 100 arasında olmalıdır.")] int? StoryPoint,
        string? AtananKullaniciId);

    // SprintId null ise görev backlog'a alınır.
    public record GorevSprintIstegi(int? SprintId);

    // Mobil gövdeyi enum adıyla gönderir: { "durum": "Yapiliyor" }.
    public record GorevDurumIstegi([Required(ErrorMessage = "Durum zorunludur.")] GorevDurumu? Durum);

    // Proje üyesi: KullaniciDto alanları + projedeki rol ("Uye" / "Yonetici").
    public record ProjeUyeDto(string Id, string Email, string Ad, string Soyad, ProjeRolu Rol);

    // Yorum ekleme gövdesi: { "metin": "..." }. Boşluk ve uzunluk kuralları YorumServisi'nde.
    public record YorumIstegi(string? Metin);

    // Burndown grafiğinin bir günü. Kalan bugünden sonraki günlerde ve planlanan sprintte null.
    public record BurndownNoktasiDto(DateTime Gun, double Ideal, int? Kalan);

    // GET /api/sprintler/{id}/burndown yanıtı. Mobil bu alan adlarını birebir okur.
    public record BurndownDto(int SprintId, int ToplamStoryPoint, List<BurndownNoktasiDto> Noktalar);

    // Sprint özetindeki bir görev durumunun görev sayısı ve story point'i. Dört durum da döner.
    public record DurumDagilimiDto(GorevDurumu Durum, int GorevSayisi, int StoryPoint);

    // Sprint özetindeki bir kişinin payı; kullaniciId null ise "Atanmamış" satırıdır.
    public record KisiDagilimiDto(string? KullaniciId, string AdSoyad, int GorevSayisi, int StoryPoint, int TamamlananStoryPoint);

    // GET /api/sprintler/{id}/ozet yanıtı. Bitmeyen görevler ve burndown yok; mobil onları ayrı uçlardan alır.
    public record SprintOzetiDto(
        int SprintId,
        string Ad,
        SprintDurumu Durum,
        DateTime BaslangicTarihi,
        DateTime BitisTarihi,
        int ToplamGun,
        int KalanGun,
        int ToplamGorev,
        int BitenGorev,
        int ToplamStoryPoint,
        int TamamlananStoryPoint,
        int IlerlemeYuzdesi,
        List<DurumDagilimiDto> DurumDagilimi,
        List<KisiDagilimiDto> KisiDagilimi);
}
