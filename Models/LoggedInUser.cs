using FalconMegaSolutions.BaseStandard.Enums;

namespace FmtMauiBallistic.Models
{
    public class LoggedInUser : IDisposable
    {
        private bool disposedValue;

        public int UserID { get; set; }
        public Guid UserGuid { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ActivatedAssets { get; set; }
        public string DeactivatedAssets { get; set; }
        public string DromateTerminals { get; set; }
        public string UserRole { get; set; }
        public int UserRoleType { get; set; }
        public List<FmtUserRole> LoggedInUserRoles { get; set; }
        public JwtTokenModel JwtToken { get; set; }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }
                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~LoggedInUser()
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
