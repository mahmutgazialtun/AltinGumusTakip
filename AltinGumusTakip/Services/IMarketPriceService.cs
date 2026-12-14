using AltinGumusTakip.Models;

namespace AltinGumusTakip.Services;

/// <summary>
/// Güncel piyasa fiyatı kaynağı. Şu an kullanıcının elle girdiği fiyatlar saklanıyor
/// (YerelPiyasaFiyatServisi). İleride canlı bir API'ye bağlanmak için bu arayüzü
/// uygulayan yeni bir sınıf yazıp MauiProgram.cs'de kaydı değiştirmeniz yeterlidir.
/// </summary>
public interface IMarketPriceService
{
    /// <summary>Varlığın güncel gram fiyatı; henüz girilmediyse 0 döner.</summary>
    Task<decimal> GuncelFiyatGetirAsync(VarlikTuru varlik);

    Task<IReadOnlyDictionary<VarlikTuru, decimal>> TumFiyatlariGetirAsync();

    /// <summary>Manuel fiyat girişini kaydeder (canlı API uygulamalarında boş bırakılabilir).</summary>
    Task FiyatKaydetAsync(VarlikTuru varlik, decimal fiyat);
}