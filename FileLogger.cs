namespace MP_KT8_2025;

public class FileLogger
{
    public void Log(string text)
    {
        Console.WriteLine($"[{DateTime.Now.ToLongTimeString()}] {text}");
    }
}
