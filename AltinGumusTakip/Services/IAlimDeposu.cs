using AltinGumusTakip.Models;

namespace AltinGumusTakip.Services;

public interface IAlimDeposu
{
    /// <summary>Alımları yeniden eskiye listeler; varlık verilirse yalnızca onu getirir.</summary>
    Task<IReadOnlyList<AlimIslemi>> ListeleAsync(VarlikTuru? varlik = null);

    Task<AlimIslemi?> GetirAsync(int id);

    /// <summary>Id = 0 ise ekler, değilse günceller.</summary>
    Task KaydetAsync(AlimIslemi alim);

    Task SilAsync(int id);
}