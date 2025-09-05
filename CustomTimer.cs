using Timer = System.Timers.Timer;

namespace MP_KT8_2025;

public class CustomTimer
{
    public event EventHandler? OnTick;
    private Timer? _timer;

    private void OnInternalTimerTick(object? _, EventArgs __)
    {
        OnTick?.Invoke(this, EventArgs.Empty);
    }

    public void Start()
    {
        if (_timer != null)
        {
            return;
        }

        _timer = new Timer();
        _timer.Elapsed += OnInternalTimerTick;
        _timer.Interval = 1_000;
        _timer.Start();
    }

    public void Stop()
    {
        if (_timer == null)
        {
            return;
        }

        _timer.Stop();
        _timer.Close();
        _timer = null;
    }
}
