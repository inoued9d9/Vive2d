using System.Windows;
using System.Windows.Media;

namespace Vive2D.Views;

public partial class ColorWindow : Window
{
    public ColorWindow()
    {
        InitializeComponent();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

}
