using FmtMauiBallistic.Interfaces;
using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Data
{
    internal class UserProfileGateway : IUserProfileGateway
    {
        public async Task<int> AddUserProfileSettings(UserProfileModel dboUser)
        {
            using DatabaseContext db = new();
            return await db.AddItemAsync(dboUser);
        }

        public async Task<bool> ClearUserCredentials(UserProfileModel dboUser)
        {
            using DatabaseContext db = new();
            return await db.DeleteItemAsync(dboUser);
        }

        /// <summary>
        /// Returns the saved profile, or null when none exists.
        /// </summary>
        public async Task<UserProfileModel?> GetLogedInUser()
        {
            using DatabaseContext db = new();

            var users = await db.GetAllAsync<UserProfileModel>();
            var user = users?.FirstOrDefault();
            if (user is null)
                return null;

            // Return a copy so callers can't accidentally mutate the DB entity.
            return new UserProfileModel
            {
                UserGuid = user.UserGuid,
                UserID = user.UserID,
                UserName = user.UserName,
                Password = user.Password,
                LastIndexOfNotificationReceived = user.LastIndexOfNotificationReceived
            };
        }

        public async Task<bool> UpdateUserNameAndPassword(UserProfileModel dboUser)
        {
            using DatabaseContext db = new();
            return await db.UpdateItemAsync(dboUser);
        }

        // Nothing to release; kept to satisfy IDisposable on the interface.
        void IDisposable.Dispose() => GC.SuppressFinalize(this);
    }
}