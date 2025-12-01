using NAudio.CoreAudioApi;
using NAudio.Wave;


namespace Vive2D.Services;


public class AudioCaptureService : IDisposable
{
    private WasapiCapture? _capture;
    private readonly Action<double> _onLevel;


    public AudioCaptureService(Action<double> onLevel)
    {
        _onLevel = onLevel;
    }


    public IEnumerable<MMDevice> EnumerateInputDevices()
    {
        var enumerator = new MMDeviceEnumerator();
        foreach (var dev in enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
            yield return dev;
    }


    public void Start(MMDevice device)
    {
        Stop();
        _capture = new WasapiCapture(device) { ShareMode = AudioClientShareMode.Shared };
        _capture.DataAvailable += OnDataAvailable;
        _capture.StartRecording();
    }


    public void Stop()
    {
        if (_capture != null)
        {
            _capture.DataAvailable -= OnDataAvailable;
            _capture.StopRecording();
            _capture.Dispose();
            _capture = null;
        }
    }


    private void OnDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (sender is WasapiCapture wc && wc.WaveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
        {
            int samples = e.BytesRecorded / sizeof(float);
            var floats = new float[samples];
            Buffer.BlockCopy(e.Buffer, 0, floats, 0, e.BytesRecorded);
            double sumSquares = 0;
            for (int i = 0; i < samples; i++)
            {
                float s = floats[i];
                sumSquares += s * s;
            }
            double rms = Math.Sqrt(sumSquares / Math.Max(1, samples));
            _onLevel(Math.Min(1.0, rms * 2.0));
        }
        else
        {
            int samples = e.BytesRecorded / 2;
            //double sumSquares = 0;
            for (int i = 0; i < samples; i++)
            {
            }
        }
    }
    public void Dispose()
    {
        try { Stop(); } catch { }
        _capture?.Dispose();
        _capture = null;
    }
}