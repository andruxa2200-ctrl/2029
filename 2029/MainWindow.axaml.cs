using Avalonia.Controls;
using Avalonia.Input;
using Game2048.ViewModels;

namespace Game2048;  // ← Оставьте namespace как есть

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

       
        DataContext = new GameViewModel();

        this.KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        var vm = DataContext as GameViewModel;
        if (vm == null) return;

        string? direction = e.Key switch
        {
            Key.Up => "Up",
            Key.Down => "Down",
            Key.Left => "Left",
            Key.Right => "Right",
            _ => null
        };

        if (direction != null)
        {
            vm.MoveCommand.Execute(direction);
        }
    }
}