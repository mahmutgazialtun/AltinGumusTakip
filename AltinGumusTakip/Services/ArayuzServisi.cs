namespace AltinGumusTakip.Services;

public sealed class ArayuzServisi : IArayuzServisi
{
    // .NET 10 kullanırsanız DisplayAlert yerine DisplayAlertAsync yazabilirsiniz (yalnızca derleme uyarısı verir).
    public Task UyariGosterAsync(string baslik, string mesaj) =>
        Shell.Current.DisplayAlert(baslik, mesaj, "Tamam");

    public Task<bool> OnayIsteAsync(string baslik, string mesaj, string evet = "Evet", string hayir = "Vazgeç") =>
        Shell.Current.DisplayAlert(baslik, mesaj, evet, hayir);

    public Task GitAsync(string rota, IDictionary<string, object>? parametreler = null) =>
        parametreler is null
            ? Shell.Current.GoToAsync(rota)
            : Shell.Current.GoToAsync(rota, parametreler);

    public Task GeriDonAsync() => Shell.Current.GoToAsync("..");
}