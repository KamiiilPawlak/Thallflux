using SQLite;
using ThallTuner.Core.Models;
using ThallTuner.Data.Entities;

namespace ThallTuner.Data;

public class TunerDatabase
{
    public SQLiteAsyncConnection Connection { get; }

    public TunerDatabase(string dbPath)
    {
        Connection = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitializeAsync()
    {
        await Connection.CreateTableAsync<TuningPresetEntity>();
        await Connection.CreateTableAsync<UserSettings>();
    }
}
