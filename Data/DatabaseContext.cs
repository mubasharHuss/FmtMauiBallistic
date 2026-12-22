using SQLite;
using System.Linq.Expressions;

namespace FmtMauiBallistic.Data
{
    public class DatabaseContext : IDisposable
    {
        private SQLiteAsyncConnection? _connection;
        private bool disposedValue;

        public DatabaseContext()
        {


            _connection = new SQLiteAsyncConnection(FmtAppContants.DatabasePath, openFlags:
                SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

        }

        private static class TableState<TTable>
        {
            internal static readonly SemaphoreSlim Gate = new(1, 1);
            internal static volatile bool Initialized;
        }

        private async Task CreateTableIfNotExists<TTable>() where TTable : class, new()
        {
            if (_connection == null || TableState<TTable>.Initialized)
                return;

            await TableState<TTable>.Gate.WaitAsync();
            try
            {
                if (!TableState<TTable>.Initialized)
                {
                    await _connection.CreateTableAsync<TTable>();
                    TableState<TTable>.Initialized = true;
                }
            }
            finally
            {
                TableState<TTable>.Gate.Release();
            }
        }

        internal async Task<bool> MarkAllNotificationsReadAsync()
        {
            if (_connection == null)
                return false;

            await CreateTableIfNotExists<Models.NotificationsModel>();
            await _connection.ExecuteAsync(
                "UPDATE NotificationsModel SET IsRead = 1 WHERE IsRead = 0");
            return true;
        }

        private async Task<AsyncTableQuery<TTable>?> GetTableAsync<TTable>() where TTable : class, new()
        {
            await CreateTableIfNotExists<TTable>();
            if (_connection != null)
            {
                return _connection.Table<TTable>();
            }
            return null;
        }

        public async Task<List<TTable>?> GetAllAsync<TTable>() where TTable : class, new()
        {
            var table = await GetTableAsync<TTable>();
            if (table != null)
            {
                return await table.ToListAsync();
            }
            return null;
        }

        public async Task<List<TTable>?> GetFileteredAsync<TTable>(Expression<Func<TTable, bool>> predicate) where TTable : class, new()
        {
            var table = await GetTableAsync<TTable>();
            if (table != null)
            {
                return await table.Where(predicate).ToListAsync();
            }
            return null;
        }

        private async Task<TResult> Execute<TTable, TResult>(Func<Task<TResult>> action) where TTable : class, new()
        {
            await CreateTableIfNotExists<TTable>();
            return await action();
        }

        public async Task<TTable?> GetItemByKeyAsync<TTable>(object primaryKey) where TTable : class, new()
        {
            if (_connection != null)
            {
                return await Execute<TTable, TTable>(async () => await _connection.GetAsync<TTable>(primaryKey));
            }
            return null;
        }

        public async Task<int> AddItemAsync<TTable>(TTable item) where TTable : class, new()
        {
            if (_connection != null)
            {
                return await Execute<TTable, int>(async () => await _connection.InsertAsync(item));
            }
            return 0;
        }

        public async Task<bool> UpdateItemAsync<TTable>(TTable item) where TTable : class, new()
        {
            if (_connection != null)
            {
                await CreateTableIfNotExists<TTable>();
                return await _connection.UpdateAsync(item) > 0;
            }
            return false;
        }

        public async Task<bool> DeleteItemAsync<TTable>(TTable item) where TTable : class, new()
        {
            if (_connection != null)
            {

                await CreateTableIfNotExists<TTable>();
                return await _connection.DeleteAsync(item) > 0;
            }
            return false;
        }

        public async Task<bool> DeleteAllAsync<TTable>() where TTable : class, new()
        {
            if (_connection != null)
            {
                await CreateTableIfNotExists<TTable>();
                return await _connection.DeleteAllAsync<TTable>() > 0;
            }
            return false;
        }

        public async Task<bool> DeleteItemByKeyAsync<TTable>(object primaryKey) where TTable : class, new()
        {
            if (_connection != null)
            {
                await CreateTableIfNotExists<TTable>();
                return await _connection.DeleteAsync<TTable>(primaryKey) > 0;
            }
            return false;
        }



        /* Unmerged change from project 'FmtMauiBlazor (net8.0-android)'
        Before:
                protected virtual void Dispose(bool disposing)
        After:
                protected virtual void DisposeAsync(bool disposing)
        */

        /* Unmerged change from project 'FmtMauiBlazor (net8.0-maccatalyst)'
        Before:
                protected virtual void Dispose(bool disposing)
        After:
                protected virtual void DisposeAsync(bool disposing)
        */

        /* Unmerged change from project 'FmtMauiBlazor (net8.0-ios)'
        Before:
                protected virtual void Dispose(bool disposing)
        After:
                protected virtual void DisposeAsync(bool disposing)
        */
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // Dont close or disconnect DB. Otherwise will get error

                    //if (_connection != null)
                    //{
                    //    await _connection.CloseAsync();
                    //    _connection = null;
                    //}
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~DatabaseContext()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
