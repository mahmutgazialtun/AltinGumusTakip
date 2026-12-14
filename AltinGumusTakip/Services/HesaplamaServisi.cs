using AltinGumusTakip.Models;

namespace AltinGumusTakip.Services;

/// <summary>Tüm parasal hesaplamalar decimal ile yapılır; sıfıra bölme korumalıdır.</summary>
public static class HesaplamaServisi
{
    /// <summary>
    /// Güncel fiyat girilmemişse (0) kâr/zarar hesaplanamaz: güncel değer maliyete eşit
    /// kabul edilir ve kâr/zarar 0 olur (portföy toplamı yanıltıcı olmasın diye).
    /// </summary>
    public static VarlikOzeti VarlikOzetiHesapla(VarlikTuru varlik, IEnumerable<AlimIslemi> alimlar, decimal guncelFiyat)
    {
        decimal toplamGram = 0m;
        decimal toplamMaliyet = 0m;
        var adet = 0;

        foreach (var alim in alimlar)
        {
            toplamGram += alim.Miktar;
            toplamMaliyet += alim.AlisFiyati * alim.Miktar;
            adet++;
        }

        var ortalama = toplamGram > 0m ? toplamMaliyet / toplamGram : 0m;
        var fiyatGirildi = guncelFiyat > 0m;
        var guncelDeger = fiyatGirildi ? toplamGram * guncelFiyat : toplamMaliyet;
        var net = guncelDeger - toplamMaliyet;
        var yuzde = toplamMaliyet > 0m ? net / toplamMaliyet * 100m : 0m;

        return new VarlikOzeti(varlik, adet, toplamGram, toplamMaliyet, ortalama,
            guncelFiyat, fiyatGirildi, guncelDeger, net, yuzde);
    }

    public static PortfoyOzeti PortfoyHesapla(IEnumerable<VarlikOzeti> ozetler)
    {
        decimal maliyet = 0m;
        decimal deger = 0m;

        foreach (var ozet in ozetler)
        {
            maliyet += ozet.ToplamMaliyet;
            deger += ozet.GuncelDeger;
        }

        var net = deger - maliyet;
        var yuzde = maliyet > 0m ? net / maliyet * 100m : 0m;

        return new PortfoyOzeti(maliyet, deger, net, yuzde);
    }
}