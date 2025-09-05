namespace MP_KT8_2025;

public static class MainLogic
{
    private static void StartTimers()
    {
        var timer = new CustomTimer();

        var clock = new Clock();
        var counter = new Counter();

        timer.OnTick += clock.HandleEvent;
        timer.OnTick += counter.HandleEvent;

        Console.WriteLine("Started");
        timer.Start();

        Thread.Sleep(3 * 1_000);

        timer.Stop();
        Console.WriteLine("Stopped");

        timer.OnTick -= clock.HandleEvent;
        timer.OnTick -= counter.HandleEvent;
    }

    public static void RunLogic()
    {
        StartTimers();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
