using SQLite;

namespace AltinGumusTakip.Models;

[SQLite.Table("AlimIslemleri")]
public class AlimIslemi
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public VarlikTuru Varlik { get; set; }

    /// <summary>Alış gram fiyatı (₺/gr).</summary>
    public decimal AlisFiyati { get; set; }

    /// <summary>Alınan miktar (gr).</summary>
    public decimal Miktar { get; set; }

    public DateTime IslemTarihi { get; set; }

    public string? Aciklama { get; set; }

    [Ignore]
    public decimal ToplamTutar => AlisFiyati * Miktar;
}