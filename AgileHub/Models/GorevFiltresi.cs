namespace AgileHub.Models
{
    // Backlog sayfası ve API'deki görev listesi filtreleri. Boş (null) alanlar yok sayılır;
    // dolu olanların hepsi birlikte uygulanır (VE).
    public record GorevFiltresi(
        string? Arama = null,
        GorevDurumu? Durum = null,
        GorevOnceligi? Oncelik = null,
        int? EtiketId = null,
        string? AtananKullaniciId = null,
        bool SadeceBacklog = false);
}
