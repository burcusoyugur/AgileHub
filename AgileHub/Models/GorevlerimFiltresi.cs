namespace AgileHub.Models
{
    // "Görevlerim" sayfası ve GET /api/gorevlerim filtreleri. Boş (null) alanlar yok sayılır.
    // Durum verilirse SadeceAcik yok sayılır (ör. "Bitti" seçilince biten görevler de gelir).
    public record GorevlerimFiltresi(
        GorevDurumu? Durum = null,
        int? ProjeId = null,
        bool SadeceAcik = true);
}
