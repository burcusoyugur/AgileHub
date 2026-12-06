namespace AgileHub.Models
{
    // Yönetici panelinde (YonetimController) gösterilen salt okunur özetler.

    public record PanelOzeti(int KullaniciSayisi, int KilitliKullaniciSayisi, int ProjeSayisi, int GorevSayisi);

    // Rol: "Yonetici" ya da "Kullanici" (bkz. Data/Roller). KilitliMi süresiz yönetici kilidini de,
    // hatalı denemelerden gelen geçici kilidi de kapsar; YoneticiKilidiMi yalnızca ilkini.
    public record KullaniciOzeti(
        string Id,
        string AdSoyad,
        string Email,
        string Rol,
        int ProjeSayisi,
        bool KilitliMi,
        bool YoneticiKilidiMi);

    public record KullaniciProjesi(int Id, string Ad, ProjeRolu Rol, bool OlusturanMi);

    public record KullaniciDetayi(KullaniciOzeti Kullanici, List<KullaniciProjesi> Projeler);

    public class KullaniciListesiViewModel
    {
        public string? Arama { get; set; }

        public string? Rol { get; set; }

        public List<KullaniciOzeti> Kullanicilar { get; set; } = [];

        public bool FiltreVarMi => !string.IsNullOrWhiteSpace(Arama) || !string.IsNullOrEmpty(Rol);
    }
}
