namespace MP_KT8_2025;

public class Counter
{
    private int _counter;

    public void RunOnce()
    {
        Console.WriteLine($"Counter: {_counter}");
        _counter += 1;
    }

    public void HandleEvent(object? sender, EventArgs args)
    {
        RunOnce();
    }
}
