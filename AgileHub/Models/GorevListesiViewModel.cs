using Microsoft.AspNetCore.Mvc.Rendering;

namespace AgileHub.Models
{
    // Backlog sayfası: projenin görevleri ve seçili filtreler.
    public class GorevListesiViewModel
    {
        public int ProjeId { get; set; }

        public string ProjeAdi { get; set; } = string.Empty;

        // true: yalnızca sprinte atanmamış görevler (backlog), false: projenin tüm görevleri.
        public bool SadeceBacklog { get; set; } = true;

        public string? Arama { get; set; }

        public GorevDurumu? Durum { get; set; }

        public GorevOnceligi? Oncelik { get; set; }

        public int? EtiketId { get; set; }

        public string? AtananKullaniciId { get; set; }

        public List<Gorev> Gorevler { get; set; } = [];

        // Atanan kişi filtresi için projenin üyeleri.
        public IEnumerable<SelectListItem> AtanabilecekKisiler { get; set; } = [];

        // Etiket filtresi için bütün etiketler (ada göre sıralı).
        public List<Etiket> Etiketler { get; set; } = [];

        public bool FiltreVarMi =>
            !string.IsNullOrWhiteSpace(Arama)
            || Durum is not null
            || Oncelik is not null
            || EtiketId is not null
            || !string.IsNullOrEmpty(AtananKullaniciId);

        public int ToplamStoryPoint => Gorevler.Sum(g => g.StoryPoint ?? 0);

        // Sekme bağlantıları filtreleri korusun diye seçili filtreler (sadece dolu olanlar).
        public Dictionary<string, string> FiltreRotalari()
        {
            var rotalar = new Dictionary<string, string> { ["projeId"] = ProjeId.ToString() };

            if (!string.IsNullOrWhiteSpace(Arama)) rotalar["arama"] = Arama.Trim();
            if (Durum is not null) rotalar["durum"] = Durum.Value.ToString();
            if (Oncelik is not null) rotalar["oncelik"] = Oncelik.Value.ToString();
            if (EtiketId is not null) rotalar["etiketId"] = EtiketId.Value.ToString();
            if (!string.IsNullOrEmpty(AtananKullaniciId)) rotalar["atanan"] = AtananKullaniciId;

            return rotalar;
        }
    }
}
