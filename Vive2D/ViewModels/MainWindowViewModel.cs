using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NAudio.CoreAudioApi;
using Vive2D.Services;

namespace Vive2D.ViewModels;

public partial class MainWindowViewModel : ObservableObject, IDisposable
{
    private readonly AudioCaptureService _audio;
    private readonly MotionClock _clock;

    private readonly ColorPickerViewModel _colorPickerViewModel;

    public ObservableCollection<MMDevice> InputDevices { get; } = new();

    [ObservableProperty]
    private MMDevice? selectedDevice;

    [ObservableProperty]
    private double audioLevel; // 0..1 程度（RMS）

    [ObservableProperty]
    private double imageOffsetY; // バインド先

    [ObservableProperty]
    private double cutOff = 0.01;

    [ObservableProperty]
    private double frequency = 8.79; // Hz（設定可能）

    [ObservableProperty]
    private double amplitude = 21; // px（設定可能）

    [ObservableProperty]
    private Visibility _image1Visibility = Visibility.Visible;
    [ObservableProperty]
    private Visibility _image2Visibility = Visibility.Hidden;
    [ObservableProperty]
    private Visibility _image3Visibility = Visibility.Hidden;
    [ObservableProperty]
    private Visibility _image4Visibility = Visibility.Hidden;
    [ObservableProperty]
    private Visibility _image5Visibility = Visibility.Hidden;


    // 背景色（色本体）
    [ObservableProperty]
    private Color _backgroundColor = Color.FromRgb(0, 255, 0);

    // 背景色（Brush でバインド用）
    public SolidColorBrush BackgroundBrush => new SolidColorBrush(BackgroundColor);

    partial void OnBackgroundColorChanged(Color value)
    {
        OnPropertyChanged(nameof(BackgroundBrush));
    }

    public MainWindowViewModel()
    {
        _audio = new AudioCaptureService(l => AudioLevel = l);
        _clock = new MotionClock(OnTick);

        _colorPickerViewModel = new ColorPickerViewModel();

        foreach (var dev in _audio.EnumerateInputDevices())
            InputDevices.Add(dev);
        if (InputDevices.Count > 0) SelectedDevice = InputDevices[0];
    }

    private void OnTick(double t)
    {
        // y = sin(2π f t) * Amp * (AudioLevel を係数に)

        if (AudioLevel <= CutOff)
        {
            ImageOffsetY = 0;
            return;
        
        }

        var y = Math.Sin(2 * Math.PI * Frequency * t) * (Amplitude * Math.Clamp(AudioLevel, 0, 1));
        ImageOffsetY = y;
    }

    [RelayCommand]
    private void Start()
    {
        if (SelectedDevice == null)
        {
            System.Windows.MessageBox.Show("マイクが選択されていません。", "Mic Sine Image");
            return;
        }
        _audio.Start(SelectedDevice);
        _clock.Start();
    }

    [RelayCommand]
    private void Stop()
    {
        _clock.Stop();
        _audio.Stop();
        ImageOffsetY = 0;
    }

    [RelayCommand]
    private void SetImage1()
    {
        SetImageVisibility(1);
    }
    [RelayCommand]
    private void SetImage2()
    {
        SetImageVisibility(2);
    }
    [RelayCommand]
    private void SetImage3()
    {
        SetImageVisibility(3);
    }
    [RelayCommand]
    private void SetImage4()
    {
        SetImageVisibility(4);
    }
    [RelayCommand]
    private void SetImage5()
    {
        SetImageVisibility(5);
    }

    // 色変更ウィンドウを開くコマンド
    [RelayCommand]
    private void OpenColorWindow()
    {
        // 現在の色を初期値にして渡す
        _colorPickerViewModel.Color = this.BackgroundColor;

        var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
                    ?? Application.Current.MainWindow;

        var win = new Vive2D.Views.ColorWindow
        {
            DataContext = _colorPickerViewModel,
            Owner = owner,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var result = win.ShowDialog();

        if (result == true)
            BackgroundColor = _colorPickerViewModel.Color;
    }
    private void SetImageVisibility(int number)
    {
        switch (number)
        {
            case 1:
                Image1Visibility = Visibility.Visible;
                Image2Visibility = Visibility.Hidden;
                Image3Visibility = Visibility.Hidden;
                Image4Visibility = Visibility.Hidden;
                Image5Visibility = Visibility.Hidden;
                break;
            case 2:
                Image1Visibility = Visibility.Hidden;
                Image2Visibility = Visibility.Visible;
                Image3Visibility = Visibility.Hidden;
                Image4Visibility = Visibility.Hidden;
                Image5Visibility = Visibility.Hidden;
                break;
            case 3:
                Image1Visibility = Visibility.Hidden;
                Image2Visibility = Visibility.Hidden;
                Image3Visibility = Visibility.Visible;
                Image4Visibility = Visibility.Hidden;
                Image5Visibility = Visibility.Hidden;
                break;
            case 4:
                Image1Visibility = Visibility.Hidden;
                Image2Visibility = Visibility.Hidden;
                Image3Visibility = Visibility.Hidden;
                Image4Visibility = Visibility.Visible;
                Image5Visibility = Visibility.Hidden;
                break;
            case 5:
                Image1Visibility = Visibility.Hidden;
                Image2Visibility = Visibility.Hidden;
                Image3Visibility = Visibility.Hidden;
                Image4Visibility = Visibility.Hidden;
                Image5Visibility = Visibility.Visible;
                break;
        }
    }
    // 念のため止める
    public void Dispose()
    {
        try { Stop(); } catch { }
        _audio.Dispose();     // ← ここで確実にリソース解放
        _clock?.Dispose();    // （Dispose があれば）
    }
}