// Views/ControlWindow.xaml.cs
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using Vive2D.ViewModels;

namespace Vive2D.Views;

public partial class ControlWindow : Window
{
    public ControlWindow()
    {
        InitializeComponent();
    }

    private void ControlWindow_Closing(object? sender, CancelEventArgs e)
    {
        var r = MessageBox.Show("アプリケーションを終了しますか？",
                                "終了の確認", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
        if (r != MessageBoxResult.OK) { e.Cancel = true; return; }

        (Application.Current.MainWindow?.DataContext as MainWindowViewModel)?.Dispose();
        Application.Current.Shutdown();
    }

}
