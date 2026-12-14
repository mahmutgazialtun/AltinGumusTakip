using System.Globalization;
using AltinGumusTakip.Helpers;
using AltinGumusTakip.Models;
using AltinGumusTakip.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AltinGumusTakip.ViewModels;

public partial class AlimEkleViewModel : ObservableObject, IQueryAttributable
{
    private readonly IAlimDeposu _alimDeposu;
    private readonly IArayuzServisi _arayuz;
    private int _duzenlenenId;

    public AlimEkleViewModel(IAlimDeposu alimDeposu, IArayuzServisi arayuz)
    {
        _alimDeposu = alimDeposu;
        _arayuz = arayuz;
        _seciliVarlik = VarlikKatalogu.Tumu[0];
    }

    public IReadOnlyList<VarlikTanimi> Varliklar => VarlikKatalogu.Tumu;

    public DateTime BugunTarihi => DateTime.Today;

    [ObservableProperty] private VarlikTanimi _seciliVarlik;
    [ObservableProperty] private string _fiyatMetni = string.Empty;
    [ObservableProperty] private string _miktarMetni = string.Empty;
    [ObservableProperty] private DateTime _islemTarihi = DateTime.Today;
    [ObservableProperty] private string _aciklamaMetni = string.Empty;
    [ObservableProperty] private string _baslik = "Yeni Alım";
    [ObservableProperty] private string _toplamOnizlemeMetni = Bicim.Para(0);

    partial void OnFiyatMetniChanged(string value) => OnizlemeGuncelle();

    partial void OnMiktarMetniChanged(string value) => OnizlemeGuncelle();

    /// <summary>Toplam maliyet = Alış Gram Fiyatı × Alınan Miktar (formda anlık önizleme).</summary>
    private void OnizlemeGuncelle()
    {
        if (SayiYardimcisi.TryParseOndalik(FiyatMetni, out var fiyat) &&
            SayiYardimcisi.TryParseOndalik(MiktarMetni, out var miktar) &&
            fiyat > 0m && miktar > 0m &&
            fiyat <= SayiYardimcisi.UstSinir && miktar <= SayiYardimcisi.UstSinir)
        {
            ToplamOnizlemeMetni = Bicim.Para(fiyat * miktar);
        }
        else
        {
            ToplamOnizlemeMetni = Bicim.Para(0);
        }
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(Rotalar.VarlikParametresi, out var varlikDegeri) &&
            int.TryParse(Convert.ToString(varlikDegeri, CultureInfo.InvariantCulture), out var kod) &&
            Enum.IsDefined(typeof(VarlikTuru), kod))
        {
            SeciliVarlik = VarlikKatalogu.Getir((VarlikTuru)kod);
        }

        if (query.TryGetValue(Rotalar.AlimIdParametresi, out var idDegeri) &&
            int.TryParse(Convert.ToString(idDegeri, CultureInfo.InvariantCulture), out var id) &&
            id > 0)
        {
            _ = AlimiYukleAsync(id);
        }
    }

    private async Task AlimiYukleAsync(int id)
    {
        try
        {
            var alim = await _alimDeposu.GetirAsync(id);
            if (alim is null)
            {
                await _arayuz.UyariGosterAsync("Bulunamadı", "Düzenlenecek alım kaydı bulunamadı.");
                await _arayuz.GeriDonAsync();
                return;
            }

            _duzenlenenId = alim.Id;
            Baslik = "Alımı Düzenle";
            SeciliVarlik = VarlikKatalogu.Getir(alim.Varlik);
            FiyatMetni = Bicim.GirisMetni(alim.AlisFiyati);
            MiktarMetni = Bicim.GirisMetni(alim.Miktar);
            IslemTarihi = alim.IslemTarihi;
            AciklamaMetni = alim.Aciklama ?? string.Empty;
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Alım yüklenemedi: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task Kaydet()
    {
        if (string.IsNullOrWhiteSpace(FiyatMetni))
        {
            await _arayuz.UyariGosterAsync("Eksik Bilgi", "Alış gram fiyatı boş bırakılamaz.");
            return;
        }

        if (!SayiYardimcisi.TryParseOndalik(FiyatMetni, out var fiyat))
        {
            await _arayuz.UyariGosterAsync("Geçersiz Değer", "Alış gram fiyatını geçerli bir sayı olarak girin (örn. 3250,50).");
            return;
        }

        if (fiyat <= 0m || fiyat > SayiYardimcisi.UstSinir)
        {
            await _arayuz.UyariGosterAsync("Geçersiz Değer", "Alış gram fiyatı sıfırdan büyük ve makul bir değer olmalıdır.");
            return;
        }

        if (string.IsNullOrWhiteSpace(MiktarMetni))
        {
            await _arayuz.UyariGosterAsync("Eksik Bilgi", "Alınan miktar boş bırakılamaz.");
            return;
        }

        if (!SayiYardimcisi.TryParseOndalik(MiktarMetni, out var miktar))
        {
            await _arayuz.UyariGosterAsync("Geçersiz Değer", "Alınan miktarı geçerli bir sayı olarak girin (örn. 1,25).");
            return;
        }

        if (miktar <= 0m || miktar > SayiYardimcisi.UstSinir)
        {
            await _arayuz.UyariGosterAsync("Geçersiz Değer", "Alınan miktar sıfırdan büyük ve makul bir değer olmalıdır.");
            return;
        }

        if (IslemTarihi.Date > DateTime.Today)
        {
            await _arayuz.UyariGosterAsync("Geçersiz Tarih", "İşlem tarihi bugünden ileri olamaz.");
            return;
        }

        var alim = new AlimIslemi
        {
            Id = _duzenlenenId,
            Varlik = SeciliVarlik.Tur,
            AlisFiyati = fiyat,
            Miktar = miktar,
            IslemTarihi = IslemTarihi.Date,
            Aciklama = string.IsNullOrWhiteSpace(AciklamaMetni) ? null : AciklamaMetni.Trim()
        };

        try
        {
            await _alimDeposu.KaydetAsync(alim);
            await _arayuz.GeriDonAsync();
        }
        catch (Exception ex)
        {
            await _arayuz.UyariGosterAsync("Hata", "Alım kaydedilemedi: " + ex.Message);
        }
    }
}