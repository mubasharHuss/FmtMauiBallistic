using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Interfaces
{
    internal interface IUserProfileGateway : IDisposable
    {
        Task<UserProfileModel?> GetLogedInUser();
        Task<int> AddUserProfileSettings(UserProfileModel dboUser);
        Task<bool> ClearUserCredentials(UserProfileModel dboUser);
        Task<bool> UpdateUserNameAndPassword(UserProfileModel dboUser);

    }
}
