namespace AgileHub.Models
{
    // "Görevlerim" sayfası: bana atanmış görevler ve seçili filtreler.
    public class GorevlerimViewModel
    {
        // Seçili durum çipi; null ise "Açık" (Tumu false) veya "Tümü" (Tumu true).
        public GorevDurumu? Durum { get; set; }

        public int? ProjeId { get; set; }

        // true: biten görevler de listelenir ("Tümü" çipi).
        public bool Tumu { get; set; }

        public List<Gorev> Gorevler { get; set; } = [];

        // Durum başına görev sayısı (seçili proje filtresine göre).
        public Dictionary<GorevDurumu, int> Sayilar { get; set; } = [];

        // Proje filtresi için üyesi olunan projeler.
        public List<Proje> Projeler { get; set; } = [];

        public int AcikSayisi => Sayilar.Where(s => s.Key != GorevDurumu.Bitti).Sum(s => s.Value);

        public int ToplamSayisi => Sayilar.Values.Sum();

        public int ToplamStoryPoint => Gorevler.Sum(g => g.StoryPoint ?? 0);

        // "Açık" çipi seçili mi (varsayılan görünüm).
        public bool AcikSecili => Durum is null && !Tumu;

        public bool FiltreVarMi => !AcikSecili || ProjeId is not null;
    }
}
