using System.Globalization;

namespace AltinGumusTakip.Helpers;

/// <summary>Cihazın diline bakmadan her zaman Türkçe (tr-TR) biçimlendirme yapar.</summary>
public static class Bicim
{
    public static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static string Para(decimal deger) => deger.ToString("N2", Tr) + " ₺";

    public static string ParaIsaretli(decimal deger) =>
        (deger > 0 ? "+" : string.Empty) + Para(deger);

    public static string Gram(decimal deger) => deger.ToString("#,##0.####", Tr) + " gr";

    public static string Yuzde(decimal deger)
    {
        var isaret = deger > 0 ? "+" : deger < 0 ? "-" : string.Empty;
        return isaret + "%" + Math.Abs(deger).ToString("N2", Tr);
    }

    public static string Tarih(DateTime tarih) => tarih.ToString("dd MMMM yyyy", Tr);

    /// <summary>Giriş alanına geri yazılacak sade sayı metni (örn. 3250,5).</summary>
    public static string GirisMetni(decimal deger) => deger.ToString("0.####", Tr);
}