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

    private static void TestBankAccount()
    {
        var account = new BankAccount();
        var fileLogger = new FileLogger("account.log");

        account.OnBalanceChanged += (oldBalance, newBalance) => fileLogger.Log($"Баланс изменился, {oldBalance} -> {newBalance}");

        account.Deposit(100);
        account.Withdraw(50);
        account.Deposit(13);
    }

    public static void RunLogic()
    {
        StartTimers();
        Console.Write(Environment.NewLine);
        TestBankAccount();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
