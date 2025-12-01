// Views/MainWindow.xaml.cs
using System.ComponentModel;
using System.Windows;
using Vive2D.ViewModels;

namespace Vive2D.Views;

public partial class MainWindow : Window
{
    private ControlWindow? _controlWindow;

    public MainWindow()
    {
        InitializeComponent();

        var vm = new MainWindowViewModel();
        DataContext = vm;

        Loaded += (_, __) =>
        {
            _controlWindow = new ControlWindow
            {
                Owner = this,
                DataContext = vm,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false
            };

            // サイズは必要に応じて
            _controlWindow.Width = 640;
            _controlWindow.Height = 800;

            // これでメインの中央に重ねて表示
            _controlWindow.Show();

            // 常にメインの上に居させたい場合（任意）
            // _controlWindow.Topmost = true;
        };

        Closed += (_, __) =>
        {
            _controlWindow?.Close();
            _controlWindow = null;
        };
    }
}
