namespace AgileHub.Models
{
    // Burndown grafiğinin bir günü. Kalan: o günün sonunda bitmemiş story point;
    // bugünden sonraki günlerde ve planlanan sprintte null (çizgi bugün durur).
    public record BurndownNoktasi(DateTime Gun, double Ideal, int? Kalan);

    // Sprintin başlangıcından bitişine her gün için bir nokta (iki uç dahil). Bkz. BurndownServisi.
    public record BurndownVerisi(
        int SprintId,
        string SprintAdi,
        SprintDurumu Durum,
        DateTime BaslangicTarihi,
        DateTime BitisTarihi,
        int ToplamStoryPoint,
        List<BurndownNoktasi> Noktalar);
}
