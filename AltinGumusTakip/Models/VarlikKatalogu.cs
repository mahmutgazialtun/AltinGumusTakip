using System;
using System.Collections.Generic;
using System.Text;

namespace AltinGumusTakip.Models;

/// <summary>Bir varlığın ekranda görünen tanımı.</summary>
public sealed record VarlikTanimi(VarlikTuru Tur, string Ad, string Birim, string Simge);

/// <summary>Uygulamadaki tüm varlıkların merkezi listesi.</summary>
public static class VarlikKatalogu
{
    public static IReadOnlyList<VarlikTanimi> Tumu { get; } = new List<VarlikTanimi>
    {
        new(VarlikTuru.GramAltin, "Gram Altın", "gr", "🥇"),
        new(VarlikTuru.GramGumus, "Gram Gümüş", "gr", "🥈")
    };

    public static VarlikTanimi Getir(VarlikTuru tur) => Tumu.First(x => x.Tur == tur);
}