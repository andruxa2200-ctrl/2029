using CommunityToolkit.Mvvm.ComponentModel;

namespace Game2048.ViewModels
{
    public partial class Tile : ObservableObject
    {
        [ObservableProperty]
        private int _value;
    }
}
