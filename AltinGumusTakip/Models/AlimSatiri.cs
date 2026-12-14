using AltinGumusTakip.Helpers;

namespace AltinGumusTakip.Models;

/// <summary>Alım geçmişi listesindeki bir satırın ekranda gösterilen hali.</summary>
public sealed class AlimSatiri
{
    public AlimSatiri(AlimIslemi alim)
    {
        Id = alim.Id;
        TarihMetni = Bicim.Tarih(alim.IslemTarihi);
        DetayMetni = $"{Bicim.Gram(alim.Miktar)} × {Bicim.Para(alim.AlisFiyati)}";
        TutarMetni = Bicim.Para(alim.ToplamTutar);
        Aciklama = alim.Aciklama ?? string.Empty;
        AciklamaVar = !string.IsNullOrWhiteSpace(alim.Aciklama);
    }

    public int Id { get; }
    public string TarihMetni { get; }
    public string DetayMetni { get; }
    public string TutarMetni { get; }
    public string Aciklama { get; }
    public bool AciklamaVar { get; }
}