using System;

public class Hesablar
{
    public int Id { get; set; }
    public int FilialId { get; set; }
    public decimal ToplamBorcu { get; set; }
    public decimal Odenilen { get; set; }

    // Остаток всегда актуален и не требует ручной записи
    public decimal Qaliq => ToplamBorcu - Odenilen;

    public DateTime Tarix { get; set; }
}