using SQLite;

namespace AltinGumusTakip.Models;

[SQLite.Table("GuncelFiyatlar")]
public class GuncelFiyatKaydi
{
    /// <summary>VarlikTuru enum değerinin sayısal karşılığı.</summary>
    [PrimaryKey]
    public int VarlikKodu { get; set; }

    public decimal Fiyat { get; set; }

    public DateTime GuncellemeZamani { get; set; }
}