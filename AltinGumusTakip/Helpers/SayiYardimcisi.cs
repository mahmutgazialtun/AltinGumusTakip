using System.Globalization;

namespace AltinGumusTakip.Helpers;

public static class SayiYardimcisi
{
    /// <summary>Makul üst sınır; decimal taşmasını (OverflowException) önler.</summary>
    public const decimal UstSinir = 1_000_000_000m;

    /// <summary>
    /// Türkçe (1.250,50) ve İngilizce (1,250.50) biçimlerini, ayrıca "1,25" veya "1.25"
    /// gibi tek ayraçlı girişleri güvenle ondalık sayıya çevirir.
    /// </summary>
    public static bool TryParseOndalik(string? metin, out decimal deger)
    {
        deger = 0m;
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        var s = new string(metin.Where(c => !char.IsWhiteSpace(c)).ToArray());

        var sonVirgul = s.LastIndexOf(',');
        var sonNokta = s.LastIndexOf('.');
        string temiz;

        if (sonVirgul >= 0 && sonNokta >= 0)
        {
            // Her iki ayraç da var: sonda olan ondalık, diğeri binlik ayracıdır.
            var ondalik = sonVirgul > sonNokta ? ',' : '.';
            var binlik = ondalik == ',' ? '.' : ',';
            temiz = s.Replace(binlik.ToString(), string.Empty).Replace(ondalik, '.');
        }
        else if (sonVirgul >= 0 || sonNokta >= 0)
        {
            var ayirac = sonVirgul >= 0 ? ',' : '.';
            var adet = s.Count(c => c == ayirac);
            temiz = adet > 1
                ? s.Replace(ayirac.ToString(), string.Empty)   // 1.250.000 → binlik ayracı
                : s.Replace(ayirac, '.');                      // 1,25 → ondalık ayracı
        }
        else
        {
            temiz = s;
        }

        return decimal.TryParse(temiz, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out deger);
    }
}