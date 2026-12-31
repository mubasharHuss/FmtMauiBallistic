using Foundation;
using UIKit;

namespace FmtMauiBallistic.Platforms.iOS
{
    [Register("SceneDelegate")]
    public class SceneDelegate : MauiUISceneDelegate
    {
        public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            base.WillConnect(scene, session, connectionOptions);
            InboxNotificationDelegate.HandleResponse(connectionOptions.NotificationResponse);
        }
    }
}
