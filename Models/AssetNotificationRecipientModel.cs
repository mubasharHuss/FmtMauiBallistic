
namespace FmtMauiBallistic.Models
{
    public class AssetNotificationRecipientModel
    {
        public string ToUserName { get; set; }
        public string Designation { get; set; }
        public string EmailAddress { get; set; }
        public int NotificationSettingIndex { get; set; }
        public bool IsSendDeactivationNotificationChecked { get; set; }
    }
}
