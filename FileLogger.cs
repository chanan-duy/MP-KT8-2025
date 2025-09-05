namespace MP_KT8_2025;

public class FileLogger
{
    private readonly string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Log(string text)
    {
        var computedLog = $"[{DateTime.Now.ToLongTimeString()}] {text}";
        Console.WriteLine(computedLog);
        try
        {
            using var file = File.AppendText(_filePath);
            file.WriteLine(computedLog);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}
