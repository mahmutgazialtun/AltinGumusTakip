using SQLite;

namespace AltinGumusTakip.Services;

public interface IVeriTabaniBaglantisi
{
    Task<SQLiteAsyncConnection> BaglantiGetirAsync();
}