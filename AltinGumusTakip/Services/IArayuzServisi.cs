namespace AltinGumusTakip.Services;

/// <summary>Uyarı kutuları ve sayfa geçişleri (ViewModel'lerin arayüze doğrudan bağımlı olmaması için).</summary>
public interface IArayuzServisi
{
    Task UyariGosterAsync(string baslik, string mesaj);

    Task<bool> OnayIsteAsync(string baslik, string mesaj, string evet = "Evet", string hayir = "Vazgeç");

    Task GitAsync(string rota, IDictionary<string, object>? parametreler = null);

    Task GeriDonAsync();
}