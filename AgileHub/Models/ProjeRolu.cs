namespace AgileHub.Models
{
    // Proje içindeki rol (site rolü olan Roller.Yonetici/Kullanici'den bağımsızdır).
    // Yonetici: proje ayarlarını ve üyeleri yönetir. Uye: yalnızca proje içeriğiyle çalışır.
    public enum ProjeRolu
    {
        Uye = 0,
        Yonetici = 1
    }
}
