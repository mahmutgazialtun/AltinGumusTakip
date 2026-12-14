using AltinGumusTakip.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace AltinGumusTakip.Services;

public sealed class VeriTabaniBaglantisi : IVeriTabaniBaglantisi
{
    private const string DosyaAdi = "altin_gumus_takip.db3";

    private const SQLiteOpenFlags Bayraklar =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly SemaphoreSlim _kilit = new(1, 1);
    private SQLiteAsyncConnection? _baglanti;

    public async Task<SQLiteAsyncConnection> BaglantiGetirAsync()
    {
        if (_baglanti is not null)
            return _baglanti;

        await _kilit.WaitAsync();
        try
        {
            if (_baglanti is null)
            {
                var yol = Path.Combine(FileSystem.AppDataDirectory, DosyaAdi);
                var baglanti = new SQLiteAsyncConnection(yol, Bayraklar);

                await baglanti.CreateTableAsync<AlimIslemi>();
                await baglanti.CreateTableAsync<GuncelFiyatKaydi>();

                _baglanti = baglanti;
            }

            return _baglanti;
        }
        finally
        {
            _kilit.Release();
        }
    }
}