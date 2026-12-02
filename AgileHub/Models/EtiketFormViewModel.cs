using System.ComponentModel.DataAnnotations;

namespace AgileHub.Models
{
    // Etiket ekleme ve düzenleme formu. Asıl kurallar (aynı ad olmasın vb.) EtiketServisi'nde.
    public class EtiketFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Etiket adı zorunludur.")]
        [MaxLength(50, ErrorMessage = "Etiket adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Geçerli bir renk seç.")]
        [RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Geçerli bir renk seç.")]
        [Display(Name = "Renk")]
        public string Renk { get; set; } = "#4f7cff";
    }
}
