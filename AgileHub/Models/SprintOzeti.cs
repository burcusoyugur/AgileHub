namespace AgileHub.Models
{
    // Sprint özeti sayfasının ve GET /api/sprintler/{id}/ozet ucunun verisi. Hesaplar SprintOzetiServisi'nde.
    public record DurumDagilimiSatiri(GorevDurumu Durum, int GorevSayisi, int StoryPoint);

    // KullaniciId null ise satır "Atanmamış" görevleri gösterir.
    public record KisiDagilimiSatiri(
        string? KullaniciId,
        string AdSoyad,
        int GorevSayisi,
        int StoryPoint,
        int TamamlananStoryPoint);

    public record BitmeyenGorev(
        int Id,
        string Baslik,
        GorevDurumu Durum,
        GorevOnceligi Oncelik,
        int? StoryPoint,
        string? AtananAdSoyad);

    public record SprintOzeti(
        int SprintId,
        int ProjeId,
        string ProjeAdi,
        string Ad,
        string? Hedef,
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
        List<DurumDagilimiSatiri> DurumDagilimi,
        List<KisiDagilimiSatiri> KisiDagilimi,
        List<BitmeyenGorev> BitmeyenGorevler,
        BurndownVerisi? Burndown = null);
}
