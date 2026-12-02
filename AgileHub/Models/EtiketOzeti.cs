namespace AgileHub.Models
{
    // Etiket yönetimi sayfası için etiket ve kaç görevde kullanıldığı.
    public record EtiketOzeti(int Id, string Ad, string Renk, int GorevSayisi);
}
