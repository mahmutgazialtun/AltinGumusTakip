namespace AltinGumusTakip.Models;

/// <summary>Tek bir varlığın hesaplanmış özeti.</summary>
public sealed record VarlikOzeti(
    VarlikTuru Varlik,
    int IslemSayisi,
    decimal ToplamGram,
    decimal ToplamMaliyet,
    decimal OrtalamaGramMaliyeti,
    decimal GuncelFiyat,
    bool FiyatGirildi,
    decimal GuncelDeger,
    decimal NetKarZarar,
    decimal KarZararYuzdesi);

/// <summary>Tüm varlıkların toplam özeti.</summary>
public sealed record PortfoyOzeti(
    decimal ToplamMaliyet,
    decimal GuncelDeger,
    decimal NetKarZarar,
    decimal KarZararYuzdesi);