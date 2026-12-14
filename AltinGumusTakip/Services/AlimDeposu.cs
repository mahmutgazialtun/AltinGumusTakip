using AltinGumusTakip.Models;

namespace AltinGumusTakip.Services;

public sealed class AlimDeposu : IAlimDeposu
{
    private readonly IVeriTabaniBaglantisi _veriTabani;

    public AlimDeposu(IVeriTabaniBaglantisi veriTabani)
    {
        _veriTabani = veriTabani;
    }

    public async Task<IReadOnlyList<AlimIslemi>> ListeleAsync(VarlikTuru? varlik = null)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();

        if (varlik is null)
        {
            return await baglanti.QueryAsync<AlimIslemi>(
                "SELECT * FROM AlimIslemleri ORDER BY IslemTarihi DESC, Id DESC");
        }

        return await baglanti.QueryAsync<AlimIslemi>(
            "SELECT * FROM AlimIslemleri WHERE Varlik = ? ORDER BY IslemTarihi DESC, Id DESC",
            (int)varlik.Value);
    }

    public async Task<AlimIslemi?> GetirAsync(int id)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();
        return await baglanti.FindAsync<AlimIslemi>(id);
    }

    public async Task KaydetAsync(AlimIslemi alim)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();

        if (alim.Id == 0)
            await baglanti.InsertAsync(alim);
        else
            await baglanti.UpdateAsync(alim);
    }

    public async Task SilAsync(int id)
    {
        var baglanti = await _veriTabani.BaglantiGetirAsync();
        await baglanti.DeleteAsync<AlimIslemi>(id);
    }
}