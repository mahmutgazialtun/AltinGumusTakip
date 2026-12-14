using AltinGumusTakip.Models;

namespace AltinGumusTakip.Services;

/// <summary>Kullanıcının elle girdiği güncel fiyatları SQLite'ta saklar.</summary>
public sealed class YerelPiyasaFiyatServisi : IMarketPriceService
{
    private readonly IVeriTabaniBaglantisi _veriTabani;

    public YerelPiyasaFiyatServisi(IVeriTabaniBaglantisi veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<decimal> GuncelFiyatGetirAsync(VarlikTuru varlik)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();
        var kayit = await baglanti.FindAsync<GuncelFiyatKaydi>((int)varlik);
        return kayit?.Fiyat ?? 0m;
    }

    public async Task<IReadOnlyDictionary<VarlikTuru, decimal>> TumFiyatlariGetirAsync()
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();
        var kayitlar = await baglanti.Table<GuncelFiyatKaydi>().ToListAsync();
        return kayitlar.ToDictionary(k => (VarlikTuru)k.VarlikKodu, k => k.Fiyat);
    }

    public async Task FiyatKaydetAsync(VarlikTuru varlik, decimal fiyat)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();
        await baglanti.InsertOrReplaceAsync(new GuncelFiyatKaydi
        {
            VarlikKodu = (int)varlik,
            Fiyat = fiyat,
            GuncellemeZamani = DateTime.Now
        });
    }
}