using CommunityToolkit.Maui.Core.Extensions;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class MapViewBottomSheetViewModel : BaseViewModel
    {

/* Unmerged change from project 'FmtMauiBallistic (net8.0-maccatalyst)'
Before:
        public ObservableCollection<Data.AssetPositionMessage> BottomViewPositonList { get; set; } = new();
        public bool _isTerminalActive { get; set; }
        public MapViewBottomSheetViewModel(ObservableCollection<Data.AssetPositionMessage> positions, bool isTerminalActive)
        {
After:
        public ObservableCollection<AssetPositionMessage> BottomViewPositonList { get; set; } = new();
        public bool _isTerminalActive { get; set; }
        public MapViewBottomSheetViewModel(ObservableCollection<AssetPositionMessage> positions, bool isTerminalActive)
        {
*/
        public ObservableCollection<Models.AssetPositionMessageModel>? BottomViewPositonList { get; set; } = new();
        public bool _isTerminalActive { get; set; }
        public MapViewBottomSheetViewModel(ObservableCollection<Models.AssetPositionMessageModel>? positions, bool isTerminalActive)
        {
            try
            {
                BottomViewPositonList = positions;
                _isTerminalActive = isTerminalActive;
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlertAsync("Error", $"{ex.Message}", "OK");
            }
        }

    }
}