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

        internal async Task<int> CountUnreadAsync()
        {
            await CreateTableIfNotExists<Models.NotificationsModel>();
            return await _connection!.Table<Models.NotificationsModel>().Where(n => n.IsRead == false).CountAsync();
        }

        internal async Task ForgetLoginNameAsync()
        {
            await CreateTableIfNotExists<Models.UserProfileModel>();
            await _connection!.ExecuteAsync("UPDATE UserProfileModel SET UserName = '', Password = ''");
        }

        internal async Task RemoveLegacyPasswordsAsync()
        {
            await CreateTableIfNotExists<Models.UserProfileModel>();
            await _connection!.ExecuteAsync("UPDATE UserProfileModel SET Password = '' WHERE Password <> ''");
        }

        internal async Task PrepareProfileAsync(string name, Guid userId, bool rememberName)
        {
            await CreateTableIfNotExists<Models.UserProfileModel>();
            await CreateTableIfNotExists<Models.NotificationsModel>();
            await _connection!.RunInTransactionAsync(db =>
            {
                var profile = db.Table<Models.UserProfileModel>().FirstOrDefault();
                bool sameAccount = profile != null && (profile.UserGuid == Guid.Empty
                    ? string.Equals(profile.UserName, name, StringComparison.Ordinal)
                    : profile.UserGuid == userId);
                if (!sameAccount)
                    db.DeleteAll<Models.NotificationsModel>();

                var row = profile ?? new Models.UserProfileModel();
                row.UserGuid = userId;
                row.UserName = rememberName ? name : string.Empty;
                row.Password = string.Empty;
                if (!sameAccount) row.LastIndexOfNotificationReceived = 0;
                db.InsertOrReplace(row);
            });
        }

        internal async Task<int> DeleteExpiredNotificationsAsync(DateTime cutoff)
        {
            await CreateTableIfNotExists<Models.NotificationsModel>();
            return await _connection!.Table<Models.NotificationsModel>().DeleteAsync(n => n.ReceivedOn <= cutoff);
        }

        internal async Task SaveNotificationsAsync(Models.UserProfileModel profile, int nextIndex,
            List<Models.NotificationsModel> rows, Action checkSession)
        {
            await CreateTableIfNotExists<Models.NotificationsModel>();
            await CreateTableIfNotExists<Models.UserProfileModel>();
            await _connection!.RunInTransactionAsync(db =>
            {
                checkSession();
                // A competing fetch or a changed account must roll back the whole batch.
                if (db.Execute("UPDATE UserProfileModel SET LastIndexOfNotificationReceived = ? " +
                    "WHERE UserID = ? AND UserName = ? AND LastIndexOfNotificationReceived = ?",
                    nextIndex, profile.UserID, profile.UserName, profile.LastIndexOfNotificationReceived) != 1)
                    throw new InvalidOperationException("Notification profile changed.");

                foreach (var row in rows)
                    db.Insert(row);
                checkSession();
            });
        }

        internal async Task MarkInboxReadThroughAsync(int lastLoadedId, Func<bool> stillVisible)
        {
            await CreateTableIfNotExists<Models.NotificationsModel>();
            await _connection!.RunInTransactionAsync(db =>
            {
                if (stillVisible())
                    db.Execute("UPDATE NotificationsModel SET IsRead = 1 WHERE IsRead = 0 AND MobileNotificationIndex <= ?", lastLoadedId);
            });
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
