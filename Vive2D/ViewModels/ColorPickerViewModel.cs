using CommunityToolkit.Mvvm.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Media;

namespace Vive2D.ViewModels;

public partial class ColorPickerViewModel : ObservableObject
{
    [ObservableProperty]
    private byte r;

    [ObservableProperty]
    private byte g;

    [ObservableProperty]
    private byte b;

    // 現在の色（VM間受け渡し用）
    public Color Color
    {
        get => Color.FromRgb(R, G, B);
        set
        {
            R = value.R; G = value.G; B = value.B;
            OnPropertyChanged(nameof(Hex));
        }
    }

    // #RRGGBB 表記（双方向）
    public string Hex
    {
        get => $"#{R:X2}{G:X2}{B:X2}";
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var s = value.Trim().TrimStart('#');
            if (s.Length == 6 &&
                byte.TryParse(s.Substring(0, 2), NumberStyles.HexNumber, null, out var rr) &&
                byte.TryParse(s.Substring(2, 2), NumberStyles.HexNumber, null, out var gg) &&
                byte.TryParse(s.Substring(4, 2), NumberStyles.HexNumber, null, out var bb))
            {
                R = rr; G = gg; B = bb;
                OnPropertyChanged(nameof(Hex));
            }
        }
    }

    partial void OnRChanged(byte value)
    {
        OnPropertyChanged(nameof(Color));
        OnPropertyChanged(nameof(Hex));
    }
    partial void OnGChanged(byte value)
    {
        OnPropertyChanged(nameof(Color));
        OnPropertyChanged(nameof(Hex));
    }
    partial void OnBChanged(byte value)
    {
        OnPropertyChanged(nameof(Color));
        OnPropertyChanged(nameof(Hex));
    }

}
