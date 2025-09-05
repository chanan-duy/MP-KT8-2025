namespace MP_KT8_2025;

public class Clock
{
    public void RunOnce()
    {
        Console.WriteLine(DateTime.Now.ToShortTimeString());
    }

    public void HandleEvent(object? sender, EventArgs args)
    {
        RunOnce();
    }
}
