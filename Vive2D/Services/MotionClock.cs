using System;
using System.Diagnostics;
using System.Windows.Media;

namespace Vive2D.Services;

public sealed class MotionClock : IDisposable
{
    private readonly Action<double> _onTick;
    private readonly Stopwatch _sw = new();
    private bool _isSubscribed;

    public MotionClock(Action<double> onTick) => _onTick = onTick;

    public void Start()
    {
        if (_isSubscribed) return;      // 二重購読防止
        _sw.Restart();
        CompositionTarget.Rendering += OnRendering;
        _isSubscribed = true;
    }

    public void Stop()
    {
        if (!_isSubscribed) return;
        CompositionTarget.Rendering -= OnRendering;
        _isSubscribed = false;
        _sw.Reset();
    }

    private void OnRendering(object? sender, EventArgs e)
        => _onTick(_sw.Elapsed.TotalSeconds);

    public void Dispose()
    {
        // ここで必ず購読解除しておけばリークしない
        Stop();
        GC.SuppressFinalize(this); // ファイナライザは不要だが慣習で
    }
}
