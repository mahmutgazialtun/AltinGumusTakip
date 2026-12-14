using AltinGumusTakip.Helpers;
using AltinGumusTakip.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Graphics;

namespace AltinGumusTakip.ViewModels;

/// <summary>Ana sayfadaki tek bir varlık kartı (Gram Altın, Gram Gümüş, ileride döviz...).</summary>
public partial class VarlikKartiViewModel : ObservableObject
{
    private readonly Func<VarlikKartiViewModel, Task> _detayAc;
    private readonly Func<VarlikKartiViewModel, Task> _fiyatKaydet;

    public VarlikKartiViewModel(
        VarlikTanimi tanim,
        Func<VarlikKartiViewModel, Task> detayAc,
        Func<VarlikKartiViewModel, Task> fiyatKaydet)
    {
        Tanim = tanim;
        _detayAc = detayAc;
        _fiyatKaydet = fiyatKaydet;
    }

    public VarlikTanimi Tanim { get; }

    [ObservableProperty] private string _toplamGramMetni = "0 gr";
    [ObservableProperty] private string _ortalamaMaliyetMetni = "—";
    [ObservableProperty] private string _toplamMaliyetMetni = Bicim.Para(0);
    [ObservableProperty] private string _guncelDegerMetni = "—";
    [ObservableProperty] private string _karZararMetni = "—";
    [ObservableProperty] private string _karZararYuzdeMetni = "—";
    [ObservableProperty] private Color _karZararRengi = Renkler.Notr;
    [ObservableProperty] private string _guncelFiyatMetni = string.Empty;
    [ObservableProperty] private bool _fiyatUyariGorunur;

    public void Guncelle(VarlikOzeti ozet)
    {
        ToplamGramMetni = Bicim.Gram(ozet.ToplamGram);
        OrtalamaMaliyetMetni = ozet.ToplamGram > 0m ? Bicim.Para(ozet.OrtalamaGramMaliyeti) + "/gr" : "—";
        ToplamMaliyetMetni = Bicim.Para(ozet.ToplamMaliyet);

        GuncelDegerMetni = ozet.FiyatGirildi ? Bicim.Para(ozet.GuncelDeger) : "—";
        KarZararMetni = ozet.FiyatGirildi ? Bicim.ParaIsaretli(ozet.NetKarZarar) : "—";
        KarZararYuzdeMetni = ozet.FiyatGirildi ? Bicim.Yuzde(ozet.KarZararYuzdesi) : "—";
        KarZararRengi = ozet.FiyatGirildi ? Renkler.Sec(ozet.NetKarZarar) : Renkler.Notr;

        GuncelFiyatMetni = ozet.FiyatGirildi ? Bicim.GirisMetni(ozet.GuncelFiyat) : string.Empty;
        FiyatUyariGorunur = !ozet.FiyatGirildi && ozet.ToplamGram > 0m;
    }

    [RelayCommand]
    private Task DetayAc() => _detayAc(this);

    [RelayCommand]
    private Task FiyatiGuncelle() => _fiyatKaydet(this);
}