using Microsoft.Maui.Graphics;

namespace AltinGumusTakip.Helpers;

public static class Renkler
{
    public static readonly Color Kar = Color.FromArgb("#16A34A");
    public static readonly Color Zarar = Color.FromArgb("#EF4444");
    public static readonly Color Notr = Color.FromArgb("#9CA3AF");

    /// <summary>Pozitifse yeşil, negatifse kırmızı, sıfırsa gri.</summary>
    public static Color Sec(decimal deger) => deger > 0 ? Kar : deger < 0 ? Zarar : Notr;
}