namespace AgileHub.Models
{
    // Yönetici panelinin "Projeler" bölümünde (YonetimController) gösterilen salt okunur özetler.

    public record ProjeYonetimOzeti(
        int Id,
        string Ad,
        string SahipAdSoyad,
        string SahipEmail,
        DateTime OlusturmaTarihi,
        int UyeSayisi,
        int SprintSayisi,
        int GorevSayisi,
        string? AktifSprintAdi);

    public record ProjeYonetimUyesi(
        string KullaniciId,
        string AdSoyad,
        string Email,
        ProjeRolu Rol,
        bool SahipMi,
        DateTime KatilmaTarihi);

    public record ProjeYonetimSprinti(
        int Id,
        string Ad,
        SprintDurumu Durum,
        DateTime BaslangicTarihi,
        DateTime BitisTarihi,
        int ToplamStoryPoint,
        int TamamlananStoryPoint);

    public record DurumSayisi(GorevDurumu Durum, int GorevSayisi);

    // GorevSayilari dört durumun hepsini içerir (görevi olmayan durum 0).
    public record ProjeYonetimDetayi(
        ProjeYonetimOzeti Proje,
        string? Aciklama,
        List<ProjeYonetimUyesi> Uyeler,
        List<ProjeYonetimSprinti> Sprintler,
        List<DurumSayisi> GorevSayilari);

    public class ProjeListesiViewModel
    {
        public string? Arama { get; set; }

        public List<ProjeYonetimOzeti> Projeler { get; set; } = [];
    }
}
