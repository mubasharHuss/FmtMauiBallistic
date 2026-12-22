using SQLite;

namespace FmtMauiBallistic.Models
{
    public class UserProfileModel
    {
        [PrimaryKey]
        public int UserID { get; set; }
        public Guid UserGuid { get; set; }
        public string UserName { get; set; }
        public int LastIndexOfNotificationReceived { get; set; }
        public string Password { get; set; }
    }
}
