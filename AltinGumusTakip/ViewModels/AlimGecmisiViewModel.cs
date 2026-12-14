using System.Collections.ObjectModel;
using System.Globalization;
using AltinGumusTakip.Helpers;
using AltinGumusTakip.Models;
using AltinGumusTakip.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;

namespace AltinGumusTakip.ViewModels;

public partial class AlimGecmisiViewModel : ObservableObject, IQueryAttributable
{
    private readonly IAlimDeposu _alimDeposu;
    private readonly IMarketPriceService _fiyatServisi;
    private readonly IArayuzServisi _arayuz;
    private readonly SemaphoreSlim _yukleKilidi = new(1, 1);

    private VarlikTuru? _varlik;

    public AlimGecmisiViewModel(IAlimDeposu alimDeposu, IMarketPriceService fiyatServisi, IArayuzServisi arayuz)
    {
        _alimDeposu = alimDeposu;
        _fiyatServisi = fiyatServisi;
        _arayuz = arayuz;
    }

    public ObservableCollection<AlimSatiri> Alimlar { get; } = new();

    [ObservableProperty] private string _baslik = "Alım Geçmişi";
    [ObservableProperty] private string _toplamGramMetni = "0 gr";
    [ObservableProperty] private string _ortalamaMaliyetMetni = "—";
    [ObservableProperty] private string _toplamMaliyetMetni = Bicim.Para(0);
    [ObservableProperty] private string _guncelDegerMetni = "—";
    [ObservableProperty] private string _karZararMetni = "—";
    [ObservableProperty] private string _karZararYuzdeMetni = "—";
    [ObservableProperty] private Color _karZararRengi = Renkler.Notr;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Rotalar.VarlikParametresi, out var deger) &&
            int.TryParse(Convert.ToString(deger, CultureInfo.InvariantCulture), out var kod) &&
            Enum.IsDefined(typeof(VarlikTuru), kod))
        {
            _varlik = (VarlikTuru)kod;
            Baslik = VarlikKatalogu.Getir(_varlik.Value).Ad + " Alımları";
            _ = YukleAsync();
        }
    }

    public async Task YukleAsync()
    {
        if (_varlik is null)
            return;

        await _yukleKilidi.WaitAsync();
        try
        {
            var tur = _varlik.Value;
            var alimlar = await _alimDeposu.ListeleAsync(tur);
            var fiyat = await _fiyatServisi.GuncelFiyatGetirAsync(tur);
            var ozet = HesaplamaServisi.VarlikOzetiHesapla(tur, alimlar, fiyat);

            ToplamGramMetni = Bicim.Gram(ozet.ToplamGram);
            OrtalamaMaliyetMetni = ozet.ToplamGram > 0m ? Bicim.Para(ozet.OrtalamaGramMaliyeti) + "/gr" : "—";
            ToplamMaliyetMetni = Bicim.Para(ozet.ToplamMaliyet);
            GuncelDegerMetni = ozet.FiyatGirildi ? Bicim.Para(ozet.GuncelDeger) : "—";
            KarZararMetni = ozet.FiyatGirildi ? Bicim.ParaIsaretli(ozet.NetKarZarar) : "—";
            KarZararYuzdeMetni = ozet.FiyatGirildi ? Bicim.Yuzde(ozet.KarZararYuzdesi) : "—";
            KarZararRengi = ozet.FiyatGirildi ? Renkler.Sec(ozet.NetKarZarar) : Renkler.Notr;

            Alimlar.Clear();
            foreach (var alim in alimlar)
                Alimlar.Add(new AlimSatiri(alim));
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Alımlar yüklenirken bir sorun oluştu: " + ex.Message);
        }
        finally
        {
            _yukleKilidi.Release();
        }
    }

    [RelayCommand]
    private Task YeniAlimEkle()
    {
        var parametreler = new Dictionary<string, object>();
        if (_varlik is not null)
            parametreler[Rotalar.VarlikParametresi] = (int)_varlik.Value;

        return _arayuz.GitAsync(Rotalar.AlimEkle, parametreler);
    }

    [RelayCommand]
    private Task Duzenle(AlimSatiri? satir)
    {
        if (satir is null)
            return Task.CompletedTask;

        return _arayuz.GitAsync(Rotalar.AlimEkle,
            new Dictionary<string, object> { [Rotalar.AlimIdParametresi] = satir.Id });
    }

    [RelayCommand]
    private async Task Sil(AlimSatiri? satir)
    {
        if (satir is null)
            return;

        var onay = await _arayuz.OnayIsteAsync("Alımı Sil",
            $"{satir.TarihMetni} tarihli {satir.TutarMetni} tutarındaki alım silinsin mi?", "Sil", "Vazgeç");
        if (!onay)
            return;

        try
        {
            await _alimDeposu.SilAsync(satir.Id);
            await YukleAsync();
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Alım silinemedi: " + ex.Message);
        }
    }
}