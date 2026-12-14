using AltinGumusTakip.Services;
using AltinGumusTakip.ViewModels;
using AltinGumusTakip.Views;

namespace AltinGumusTakip;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Servisler
        builder.Services.AddSingleton<IVeriTabaniBaglantisi, VeriTabaniBaglantisi>();
        builder.Services.AddSingleton<IAlimDeposu, AlimDeposu>();
        // Canlı fiyat API'si eklemek için bu satırdaki sınıfı kendi IMarketPriceService uygulamanızla değiştirin.
        builder.Services.AddSingleton<IMarketPriceService, YerelPiyasaFiyatServisi>();
        builder.Services.AddSingleton<IArayuzServisi, ArayuzServisi>();

        // ViewModel'ler
        builder.Services.AddTransient<AnaSayfaViewModel>();
        builder.Services.AddTransient<AlimGecmisiViewModel>();
        builder.Services.AddTransient<AlimEkleViewModel>();

        // Sayfalar
        builder.Services.AddTransient<AnaSayfa>();
        builder.Services.AddTransient<AlimGecmisiSayfasi>();
        builder.Services.AddTransient<AlimEkleSayfasi>();

        return builder.Build();
    }
}