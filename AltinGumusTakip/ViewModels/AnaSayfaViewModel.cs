using System.Collections.ObjectModel;
using AltinGumusTakip.Helpers;
using AltinGumusTakip.Models;
using AltinGumusTakip.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;

namespace AltinGumusTakip.ViewModels;

public partial class AnaSayfaViewModel : ObservableObject
{
    private readonly IAlimDeposu _alimDeposu;
    private readonly IMarketPriceService _fiyatServisi;
    private readonly IArayuzServisi _arayuz;

    public AnaSayfaViewModel(IAlimDeposu alimDeposu, IMarketPriceService fiyatServisi, IArayuzServisi arayuz)
    {
        _alimDeposu = alimDeposu;
        _fiyatServisi = fiyatServisi;
        _arayuz = arayuz;

        foreach (var tanim in VarlikKatalogu.Tumu)
            Kartlar.Add(new VarlikKartiViewModel(tanim, DetayAcAsync, FiyatKaydetAsync));
    }

    public ObservableCollection<VarlikKartiViewModel> Kartlar { get; } = new();

    [ObservableProperty] private string _toplamMaliyetMetni = Bicim.Para(0);
    [ObservableProperty] private string _guncelDegerMetni = Bicim.Para(0);
    [ObservableProperty] private string _netKarZararMetni = Bicim.Para(0);
    [ObservableProperty] private string _netYuzdeMetni = Bicim.Yuzde(0);
    [ObservableProperty] private Color _netRenk = Renkler.Notr;

    public async Task YukleAsync()
    {
        try
        {
            var tumAlimlar = await _alimDeposu.ListeleAsync();
            var fiyatlar = await _fiyatServisi.TumFiyatlariGetirAsync();
            var ozetler = new List<VarlikOzeti>();

            foreach (var kart in Kartlar)
            {
                var tur = kart.Tanim.Tur;
                fiyatlar.TryGetValue(tur, out var fiyat);

                var ozet = HesaplamaServisi.VarlikOzetiHesapla(
                    tur, tumAlimlar.Where(a => a.Varlik == tur), fiyat);

                kart.Guncelle(ozet);
                ozetler.Add(ozet);
            }

            var portfoy = HesaplamaServisi.PortfoyHesapla(ozetler);
            ToplamMaliyetMetni = Bicim.Para(portfoy.ToplamMaliyet);
            GuncelDegerMetni = Bicim.Para(portfoy.GuncelDeger);
            NetKarZararMetni = Bicim.ParaIsaretli(portfoy.NetKarZarar);
            NetYuzdeMetni = Bicim.Yuzde(portfoy.KarZararYuzdesi);
            NetRenk = Renkler.Sec(portfoy.NetKarZarar);
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Veriler yüklenirken bir sorun oluştu: " + ex.Message);
        }
    }

    [RelayCommand]
    private Task YeniAlimEkle() => _arayuz.GitAsync(Rotalar.AlimEkle);

    private Task DetayAcAsync(VarlikKartiViewModel kart) =>
        _arayuz.GitAsync(Rotalar.AlimGecmisi,
            new Dictionary<string, object> { [Rotalar.VarlikParametresi] = (int)kart.Tanim.Tur });

    private async Task FiyatKaydetAsync(VarlikKartiViewModel kart)
    {
        if (string.IsNullOrWhiteSpace(kart.GuncelFiyatMetni))
        {
            await _arayuz.UyariGosterAsync("Eksik Bilgi", "Lütfen güncel gram fiyatını girin.");
            return;
        }

        if (!SayiYardimcisi.TryParseOndalik(kart.GuncelFiyatMetni, out var fiyat) ||
            fiyat <= 0m || fiyat > SayiYardimcisi.UstSinir)
        {
            await _arayuz.UyariGosterAsync("Geçersiz Fiyat",
                "Güncel gram fiyatı sıfırdan büyük geçerli bir sayı olmalıdır (örn. 3250,50).");
            return;
        }

        try
        {
            await _fiyatServisi.FiyatKaydetAsync(kart.Tanim.Tur, fiyat);
            await YukleAsync();
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Fiyat kaydedilemedi: " + ex.Message);
        }
    }
}