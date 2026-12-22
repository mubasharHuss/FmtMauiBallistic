using FmtMauiBallistic.Models;

namespace FmtMauiBallistic.Interfaces
{
    public interface IAppUsersService : IDisposable
    {
        Task<JwtTokenModel?> AuthenticateUser(string userName, string password);
        Task LogOutCurrentSession();


    }
}
