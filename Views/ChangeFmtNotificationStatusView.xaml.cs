using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class ChangeFmtNotificationStatusView : ContentPage
{
    public ChangeFmtNotificationStatusView(ChangeFmtNotificationStatusViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}