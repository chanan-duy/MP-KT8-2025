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

    private static void TestButton()
    {
        var button = new Button("b1");

        void Handler1(object? sender, EventArgs _)
        {
            Console.WriteLine($"handler1 {(sender as Button)?.Text}");
        }

        void Handler2(object? sender, EventArgs _)
        {
            if (sender is not Button button1)
            {
                return;
            }

            Console.WriteLine($"handler2 {button1.Text} a");
            button1.Text = "bbb2";
        }

        void Handler3(object? sender, EventArgs _)
        {
            Console.WriteLine($"handler3 {(sender as Button)?.Text} b");
        }

        void Handler4(object? sender, EventArgs _)
        {
            Console.WriteLine($"handler4 {(sender as Button)?.Text} c");
        }

        button.OnClick += Handler1;
        button.OnClick += Handler2;
        button.OnClick += Handler3;

        try
        {
            button.OnClick += Handler4;
        }
        catch (Exception e)
        {
            Console.WriteLine("Caught exception:");
            Console.WriteLine(e.Message);
        }

        button.OnClick -= Handler3;
        button.OnClick += Handler4;

        button.Click();
    }

    public static void RunLogic()
    {
        StartTimers();
        Console.Write(Environment.NewLine);
        TestBankAccount();
        Console.Write(Environment.NewLine);
        TestButton();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
